using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace UMS.Common
{
    public static class QueryableExtensions
    {
        public static async Task<PagedResultDTO<TResult>> ToPagedResultAsync<TSource, TResult>(
            this IQueryable<TSource> query,
            QueryParamsDTO queryParams,
            Dictionary<string, Expression<Func<TSource, object>>> sortableFields,
            Expression<Func<TSource, bool>>? searchPredicate,
            Expression<Func<TSource, TResult>> selector,
            string? defaultSortKey = null,
            bool defaultSortDescending = false)
        {
            // 1. Search Filter
            if (!string.IsNullOrWhiteSpace(queryParams.Search) && searchPredicate != null)
            {
                query = query.Where(searchPredicate);
            }

            // 2. Total Count (before pagination)
            var totalCount = await query.CountAsync();

            // 3. Sorting
            query = ApplySorting(query, queryParams.SortBy, queryParams.SortOrder, sortableFields, defaultSortKey, defaultSortDescending);

            // 4. Pagination
            var page = queryParams.Page < 1 ? 1 : queryParams.Page;
            var pageSize = queryParams.PageSize < 1 ? 10 : queryParams.PageSize;

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(selector)
                .ToListAsync();

            var totalPages = pageSize > 0 ? (int)Math.Ceiling((double)totalCount / pageSize) : 0;

            return new PagedResultDTO<TResult>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize,
                TotalPages = totalPages
            };
        }

        internal static IQueryable<TSource> ApplySorting<TSource>(
            IQueryable<TSource> query,
            string? sortBy,
            string? sortOrder,
            Dictionary<string, Expression<Func<TSource, object>>> sortableFields,
            string? defaultSortKey,
            bool defaultSortDescending)
        {
            if (sortableFields == null || sortableFields.Count == 0)
            {
                return query;
            }

            Expression<Func<TSource, object>>? sortExpression = null;

            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                var matchedKey = sortableFields.Keys.FirstOrDefault(k => string.Equals(k, sortBy, StringComparison.OrdinalIgnoreCase));
                if (matchedKey != null)
                {
                    sortExpression = sortableFields[matchedKey];
                }
            }

            bool isDescending;
            if (sortExpression != null)
            {
                isDescending = string.Equals(sortOrder, "desc", StringComparison.OrdinalIgnoreCase);
            }
            else
            {
                // Fallback to default sort key
                if (!string.IsNullOrWhiteSpace(defaultSortKey))
                {
                    var matchedDefault = sortableFields.Keys.FirstOrDefault(k => string.Equals(k, defaultSortKey, StringComparison.OrdinalIgnoreCase));
                    if (matchedDefault != null)
                    {
                        sortExpression = sortableFields[matchedDefault];
                    }
                }

                // If still null, pick the first available sortable field
                sortExpression ??= sortableFields.Values.FirstOrDefault();

                if (sortExpression == null)
                {
                    return query;
                }

                if (!string.IsNullOrWhiteSpace(sortOrder))
                {
                    isDescending = string.Equals(sortOrder, "desc", StringComparison.OrdinalIgnoreCase);
                }
                else
                {
                    isDescending = defaultSortDescending;
                }
            }

            // Unbox Convert if a value type (e.g. int, DateTime) was boxed to object
            var body = sortExpression.Body;
            if (body is UnaryExpression unary && unary.NodeType == ExpressionType.Convert)
            {
                body = unary.Operand;
            }

            var lambda = Expression.Lambda(body, sortExpression.Parameters);
            string methodName = isDescending ? nameof(Queryable.OrderByDescending) : nameof(Queryable.OrderBy);

            var method = typeof(Queryable).GetMethods()
                .First(m => m.Name == methodName && m.GetParameters().Length == 2)
                .MakeGenericMethod(typeof(TSource), body.Type);

            return (IQueryable<TSource>)method.Invoke(null, new object[] { query, lambda })!;
        }
    }
}
