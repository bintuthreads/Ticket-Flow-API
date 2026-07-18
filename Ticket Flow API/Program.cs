using Microsoft.EntityFrameworkCore;
using Ticket_Flow_API.Data;
using Ticket_Flow_API.MailUtils;
using Ticket_Flow_API.Model;
using Ticket_Flow_API.Repositories.Interfaces;
using Ticket_Flow_API.Services.Implementations;
using TicketFlow.API.Services.Implementations;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Database
builder.Services.AddDbContext<TicketFlowDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));


// SMTP Configuration
builder.Services.Configure<SmtpMail>(
    builder.Configuration.GetSection("SmtpMail"));

// Telecome Abode (SMS)
builder.Services.Configure<TelecomAbode>(
    builder.Configuration.GetSection("TelecomAbode"));



// Register MailUtils
builder.Services.AddScoped<MailUtils>();


// Register Services
builder.Services.AddScoped<ITicketService, TicketService>();

builder.Services.AddScoped<IEmailService, EmailService>();

builder.Services.AddScoped<ISmsService, SmsService>();

builder.Services.AddHttpClient<ISmsService, SmsService>();


// Swagger
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();