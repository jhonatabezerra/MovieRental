using Microsoft.AspNetCore.Mvc;
using MovieRental.Application.DTOs.Customer;
using MovieRental.Application.Interfaces;

namespace MovieRental.API.Controllers;

[ApiController]
[Route("[controller]")]
public class CustomerController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public CustomerController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public async Task<IActionResult> Get(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string orderBy = "name",
        [FromQuery] bool ascending = true,
        CancellationToken cancellationToken = default)
    {
        var result = await _unitOfWork.Customers.GetAllAsync(
            page,
            pageSize,
            orderBy,
            ascending,
            cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Retrieves the customer with the specified identifier.
    /// GET /customer/{id}
    /// </summary>
    /// <param name="id">The unique identifier of the customer to retrieve.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>An <see cref="IActionResult"/> containing the customer data if found; otherwise, a 404 Not Found result.</returns>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken = default)
    {
        var customer = await _unitOfWork.Customers.GetCustomerByIdAsync(id, cancellationToken);
        if (customer == null) return NotFound();
        return Ok(customer);
    }

    [HttpGet("{customerName}")]
    public async Task<IActionResult> GetByCustomerName(string customerName, CancellationToken cancellationToken = default)
    {
        var customer = await _unitOfWork.Customers.GetCustomerByCustomerNameAsync(customerName, cancellationToken);
        if (customer == null) return NotFound();
        return Ok(customer);
    }

    /// <summary>
    /// Creates a new customer using the specified request data.
    /// POST /customer
    /// </summary>
    /// <param name="request">The request object containing the details of the customer to create. Cannot be null.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
    /// <returns>A 201 Created response containing the newly created customer if successful; otherwise, an appropriate error
    /// response.</returns>
    [HttpPost("{customerName}")]
    public async Task<IActionResult> Create(string customerName, CancellationToken cancellationToken = default)
    {
        var result = await _unitOfWork.Customers.SaveAsync(customerName, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Id },
            result);
    }

    /// <summary>
    /// Updates the details of an existing customer with the specified identifier.
    /// PUT /customer/{id}
    /// </summary>
    /// <param name="id">The unique identifier of the customer to update.</param>
    /// <param name="request">An object containing the updated customer information. Cannot be null.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>An <see cref="IActionResult"/> that represents the result of the update operation. Returns <see
    /// cref="OkObjectResult"/> with the updated customer if successful; otherwise, <see cref="NotFoundResult"/> if the
    /// customer does not exist.</returns>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateCustomerRequest request, CancellationToken cancellationToken = default)
    {
        var result = await _unitOfWork.Customers.UpdateAsync(id, request, cancellationToken);

        if (result == null) return NotFound();

        return Ok(result);
    }

    /// <summary>
    /// Deletes the customer with the specified identifier.
    /// DELETE /customer/{id}
    /// </summary>
    /// <param name="id">The unique identifier of the customer to delete.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the delete operation.</param>
    /// <returns>A 204 No Content response if the customer was deleted successfully; otherwise, a 404 Not Found response if the
    /// customer does not exist.</returns>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
    {
        var deleted = await _unitOfWork.Customers.DeleteAsync(id, cancellationToken);

        if (!deleted) return NotFound();

        return NoContent();
    }
}
