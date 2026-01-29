using IdentityTP.Data;
using IdentityTP.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IdentityTP.Controllers;

[Authorize]
public class PanierController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public PanierController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // Shows all products + "Add to cart" buttons (for easy TP testing)
    [HttpGet]
    public IActionResult Produits()
    {
        var produits = _context.Produits.ToList();
        return View(produits);
    }

    // Add product to current user's cart
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult AddToCart(Guid produitId)
    {
        var currentUserId = _userManager.GetUserId(User);

        _context.Paniers.Add(new PanierParUser
        {
            Id = Guid.NewGuid(),
            UserID = currentUserId!,
            ProduitId = produitId
        });

        _context.SaveChanges();
        return RedirectToAction(nameof(PanierParUser));
    }

    // Q3 asked action
    [HttpGet]
    public IActionResult PanierParUser()
    {
        var currentUserId = _userManager.GetUserId(User);

        var pro = _context.Paniers
            .Where(c => c.UserID == currentUserId)
            .Include(c => c.Produit)
            .ToList();

        return View(pro);
    }
}