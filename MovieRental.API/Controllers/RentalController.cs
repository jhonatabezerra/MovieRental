using Microsoft.AspNetCore.Mvc;
using MovieRental.Application.DTOs.Customer;
using MovieRental.Application.DTOs.Rental;
using MovieRental.Application.Interfaces;
using MovieRental.Application.PaymentProviders;

namespace MovieRental.API.Controllers;

[ApiController]
[Route("[controller]")]
public class RentalController : ControllerBase
{
    private readonly IPaymentProviderResolver _paymentResolver;
    private readonly IUnitOfWork _unitOfWork;

    public RentalController(
        IUnitOfWork unitOfWork,
        IPaymentProviderResolver paymentProviderResolver)
    {
        _unitOfWork = unitOfWork;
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

        var result = await _unitOfWork.Rentals.GetRentalsByCustomerNameAsync(customerName, cancellationToken);

        return Ok(result);
    }

    // GET /rental/{id}
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken = default)
    {
        var rental = await _unitOfWork.Rentals.GetByIdAsync(id, cancellationToken);

        if (rental is null)
            return NotFound();

        return Ok(rental);
    }

    // PUT /rental/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateRentalRequest request,
        CancellationToken cancellationToken = default)
    {
        var updated = await _unitOfWork.Rentals.UpdateAsync(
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
        var deleted = await _unitOfWork.Rentals.DeleteAsync(id, cancellationToken);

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

        var result = await _unitOfWork.Rentals.SaveAsync(request, cancellationToken);

        return Ok(new
        {
            Message = "Movie rented successfully",
            Total = price,
            RentalId = result.Id
        });
    }
}

