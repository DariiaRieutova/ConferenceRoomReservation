using ConferenceRoomReservation.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using ConferenceRoomReservation.Domain.Interfaces.Repositories;
using ConferenceRoomReservation.Domain.Interfaces.Services;
using ConferenceRoomReservation.Domain.Interfaces.Services.Calculators;
using ConferenceRoomReservation.Domain.Services;
using ConferenceRoomReservation.Domain.Services.Calculators;
using ConferenceRoomReservation.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Repositories
builder.Services.AddScoped<IConferenceRoomRepository, ConferenceRoomRepository>();
builder.Services.AddScoped<IAddedServiceRepository, AddedServiceRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();

// Services
builder.Services.AddScoped<IConferenceRoomService, ConferenceRoomService>();
builder.Services.AddScoped<IAddedServiceService, AddedServiceService>();
builder.Services.AddScoped<IOrderService, OrderService>();

// Calculators
builder.Services.AddScoped<IRentalPriceCalculator, RentalPriceCalculator>();
builder.Services.AddScoped<IAddedServicePriceCalculator, AddedServicePriceCalculator>();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();

app.UseSwaggerUI();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    DbSeeder.Seed(context);
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
