namespace BlazorEnterpriseLab.Features.Patients;

public interface IPatientService
{
    Task<List<PatientDto>> SearchAsync(string? keyword, CancellationToken cancellationToken = default);
    Task<PatientDto> CreateAsync(PatientEditModel model, CancellationToken cancellationToken = default);
    Task<PatientDto?> UpdateAsync(long id, PatientEditModel model, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(long id, CancellationToken cancellationToken = default);
}
