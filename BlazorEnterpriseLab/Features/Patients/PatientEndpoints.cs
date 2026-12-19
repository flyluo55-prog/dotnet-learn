using Microsoft.AspNetCore.Mvc;

namespace BlazorEnterpriseLab.Features.Patients;

public static class PatientEndpoints
{
    public static IEndpointRouteBuilder MapPatientEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/patients").WithTags("Patients");
        group.MapGet("/", async ([FromQuery] string? q, IPatientService service, CancellationToken ct) => Results.Ok(await service.SearchAsync(q, ct)));
        group.MapPost("/", async ([FromBody] PatientEditModel model, IPatientService service, CancellationToken ct) => Results.Created("/api/patients", await service.CreateAsync(model, ct)));
        group.MapPut("/{id:long}", async (long id, [FromBody] PatientEditModel model, IPatientService service, CancellationToken ct) => { var result = await service.UpdateAsync(id, model, ct); return result is null ? (IResult)Results.NotFound() : Results.Ok(result); });
        group.MapDelete("/{id:long}", async (long id, IPatientService service, CancellationToken ct) => await service.DeleteAsync(id, ct) ? (IResult)Results.NoContent() : Results.NotFound());
        return app;
    }
}
