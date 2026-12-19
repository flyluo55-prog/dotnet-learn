using System.ComponentModel.DataAnnotations;

namespace BlazorEnterpriseLab.Features.Patients;

public sealed class Patient
{
    public long Id { get; set; }
    [MaxLength(32)] public required string Mrn { get; set; }
    [MaxLength(80)] public required string Name { get; set; }
    [Range(0, 130)] public int Age { get; set; }
    [MaxLength(8)] public required string Gender { get; set; }
    [MaxLength(32)] public string? Phone { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}
