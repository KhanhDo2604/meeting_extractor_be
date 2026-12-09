using Hangfire;
using Hangfire.PostgreSql;
using MeetingExtractor.Infrastructure;
using MeetingExtractor.Application;
using Path = System.IO.Path;
using MeetingExtractor.Application.common;
using MeetingExtractor.Api.ErrorHandling;
using MeetingExtractor.Application.Interfaces;
using MeetingExtractor.Api.BackgroundJobs;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    });
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddApplicationServices();

builder.Services.AddInfrastructureServices(builder.Configuration);

builder.Services.AddHangfire(config =>
    config.UsePostgreSqlStorage(options =>
        options.UseNpgsqlConnection(builder.Configuration.GetConnectionString("DefaultConnection"))));

builder.Services.AddHangfireServer();

builder.Services
    .AddGraphQLServer()
    .AddQueryType<MeetingExtractor.Api.GraphQL.Query>()
    .AddMutationType<MeetingExtractor.Api.GraphQL.Mutation>()
    .AddSubscriptionType<MeetingExtractor.Api.GraphQL.Subscription>()
    .AddInMemorySubscriptions()
    .AddErrorFilter<AppValidationErrorFilter>();

builder.Services.AddScoped<IMeetingProcessingQueue, HangfireMeetingProcessingQueue>();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<AppValidationExceptionHandler>();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseHangfireDashboard("/hangfire");
}

// var uploadsPath = Path.Combine(app.Environment.ContentRootPath, "UploadedAudios");
// if (!Directory.Exists(uploadsPath))
// {
//     Directory.CreateDirectory(uploadsPath);
// }

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseWebSockets();

app.MapControllers();

app.MapGraphQL();

app.Run();
