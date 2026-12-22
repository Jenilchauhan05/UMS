using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UMS.Data;
using UMS.Models;
using Microsoft.EntityFrameworkCore;
using UMS.DTOs;
using Microsoft.AspNetCore.Authorization;
using UMS.Common;
using System.Linq.Expressions;

namespace UMS.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class FacultyController : ControllerBase
    {
        private readonly AppDbContext _context;
        public FacultyController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<PagedResultDTO<ResponseFacultyDTO>>> GetFaculties([FromQuery] QueryParamsDTO queryParams)
        {
            var sortableFields = new Dictionary<string, Expression<Func<Faculty, object>>>
            {
                ["FacultyName"] = f => f.FacultyName,
                ["FacultyCode"] = f => f.FacultyCode,
                ["Designation"] = f => f.Designation,
                ["Experience"] = f => f.Experience,
                ["CreatedAt"] = f => f.CreatedAt,
                ["FacultyId"] = f => f.FacultyId
            };

            Expression<Func<Faculty, bool>>? searchPredicate = null;
            if (!string.IsNullOrWhiteSpace(queryParams.Search))
            {
                var search = queryParams.Search.Trim().ToLower();
                searchPredicate = f => (f.FacultyName != null && f.FacultyName.ToLower().Contains(search))
                                    || (f.FacultyCode != null && f.FacultyCode.ToLower().Contains(search))
                                    || (f.Designation != null && f.Designation.ToLower().Contains(search))
                                    || (f.User != null && f.User.Email.ToLower().Contains(search));
            }

            var result = await _context.Faculties
                .Include(f => f.User)
                .Include(f => f.Semester)
                .ToPagedResultAsync(
                    queryParams,
                    sortableFields,
                    searchPredicate,
                    f => new ResponseFacultyDTO
                    {
                        FacultyId = f.FacultyId,
                        UserId = f.UserId,
                        UserEmail = f.User != null ? f.User.Email : string.Empty,
                        SemesterId = f.SemesterId,
                        SemesterName = f.Semester != null ? f.Semester.SemesterName : string.Empty,
                        FacultyCode = f.FacultyCode,
                        FacultyName = f.FacultyName,
                        Designation = f.Designation,
                        Experience = f.Experience,
                        OfficeNumber = f.OfficeNumber,
                        Phone = f.Phone,
                        Photo = f.Photo
                    },
                    defaultSortKey: "FacultyName");

            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseFacultyDTO>> GetFaculty(string id)
        {
            var faculty = await _context.Faculties
                .Include(f => f.User)
                .Include(f => f.Semester)
                .FirstOrDefaultAsync(f => f.FacultyId == id);
            if (faculty == null)
            {
                return NotFound();
            }
            var response = new ResponseFacultyDTO
            {
                FacultyId = faculty.FacultyId,
                UserId = faculty.UserId,
                UserEmail = faculty.User?.Email ?? string.Empty,
                SemesterId = faculty.SemesterId,
                SemesterName = faculty.Semester?.SemesterName ?? string.Empty,
                FacultyCode = faculty.FacultyCode,
                FacultyName = faculty.FacultyName,
                Designation = faculty.Designation,
                Experience = faculty.Experience,
                OfficeNumber = faculty.OfficeNumber,
                Phone = faculty.Phone,
                Photo = faculty.Photo
            };
            return Ok(response);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<ResponseFacultyDTO>> PostFaculty(CreateFacultyDTO dto)
        {
            var userExists = await _context.Users.AnyAsync(u => u.UserId == dto.UserId && u.Role!.RoleName == "Faculty");
            if (!userExists)
            {
                return BadRequest("User not found.");
            }
            var semesterExists = await _context.Semesters.AnyAsync(s => s.SemesterId == dto.SemesterId);
            if (!semesterExists)
            {
                return BadRequest("Semester not found.");
            }
            var userAlreadyAssigned = await _context.Faculties.AnyAsync(f => f.UserId == dto.UserId);
            if (userAlreadyAssigned)
            {
                return BadRequest("User is already assigned to a faculty.");
            }
            var codeAlreadyExists = await _context.Faculties.AnyAsync(f => f.FacultyCode == dto.FacultyCode);
            if (codeAlreadyExists)
            {
                return BadRequest("Faculty code already exists.");
            }
            if (!string.IsNullOrWhiteSpace(dto.Photo)) return Forbid();
            var faculty = new Faculty
            {
                FacultyId = Guid.NewGuid().ToString(),
                UserId = dto.UserId,
                SemesterId = dto.SemesterId,
                FacultyCode = dto.FacultyCode,
                FacultyName = dto.FacultyName,
                Designation = dto.Designation,
                Experience = dto.Experience,
                OfficeNumber = dto.OfficeNumber,
                Phone = dto.Phone,
                Photo = string.Empty
            };
            _context.Faculties.Add(faculty);
            await _context.SaveChangesAsync();

            var user = await _context.Users.FindAsync(dto.UserId);
            var semester = await _context.Semesters.FindAsync(dto.SemesterId);

            var response = new ResponseFacultyDTO
            {
                FacultyId = faculty.FacultyId,
                UserId = faculty.UserId,
                UserEmail = user?.Email ?? string.Empty,
                SemesterId = faculty.SemesterId,
                SemesterName = semester?.SemesterName ?? string.Empty,
                FacultyCode = faculty.FacultyCode,
                FacultyName = faculty.FacultyName,
                Designation = faculty.Designation,
                Experience = faculty.Experience,
                OfficeNumber = faculty.OfficeNumber,
                Phone = faculty.Phone,
                Photo = faculty.Photo
            };
            return CreatedAtAction(nameof(GetFaculty), new { id = faculty.FacultyId }, response);
        }
        [Authorize(Roles = "Admin")]
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateFaculty(string id, UpdateFacultyDTO dto, [FromQuery] bool clearPhoto = false, [FromQuery] bool setExperience = false)
        {
            var existingFaculty = await _context.Faculties.FindAsync(id);
            if (existingFaculty == null)
            {
                return NotFound();
            }
            if (!string.IsNullOrWhiteSpace(dto.FacultyName))
            {
                existingFaculty.FacultyName = dto.FacultyName;
            }
            if (!string.IsNullOrWhiteSpace(dto.Designation))
            {
                existingFaculty.Designation = dto.Designation;
            }
            if (dto.Experience > 0 || (setExperience && dto.Experience == 0))
            {
                existingFaculty.Experience = dto.Experience;
            }
            if (!string.IsNullOrWhiteSpace(dto.OfficeNumber))
            {
                existingFaculty.OfficeNumber = dto.OfficeNumber;
            }
            if (!string.IsNullOrWhiteSpace(dto.Phone))
            {
                existingFaculty.Phone = dto.Phone;
            }
            if (clearPhoto || (!string.IsNullOrWhiteSpace(dto.Photo) && dto.Photo != existingFaculty.Photo))
                return Forbid();
            if (!string.IsNullOrWhiteSpace(dto.SemesterId) && dto.SemesterId != existingFaculty.SemesterId)
            {
                var semesterExists = await _context.Semesters.AnyAsync(s => s.SemesterId == dto.SemesterId);
                if (!semesterExists)
                {
                    return BadRequest("Semester not found.");
                }
                existingFaculty.SemesterId = dto.SemesterId;
            }
            if (!string.IsNullOrWhiteSpace(dto.FacultyCode) && dto.FacultyCode != existingFaculty.FacultyCode)
            { 
                var codeAlreadyExists = await _context.Faculties.AnyAsync(f => f.FacultyCode == dto.FacultyCode && f.FacultyId != id);
                if (codeAlreadyExists)
                {
                    return BadRequest("Faculty code already exists.");
                }
                existingFaculty.FacultyCode = dto.FacultyCode;
            }
            if (dto.UserId != 0 && dto.UserId != existingFaculty.UserId)
            {
                var userExists = await _context.Users.AnyAsync(u => u.UserId == dto.UserId && u.Role!.RoleName == "Faculty");
                if (!userExists)
                {
                    return BadRequest("User not found.");
                }
                var userAlreadyAssigned = await _context.Faculties.AnyAsync(f => f.UserId == dto.UserId && f.FacultyId != id);
                if (userAlreadyAssigned)
                {
                    return BadRequest("User is already assigned to another faculty.");
                }
                existingFaculty.UserId = dto.UserId;
            }
            try
            {
                await _context.SaveChangesAsync();
                var user = await _context.Users.FindAsync(existingFaculty.UserId);
                var semester = await _context.Semesters.FindAsync(existingFaculty.SemesterId);

                var response = new ResponseFacultyDTO
                {
                    FacultyId = existingFaculty.FacultyId,
                    UserId = existingFaculty.UserId,
                    UserEmail = user?.Email ?? string.Empty,
                    SemesterId = existingFaculty.SemesterId,
                    SemesterName = semester?.SemesterName ?? string.Empty,
                    FacultyCode = existingFaculty.FacultyCode,
                    FacultyName = existingFaculty.FacultyName,
                    Designation = existingFaculty.Designation,
                    Experience = existingFaculty.Experience,
                    OfficeNumber = existingFaculty.OfficeNumber,
                    Phone = existingFaculty.Phone,
                    Photo = existingFaculty.Photo
                };
                return Ok(response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFaculty(string id)
        {
            var faculty = await _context.Faculties.FindAsync(id);
            if (faculty == null)
            {
                return NotFound();
            }
            _context.Faculties.Remove(faculty);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        private async Task<bool> FacultyExistsAsync(string id)
        {
            return await _context.Faculties.AnyAsync(f => f.FacultyId == id);
        }
    }
}
