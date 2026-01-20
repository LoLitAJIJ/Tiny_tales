using System.ComponentModel.DataAnnotations;
using Tiny_tales.Areas.Identity.Data;

namespace Tiny_tales.Models;

public class BlogPost
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = "";

    [Required]
    public string Content { get; set; } = "";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string AuthorId { get; set; } = "";
    public ApplicationUser? Author { get; set; }

    public List<Comment> Comments { get; set; } = new();
}

