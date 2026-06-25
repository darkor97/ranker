using Ranker.Application.Extensions.MediatR;
using Ranker.Infrastructure.DependencyExtensions;
using Ranker.Presentation;
using Ranker.Presentation.Extensions.SwaggerExtensions;
using Ranker.Web.JwtExtensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAADAuthentication();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.RegisterDatabaseContext();
builder.Services.RegisterInfrastructureDependencies();

builder.Services.AddControllers().AddApplicationPart(typeof(PresentationAssembly).Assembly);
builder.Services.AddMediatR();

var app = builder.Build();

app.UseSwaggerUI();

app.MapDefaultControllerRoute();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
