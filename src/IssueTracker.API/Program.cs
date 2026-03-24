using IssueTracker.Application.Interfaces;
using IssueTracker.Application.Services;
using IssueTracker.Infrastructure;
using IssueTracker.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<IssueTrackerDbContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddScoped<ITenantRepository, TenantRepository>();
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<IIssueRepository, IssueRepository>();
builder.Services.AddScoped<IIssueCommentRepository, IssueCommentRepository>();

builder.Services.AddScoped<TenantService>();
builder.Services.AddScoped<ProjectService>();
builder.Services.AddScoped<IssueService>();
builder.Services.AddScoped<IssueCommentService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();
