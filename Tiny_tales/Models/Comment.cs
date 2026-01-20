using System.ComponentModel.DataAnnotations;
using Tiny_tales.Areas.Identity.Data;

namespace Tiny_tales.Models;

public class Comment
{
    public int Id { get; set; }

    [Required, MaxLength(2000)]
    public string Text { get; set; } = "";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int BlogPostId { get; set; }
    public BlogPost? BlogPost { get; set; }

    public string AuthorId { get; set; } = "";
    public ApplicationUser? Author { get; set; }
}


