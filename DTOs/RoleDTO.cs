namespace UMS.DTOs
{
    public class CreateRoleDTO
    {
        public string RoleName { get; set; } = string.Empty;
    }
    public class UpdateRoleDTO
    {
        public string RoleName { get; set; } = string.Empty;
    }
    public class ResponseRoleDTO
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
    }
}
