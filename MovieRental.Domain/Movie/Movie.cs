using System.ComponentModel.DataAnnotations;

namespace MovieRental.Domain.Movie;

public class Movie
{
    [Key]
    public int Id { get; set; }

    [Required]
    public required string Title { get; set; }

}
