using System.Text.Json.Serialization;
using UMS.Models;

namespace UMS.DTOs;

// Omitted properties keep their existing values. Explicit null clears an optional field.
public abstract class StudentContactDTO
{
    internal HashSet<string> Provided { get; } = new();
    public string? BloodGroup { get; set { field = value; Provided.Add(nameof(BloodGroup)); } }
    public string? Address { get; set { field = value; Provided.Add(nameof(Address)); } }
    public string? FatherName { get; set { field = value; Provided.Add(nameof(FatherName)); } }
    public string? FatherPhone { get; set { field = value; Provided.Add(nameof(FatherPhone)); } }
    public string? MotherName { get; set { field = value; Provided.Add(nameof(MotherName)); } }
    public string? MotherPhone { get; set { field = value; Provided.Add(nameof(MotherPhone)); } }

    internal void ApplyContacts(Student student)
    {
        if (Provided.Contains(nameof(BloodGroup))) student.BloodGroup = string.IsNullOrWhiteSpace(BloodGroup) ? null : BloodGroup.Trim();
        if (Provided.Contains(nameof(Address))) student.Address = string.IsNullOrWhiteSpace(Address) ? null : Address.Trim();
        if (Provided.Contains(nameof(FatherName))) student.FatherName = string.IsNullOrWhiteSpace(FatherName) ? null : FatherName.Trim();
        if (Provided.Contains(nameof(FatherPhone))) student.FatherPhone = string.IsNullOrWhiteSpace(FatherPhone) ? null : FatherPhone.Trim();
        if (Provided.Contains(nameof(MotherName))) student.MotherName = string.IsNullOrWhiteSpace(MotherName) ? null : MotherName.Trim();
        if (Provided.Contains(nameof(MotherPhone))) student.MotherPhone = string.IsNullOrWhiteSpace(MotherPhone) ? null : MotherPhone.Trim();
    }
}

public abstract class StudentProfileFieldsDTO : StudentContactDTO
{
    public DateTime? DateOfBirth { get; set { field = value; Provided.Add(nameof(DateOfBirth)); } }
    public string? Gender { get; set { field = value; Provided.Add(nameof(Gender)); } }
    public string? Status { get; set { field = value; Provided.Add(nameof(Status)); } }

    internal void ApplyProfile(Student student)
    {
        ApplyContacts(student);
        if (Provided.Contains(nameof(DateOfBirth))) student.DateOfBirth = DateOfBirth?.Date;
        if (Provided.Contains(nameof(Gender))) student.Gender = string.IsNullOrWhiteSpace(Gender) ? null : Gender.Trim();
        if (Status != null) student.Status = Status;
    }
}

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed class UpdateMyProfileDTO : StudentContactDTO
{
    public string? Phone { get; set { field = value; Provided.Add(nameof(Phone)); } }
}
