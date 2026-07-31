using Microsoft.EntityFrameworkCore;
using EventTicketingAPI_Clean.Data;
using EventTicketingAPI_Clean.Endpoints;
using EventTicketingAPI_Clean.Extensions;
using EventTicketingAPI_Clean.MiddleWare;
using EventTicketingAPI_Clean.Models;
using EventTicketingAPI_Clean.Repository.Implementation;
using EventTicketingAPI_Clean.Repository.Interface;
using EventTicketingAPI_Clean.Services.Implementation;
using EventTicketingAPI_Clean.Services.Interface;


var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register all application services
builder.Services.AddApplicationServices(builder.Configuration);

var app = builder.Build();

// Configure HTTP pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<RequestLoggingMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();

//  Endpoints
app.MapUserEndpoints();
app.MapEventEndpoints();
app.MapTicketEndpoints();

// Controllers (Keep this until every controller has been converted)
app.MapControllers();

app.Run();