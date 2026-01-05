using AutoMapper;
using Microsoft.EntityFrameworkCore;
using MovieRental.Application.DTOs.Customer;
using MovieRental.Application.Interfaces;
using MovieRental.Application.PageConfiguration;
using MovieRental.Domain.Customer;
using MovieRental.Infrastructure.Context;

namespace MovieRental.Application.Repositories.Customers;

public class CustomerRepository : ICustomerRepository
{
    private readonly IMapper _mapper;
    private readonly MovieRentalDbContext _context;

    public CustomerRepository(MovieRentalDbContext movieRentalDb, IMapper mapper)
    {
        _mapper = mapper;
        _context = movieRentalDb;
    }
    public async Task<PagedResult<Customer>> GetAllAsync(
    int page = 1,
    int pageSize = 10,
    string orderBy = "name",
    bool ascending = true,
    CancellationToken cancellationToken = default)
    {
        try
        {
            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;

            var query = _context.Customers
                .AsNoTracking();

            query = orderBy.ToLower() switch
            {
                "name" => ascending
                    ? query.OrderBy(m => m.Name)
                    : query.OrderByDescending(m => m.Name),
                _ => query.OrderBy(m => m.Id)
            };

            var totalItems = await query.CountAsync(cancellationToken);

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(m => new Customer
                {
                    Id = m.Id,
                    Name = m.Name
                })
                .ToListAsync(cancellationToken);

            return new PagedResult<Customer>
            {
                Page = page,
                PageSize = pageSize,
                TotalItems = totalItems,
                Items = items
            };
        }
        catch (Exception)
        {

            throw;
        }
    }

    public async Task<Customer?> GetCustomerByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var customer = await _context.Customers
            .AsNoTracking()
            .Where(_ => _.Id == id)
            .FirstOrDefaultAsync(cancellationToken);
            var customerDtoResponse = _mapper.Map<Customer>(customer);
            return customerDtoResponse;
        }
        catch (Exception)
        {

            throw;
        }
    }

    public async Task<Customer?> GetCustomerByCustomerNameAsync(string customerName, CancellationToken cancellationToken = default)
    {
        try
        {
            var customer = await _context.Customers
            .AsNoTracking()
            .Where(_ => _.Name == customerName)
            .Include(_ => _.Rentals)
            .FirstOrDefaultAsync(cancellationToken);
            var customerDtoResponse = _mapper.Map<Customer>(customer);

            return customerDtoResponse;
        }
        catch (Exception)
        {

            throw;
        }
    }

    public async Task<Customer> SaveAsync(string customerName, CancellationToken cancellationToken = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var customer = _mapper.Map<Customer>(new Customer { Name = customerName });
            await _context.Customers.AddAsync(customer, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return _mapper.Map<Customer>(customer);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<UpdateCustomerRequest?> UpdateAsync(int id, UpdateCustomerRequest customerDto, CancellationToken cancellationToken = default)
    {
        try
        {
            var customer = await _context.Customers
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

            if (customer == null)
                return null;

            // Atualize apenas o que faz sentido
            customer.Name = customerDto.Name;

            await _context.SaveChangesAsync(cancellationToken);

            return customerDto;
        }
        catch (Exception)
        {

            throw;
        }
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var customer = await _context.Customers
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

            if (customer == null) return false;

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (Exception ex)
        {
            return false;
        }
    }
}
