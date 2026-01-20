using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tiny_tales.Areas.Identity.Data;
using Tiny_tales.Models;

namespace Tiny_tales.Controllers
{
    public class BlogPostsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public BlogPostsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // ============================
        // EXPLORE BLOGS
        // ============================
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var posts = await _context.BlogPosts
                .Include(p => p.Author)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return View(posts);
        }

        // ============================
        // BLOG DETAILS
        // ============================
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var blogPost = await _context.BlogPosts
                .Include(p => p.Author)
                .Include(p => p.Comments)
                    .ThenInclude(c => c.Author)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (blogPost == null)
                return NotFound();

            return View(blogPost);
        }

        // ============================
        // CREATE BLOG (GET)
        // ============================
        [Authorize]
        public IActionResult Create()
        {
            return View();
        }

        // ============================
        // CREATE BLOG (POST)
        // ============================
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Content")] BlogPost blogPost)
        {
            if (!ModelState.IsValid)
                return View(blogPost);

            blogPost.AuthorId = _userManager.GetUserId(User);
            blogPost.CreatedAt = DateTime.UtcNow;

            _context.BlogPosts.Add(blogPost);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ============================
        // EDIT BLOG (GET)
        // ============================
        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var blogPost = await _context.BlogPosts.FindAsync(id);
            if (blogPost == null)
                return NotFound();

            if (blogPost.AuthorId != _userManager.GetUserId(User))
                return Forbid();

            return View(blogPost);
        }

        // ============================
        // EDIT BLOG (POST)
        // ============================
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Content")] BlogPost blogPost)
        {
            if (id != blogPost.Id)
                return NotFound();

            var existingPost = await _context.BlogPosts.FindAsync(id);
            if (existingPost == null)
                return NotFound();

            if (existingPost.AuthorId != _userManager.GetUserId(User))
                return Forbid();

            if (!ModelState.IsValid)
                return View(blogPost);

            existingPost.Title = blogPost.Title;
            existingPost.Content = blogPost.Content;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ============================
        // DELETE BLOG
        // ============================
        [Authorize]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var blogPost = await _context.BlogPosts
                .Include(p => p.Author)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (blogPost == null)
                return NotFound();

            if (blogPost.AuthorId != _userManager.GetUserId(User))
                return Forbid();

            return View(blogPost);
        }

        [Authorize]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var blogPost = await _context.BlogPosts.FindAsync(id);
            if (blogPost == null)
                return NotFound();

            if (blogPost.AuthorId != _userManager.GetUserId(User))
                return Forbid();

            _context.BlogPosts.Remove(blogPost);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
