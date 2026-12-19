namespace BlazorEnterpriseLab.Features.Patients;

public sealed record PatientDto(long Id, string Mrn, string Name, int Age, string Gender, string? Phone, DateTimeOffset CreatedAt);

public sealed class PatientEditModel
{
    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(32)]
    public string Mrn { get; set; } = "";
    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(80)]
    public string Name { get; set; } = "";
    [System.ComponentModel.DataAnnotations.Range(0, 130)]
    public int Age { get; set; }
    [System.ComponentModel.DataAnnotations.Required]
    public string Gender { get; set; } = "未知";
    public string? Phone { get; set; }
}
