using Azure.Messaging.ServiceBus;
using OrderMessagingDemo.Services;
using OrderMessagingDemo.Services.Interface;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Azure Service Bus Client
builder.Services.AddSingleton<ServiceBusClient>(sp =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();

    var connectionString =
        configuration["ServiceBus:ConnectionString"];

    return new ServiceBusClient(connectionString);
});

// Publisher
builder.Services.AddSingleton<IOrderPublisher, OrderPublisher>();

// Consumer / Background Worker
//builder.Services.AddHostedService<OrderNotificationWorker>();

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
