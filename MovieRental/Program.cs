using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using MovieRental.Customer;
using MovieRental.Data;
using MovieRental.Mapper;
using MovieRental.Movie;
using MovieRental.PaymentProviders;
using MovieRental.Rental;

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

builder.Services.AddAutoMapper(typeof(CustomerMapper));
builder.Services.AddAutoMapper(typeof(MovieMapper));
builder.Services.AddAutoMapper(typeof(CustomerMapper));

builder.Services.AddEntityFrameworkSqlite().AddDbContext<MovieRentalDbContext>();

// Alterado de AddSingleton para AddScoped para melhor gerenciamento de ciclo de vida.
// Adicionando Scoped para MovieFeatures.
builder.Services.AddScoped<IRentalFeatures, RentalFeatures>();
builder.Services.AddScoped<IMovieFeatures, MovieFeatures>();
builder.Services.AddScoped<ICustomerFeature, CustomerFeature>();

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
