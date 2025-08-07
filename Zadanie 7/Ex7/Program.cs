using Ex7.Context;
using Ex7.Contracts;
using Ex7.Services;
using Microsoft.EntityFrameworkCore;

namespace Ex7;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddAuthorization();

        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        builder.Services.AddScoped<ITripService, TripService>();
        builder.Services.AddScoped<IClientService, ClientService>();
        builder.Services.AddControllers();
        builder.Services.AddDbContext<TripContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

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
    }
}