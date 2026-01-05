using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using MovieRental.Application.Interfaces;
using MovieRental.Application.Mapper;
using MovieRental.Application.PaymentProviders;
using MovieRental.Application.Repositories.Customers;
using MovieRental.Infrastructure.Context;
using MovieRental.Infrastructure.Repositories;
using MovieRental.Infrastructure.Repositories.Movies;
using MovieRental.Infrastructure.Repositories.Rentals;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MovieRental API",
        Version = "v1"
    });
});

builder.Services.AddAutoMapper(typeof(RentalMapper));
builder.Services.AddAutoMapper(typeof(MovieMapper));
builder.Services.AddAutoMapper(typeof(CustomerMapper));

builder.Services.AddDbContext<MovieRentalDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<IRentalRepository, RentalRepository>();
builder.Services.AddScoped<IMovieRepository, MovieRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddScoped<MbWayProvider>();
builder.Services.AddScoped<PayPalProvider>();
builder.Services.AddScoped<IPaymentProviderResolver, PaymentProviderResolver>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger(c =>
    {
        c.OpenApiVersion = Microsoft.OpenApi.OpenApiSpecVersion.OpenApi2_0;
    });
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "MovieRental API v1");
        c.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
