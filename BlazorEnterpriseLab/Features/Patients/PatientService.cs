using BlazorEnterpriseLab.Data;
using Microsoft.EntityFrameworkCore;

namespace BlazorEnterpriseLab.Features.Patients;

public sealed class PatientService(LabDbContext db, TimeProvider timeProvider) : IPatientService
{
    public async Task<List<PatientDto>> SearchAsync(string? keyword, CancellationToken cancellationToken = default)
    {
        var query = db.Patients.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(keyword))
            query = query.Where(p => p.Name.Contains(keyword) || p.Mrn.Contains(keyword));
        return await query.OrderByDescending(p => p.CreatedAt)
            .Select(p => new PatientDto(p.Id, p.Mrn, p.Name, p.Age, p.Gender, p.Phone, p.CreatedAt))
            .ToListAsync(cancellationToken);
    }

    public async Task<PatientDto> CreateAsync(PatientEditModel model, CancellationToken cancellationToken = default)
    {
        if (await db.Patients.AnyAsync(p => p.Mrn == model.Mrn, cancellationToken))
            throw new InvalidOperationException("档案号已存在。");
        var now = timeProvider.GetUtcNow();
        var entity = new Patient { Mrn=model.Mrn.Trim(), Name=model.Name.Trim(), Age=model.Age, Gender=model.Gender, Phone=model.Phone, CreatedAt=now, UpdatedAt=now };
        db.Patients.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return ToDto(entity);
    }

    public async Task<PatientDto?> UpdateAsync(long id, PatientEditModel model, CancellationToken cancellationToken = default)
    {
        var entity = await db.Patients.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
        if (entity is null) return null;
        if (await db.Patients.AnyAsync(p => p.Id != id && p.Mrn == model.Mrn, cancellationToken))
            throw new InvalidOperationException("档案号已被其他患者使用。");
        entity.Mrn=model.Mrn.Trim(); entity.Name=model.Name.Trim(); entity.Age=model.Age; entity.Gender=model.Gender; entity.Phone=model.Phone; entity.UpdatedAt=timeProvider.GetUtcNow();
        await db.SaveChangesAsync(cancellationToken);
        return ToDto(entity);
    }

    public async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        var entity = await db.Patients.FindAsync([id], cancellationToken);
        if (entity is null) return false;
        db.Patients.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }
    private static PatientDto ToDto(Patient p) => new(p.Id,p.Mrn,p.Name,p.Age,p.Gender,p.Phone,p.CreatedAt);
}
