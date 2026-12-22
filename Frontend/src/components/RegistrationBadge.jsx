const colors = { Pending: 'warning text-dark', Approved: 'success', Rejected: 'danger' };

export default function RegistrationBadge({ status }) {
  return <span className={'badge rounded-pill bg-' + (colors[status] || 'secondary')}>
    {status || 'Not registered'}
  </span>;
}
