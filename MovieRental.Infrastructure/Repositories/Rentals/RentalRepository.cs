using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MovieRental.Application.DTOs.Customer;
using MovieRental.Application.DTOs.Movie;
using MovieRental.Application.DTOs.Rental;
using MovieRental.Application.Interfaces;
using MovieRental.Domain.Customer;
using MovieRental.Domain.Rental;
using MovieRental.Infrastructure.Context;

namespace MovieRental.Infrastructure.Repositories.Rentals;

public class RentalRepository : IRentalRepository
{
    private readonly MovieRentalDbContext _movieRentalDb;
    private readonly IMapper _mapper;

    public RentalRepository(MovieRentalDbContext movieRentalDb, IMapper mapper)
    {
        _movieRentalDb = movieRentalDb;
        _mapper = mapper;
    }

    // CREATE
    public async Task<RentalResponseDto> SaveAsync(
        CreateRentalRequest rental,
        CancellationToken cancellationToken = default)
    {
        var rentalDto = _mapper.Map<Rental>(rental);
        await _movieRentalDb.Rentals.AddAsync(rentalDto, cancellationToken);
        await _movieRentalDb.SaveChangesAsync(cancellationToken);

        var rentalDtoResponse = _mapper.Map<RentalResponseDto>(rentalDto);
        return rentalDtoResponse;
    }

    // READ by customer name
    public async Task<IEnumerable<RentalResponseDto>> GetRentalsByCustomerNameAsync(
        string customerName,
        CancellationToken cancellationToken = default)
    {
        return await _movieRentalDb.Rentals
            .AsNoTracking()
            .Include(r => r.Movie)
            .Include(r => r.Customer)
            .Where(r => r.Customer.Name == customerName)
            .Select(r => new RentalResponseDto
            {
                Id = r.Id,
                DaysRented = r.DaysRented,
                PaymentMethod = r.PaymentMethod ?? string.Empty,
                Movie = new MovieDto
                {
                    Id = r.Movie.Id,
                    Title = r.Movie.Title
                },
                Customer = new CustomerDto
                {
                    Id = r.Customer.Id,
                    Name = r.Customer.Name
                }
            })
            .ToListAsync(cancellationToken);
    }


    // READ all (paginated)
    public async Task<IEnumerable<RentalResponseDto>> GetAllAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        return await _movieRentalDb.Rentals
            .AsNoTracking()
            .Include(r => r.Movie)
            .Include(r => r.Customer)
            .OrderByDescending(r => r.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new RentalResponseDto
            {
                Id = r.Id,
                DaysRented = r.DaysRented,
                PaymentMethod = r.PaymentMethod ?? string.Empty, 
                Movie = new MovieDto
                {
                    Id = r.Movie.Id,
                    Title = r.Movie.Title
                },
                Customer = new CustomerDto
                {
                    Id = r.Customer.Id ,
                    Name = r.Customer.Name
                }
            })
            .ToListAsync(cancellationToken);
    }

    // READ by id
    public async Task<RentalResponseDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _movieRentalDb.Rentals
            .AsNoTracking()
            .Include(r => r.Movie)
            .Include(r => r.Customer)
            .Where(r => r.Customer.Id == id)
            .Select(r => new RentalResponseDto
            {
                Id = r.Id,
                DaysRented = r.DaysRented,
                PaymentMethod = r.PaymentMethod ?? string.Empty,
                Movie = new MovieDto
                {
                    Id = r.Movie.Id,
                    Title = r.Movie.Title
                },
                Customer = new CustomerDto
                {
                    Id = r.Customer.Id,
                    Name = r.Customer.Name
                }
            })
            .FirstOrDefaultAsync(cancellationToken);
    }

    // UPDATE
    public async Task<bool> UpdateAsync(
        int id,
        UpdateRentalRequest request,
        CancellationToken cancellationToken = default)
    {
        var rental = await _movieRentalDb.Rentals
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        if (rental is null)
            return false;

        rental.DaysRented = request.DaysRented;
        rental.PaymentMethod = request.PaymentMethod;
        rental.CustomerId = request.CustomerId;
        rental.MovieId = request.MovieId;

        await _movieRentalDb.SaveChangesAsync(cancellationToken);
        return true;
    }

    // DELETE
    public async Task<bool> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var rental = await _movieRentalDb.Rentals
            .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);

        if (rental is null)
            return false;

        _movieRentalDb.Rentals.Remove(rental);
        await _movieRentalDb.SaveChangesAsync(cancellationToken);

        return true;
    }
}
