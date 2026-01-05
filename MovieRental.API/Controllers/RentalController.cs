using Microsoft.AspNetCore.Mvc;
using MovieRental.Application.DTOs.Customer;
using MovieRental.Application.DTOs.Rental;
using MovieRental.Application.Interfaces;
using MovieRental.Application.PaymentProviders;
using MovieRental.Domain.Rental;

namespace MovieRental.API.Controllers;

[ApiController]
[Route("[controller]")]
public class RentalController : ControllerBase
{
    private readonly IPaymentProviderResolver _paymentResolver;
    private readonly IRentalRepository _repository;

    public RentalController(
        IRentalRepository features,
        IPaymentProviderResolver paymentProviderResolver)
    {
        _repository = features;
        _paymentResolver = paymentProviderResolver;
    }

    // GET /rental?customerName=Fulano
    [HttpGet]
    public async Task<IActionResult> GetRentalsByCustomerName(
        [FromQuery] string? customerName,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(customerName))
            return BadRequest("CustomerName query parameter is required.");

        var result = await _repository
            .GetRentalsByCustomerNameAsync(customerName, cancellationToken);

        return Ok(result);
    }

    // GET /rental/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken = default)
    {
        var rental = await _repository.GetByIdAsync(id, cancellationToken);

        if (rental is null)
            return NotFound();

        return Ok(rental);
    }

    // POST /rental
    [HttpPost]
    public async Task<IActionResult> Post(
        [FromBody] CreateRentalRequest request,
        CancellationToken cancellationToken = default)
    {
        var result = await _repository.SaveAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    // PUT /rental/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateRentalRequest request,
        CancellationToken cancellationToken = default)
    {
        var updated = await _repository.UpdateAsync(
            id,
            request,
            cancellationToken);

        if (!updated)
            return NotFound();

        return NoContent();
    }

    // DELETE /rental/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken = default)
    {
        var deleted = await _repository.DeleteAsync(id, cancellationToken);

        if (!deleted)
            return NotFound();

        return NoContent();
    }

    // POST /rental/rent
    [HttpPost("rent")]
    public async Task<IActionResult> RentMovie(
        [FromBody] CreateRentalRequest request,
        CancellationToken cancellationToken = default)
    {
        var price = request.DaysRented * 5;

        var provider = _paymentResolver.Resolve(request.PaymentMethod);

        var paymentSuccess = await provider.Pay(price);

        if (!paymentSuccess)
            return UnprocessableEntity("Payment failed");

        var result = await _repository.SaveAsync(request, cancellationToken);

        return Ok(new
        {
            Message = "Movie rented successfully",
            Total = price,
            RentalId = result.Id
        });
    }
}

