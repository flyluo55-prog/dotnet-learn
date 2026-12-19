using BlazorEnterpriseLab.Features.Patients;
using Microsoft.EntityFrameworkCore;

namespace BlazorEnterpriseLab.Data;

public sealed class LabDbContext(DbContextOptions<LabDbContext> options) : DbContext(options)
{
    public DbSet<Patient> Patients => Set();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var patient = modelBuilder.Entity<Patient>();
        patient.HasKey(x => x.Id);
        patient.HasIndex(x => x.Mrn).IsUnique();
        patient.Property(x => x.Mrn).IsRequired();
        patient.Property(x => x.Name).IsRequired();
        patient.Property(x => x.Gender).IsRequired();
    }
}
