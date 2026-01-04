using Microsoft.EntityFrameworkCore;
using MovieRental.Data;
using MovieRental.DTOs.Customer;
using MovieRental.DTOs.Movie;
using MovieRental.DTOs.Rental;

namespace MovieRental.Rental
{
    public class RentalFeatures : IRentalFeatures
    {
        private readonly MovieRentalDbContext _movieRentalDb;

        public RentalFeatures(MovieRentalDbContext movieRentalDb)
        {
            _movieRentalDb = movieRentalDb;
        }

        // CREATE
        public async Task<Rental> SaveAsync(
            Rental rental,
            CancellationToken cancellationToken = default)
        {
            await _movieRentalDb.Rentals.AddAsync(rental, cancellationToken);
            await _movieRentalDb.SaveChangesAsync(cancellationToken);
            return rental;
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
                    PaymentMethod = r.PaymentMethod,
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
        public async Task<IEnumerable<Rental>> GetAllAsync(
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
                .ToListAsync(cancellationToken);
        }

        // READ by id
        public async Task<Rental?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            return await _movieRentalDb.Rentals
                .AsNoTracking()
                .Include(r => r.Movie)
                .Include(r => r.Customer)
                .FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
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
}
