using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Tiny_tales.Areas.Identity.Data;
using Tiny_tales.Models;

namespace Tiny_tales.Controllers;

public class CommentsController : Controller
{
    private readonly ApplicationDbContext _context;

    public CommentsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(int postId, string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return RedirectToAction("Details", "BlogPosts", new { id = postId });

        var comment = new Comment
        {
            BlogPostId = postId,
            Text = text.Trim(),
            AuthorId = User.FindFirstValue(ClaimTypes.NameIdentifier)!,
            CreatedAt = DateTime.UtcNow
        };

        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();

        return RedirectToAction("Details", "BlogPosts", new { id = postId });
    }
}

