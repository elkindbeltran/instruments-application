using Instruments.Api;
using Instruments.Application;
using Instruments.Application.Analyses;
using Instruments.Application.Imports;
using Instruments.Infrastructure;
using Instruments.Infrastructure.Persistence;
using MediatR;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.EntityFrameworkCore;

const long MaximumUploadSizeBytes = 20 * 1024 * 1024;

var builder = WebApplication.CreateBuilder(args);
builder.Services.Configure<FormOptions>(options => options.MultipartBodyLengthLimit = MaximumUploadSizeBytes);
builder.Services.AddProblemDetails();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();
app.UseExceptionHandler();
app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    await using var scope = app.Services.CreateAsyncScope();
    var database = scope.ServiceProvider.GetRequiredService<InstrumentsDbContext>();
    await database.Database.EnsureCreatedAsync();
}

var api = app.MapGroup("/api");

api.MapPost("/imports", async (IFormFile file, ISender sender, CancellationToken cancellationToken) =>
{
    if (file.Length == 0)
        return Results.BadRequest(new { code = "file.empty", description = "El archivo está vacío." });
    if (file.Length > MaximumUploadSizeBytes)
        return Results.BadRequest(new { code = "file.too_large", description = "El archivo supera 20 MB." });

    await using var content = file.OpenReadStream();
    var result = await sender.Send(new ImportInstrumentFileCommand(file.FileName, content), cancellationToken);
    return result.ToHttpResult(value => Results.Created($"/api/imports/{value.ImportId}", value));
})
.DisableAntiforgery()
.WithName("ImportInstrumentFile")
.Produces<ImportInstrumentFileResponse>(StatusCodes.Status201Created)
.ProducesValidationProblem();

api.MapGet("/analyses/{id:guid}", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
{
    var result = await sender.Send(new GetAnalysisQuery(id), cancellationToken);
    return result.ToHttpResult(Results.Ok);
})
.WithName("GetAnalysis")
.Produces<MastersizerResultDto>()
.ProducesProblem(StatusCodes.Status404NotFound);

app.Run();

public partial class Program { }
