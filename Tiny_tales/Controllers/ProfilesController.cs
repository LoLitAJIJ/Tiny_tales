using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Tiny_tales.Areas.Identity.Data;

[Authorize]
public class ProfilesController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;

    public ProfilesController(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    // GET: /Profiles/Edit
    public async Task<IActionResult> Edit()
    {
        var user = await _userManager.GetUserAsync(User);
        return View(user);
    }

    // POST: /Profiles/Edit
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string displayName, string bio)
    {
        var user = await _userManager.GetUserAsync(User);

        user.DisplayName = displayName;
        user.Bio = bio;

        await _userManager.UpdateAsync(user);

        return RedirectToAction("ViewProfile", new { id = user.Id });
    }

    // GET: /Profiles/{id}
    [AllowAnonymous]
    public async Task<IActionResult> ViewProfile(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        return View(user);
    }
}
