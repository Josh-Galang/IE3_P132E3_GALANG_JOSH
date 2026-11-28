using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using IE3_P1.Data;
using IE3_P1.Repositories;

var builder = WebApplication.CreateBuilder(args);

// ---- Services ---------------------------------------------------------------------------
builder.Services.AddDbContext<SqliteDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IStudentsRepository, StudentsRepository>();
builder.Services.AddScoped<ICoursesRepository, CoursesRepository>();
builder.Services.AddScoped<ISubjectsRepository, SubjectsRepository>();
builder.Services.AddScoped<IEnrollmentsRepository, EnrollmentsRepository>();

// Allow the hard-wired pages (http://localhost:8000) to call the API regardless of origin.
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // camelCase keys (id, name, courseId...) and Gender as "Male"/"Female"/"DoNotSpecify" strings.
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    })
    .ConfigureApiBehaviorOptions(options =>
    {
        // The hard-wired pages read `err.error`; return validation failures in that shape.
        options.InvalidModelStateResponseFactory = context =>
        {
            var messages = context.ModelState
                .Where(kv => kv.Value?.Errors.Count > 0)
                .SelectMany(kv => kv.Value!.Errors.Select(e =>
                    string.IsNullOrWhiteSpace(e.ErrorMessage) ? $"Invalid value for '{kv.Key}'." : e.ErrorMessage))
                .ToList();

            return new BadRequestObjectResult(new
            {
                error = messages.Count > 0 ? string.Join(" ", messages) : "The request is invalid.",
                errors = context.ModelState.ToDictionary(
                    kv => kv.Key,
                    kv => kv.Value!.Errors.Select(e => e.ErrorMessage).ToArray())
            });
        };
    });

builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ---- Database ---------------------------------------------------------------------------
// Creates elec.db with all tables on first run (no `dotnet ef` step needed).
// If you add migrations later, replace EnsureCreated() with Database.Migrate().
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SqliteDbContext>();
    db.Database.EnsureCreated();
    DbSeeder.Seed(db);   // starter courses + subjects if the tables are empty
}

// ---- Pipeline ---------------------------------------------------------------------------
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Serve the hard-wired pages from the repo-root wwwroot (instructions.html is the home page).
var repoRootWwwroot = Path.GetFullPath(Path.Combine(app.Environment.ContentRootPath, "..", "wwwroot"));
if (Directory.Exists(repoRootWwwroot))
{
    var provider = new PhysicalFileProvider(repoRootWwwroot);
    app.UseDefaultFiles(new DefaultFilesOptions
    {
        FileProvider = provider,
        DefaultFileNames = new List<string> { "instructions.html", "index.html", "index.htm", "default.html", "default.htm" }
    });
    app.UseStaticFiles(new StaticFileOptions { FileProvider = provider });
}

// NOTE: no UseHttpsRedirection(): the pages hardcode http://localhost:8000, so we must not redirect to https.

app.UseCors();
app.UseAuthorization();
app.MapControllers();

// Exposes the Instructions/*.md files for instructions.html.
app.MapGet("/api/instructions", (IWebHostEnvironment env) =>
{
    var instructionsDir = Path.GetFullPath(Path.Combine(env.ContentRootPath, "..", "Instructions"));
    var files = new List<InstructionFile>();

    if (Directory.Exists(instructionsDir))
    {
        files = Directory.EnumerateFiles(instructionsDir, "*.md", SearchOption.TopDirectoryOnly)
            .OrderBy(Path.GetFileName, StringComparer.OrdinalIgnoreCase)
            .Select(path => new InstructionFile(Path.GetFileName(path)!, File.ReadAllText(path)))
            .ToList();
    }

    return Results.Ok(files);
});

app.Run();

record InstructionFile(string Name, string Content);
