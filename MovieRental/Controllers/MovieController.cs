using Microsoft.AspNetCore.Mvc;
using MovieRental.DTOs.Movie;
using MovieRental.Movie;

namespace MovieRental.Controllers;

[ApiController]
[Route("[controller]")]
public class MovieController : ControllerBase
{
    private readonly IMovieFeatures _features;

    public MovieController(IMovieFeatures features)
    {
        _features = features;
    }

    /// <summary>
    /// Retrieves a paginated list of features with optional sorting based on the specified query parameters.
    /// GET /movie?page=1&pageSize=10&orderBy=title&ascending=true
    /// </summary>
    /// <param name="page">The page number of results to retrieve. Must be greater than or equal to 1.</param>
    /// <param name="pageSize">The maximum number of items to include in a single page of results. Must be greater than 0.</param>
    /// <param name="orderBy">The name of the property to sort the results by. Defaults to "title" if not specified.</param>
    /// <param name="ascending">Specifies whether the results should be sorted in ascending order. Set to <see langword="true"/> for ascending
    /// order; otherwise, <see langword="false"/>.</param>
    /// <param name="cancellationToken">A token that can be used to cancel the asynchronous operation.</param>
    /// <returns>An <see cref="IActionResult"/> containing the paginated and sorted list of features.</returns>
    [HttpGet]
    public async Task<IActionResult> Get(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string orderBy = "title",
        [FromQuery] bool ascending = true,
        CancellationToken cancellationToken = default)
    {
        var result = await _features.GetAllAsync(
            page,
            pageSize,
            orderBy,
            ascending,
            cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromQuery] int id, CancellationToken cancellationToken = default)
    {
        var result = await _features.GetMovieByIdAsync(id, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Creates a new movie resource with the specified details.
    /// POST /movie
    /// </summary>
    /// <param name="request">The request object containing the details of the movie to create. Cannot be null.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
    /// <returns>A 201 Created response containing the created movie resource and a Location header with the URI of the new
    /// resource.</returns>
    [HttpPost]
    public async Task<IActionResult> Post(
        [FromBody] CreateMovieRequest request,
        CancellationToken cancellationToken = default)
    {
        var movie = new Movie.Movie
        {
            Title = request.Title
        };

        var result = await _features.SaveAsync(movie, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Updates the details of an existing movie with the specified identifier.
    /// PUT /movie/{id}
    /// </summary>
    /// <param name="id">The unique identifier of the movie to update.</param>
    /// <param name="request">An object containing the updated movie information. Cannot be null.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
    /// <returns>An <see cref="IActionResult"/> that represents the result of the update operation. Returns <see
    /// cref="OkObjectResult"/> with the updated movie if successful; otherwise, <see cref="NotFoundResult"/> if the
    /// movie does not exist.</returns>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(
        int id,
        [FromBody] UpdateMovieRequest request,
        CancellationToken cancellationToken = default)
    {
        var movie = new Movie.Movie
        {
            Title = request.Title
        };

        var result = await _features.UpdateAsync(id, movie, cancellationToken);

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    // DELETE /movie/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken = default)
    {
        var deleted = await _features.DeleteAsync(id, cancellationToken);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
