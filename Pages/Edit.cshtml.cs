using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PropertyInventory.Data;
using PropertyInventory.Hubs;
using PropertyInventory.Models;
using Microsoft.AspNetCore.SignalR;

namespace PropertyInventory.Pages;

[Authorize(Roles = "Admin")]
public class EditModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly IHubContext<PropertyHub> _hubContext;

    public EditModel(ApplicationDbContext context, IHubContext<PropertyHub> hubContext)
    {
        _context = context;
        _hubContext = hubContext;
    }

    [BindProperty]
    public Property Property { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null || _context.Properties == null)
        {
            return NotFound();
        }

        var property = await _context.Properties.FirstOrDefaultAsync(m => m.Id == id);
        if (property == null)
        {
            return NotFound();
        }
        Property = property;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // Check if property code already exists (excluding current property)
        if (await _context.Properties.AnyAsync(p => p.PropertyCode == Property.PropertyCode && p.Id != Property.Id))
        {
            ModelState.AddModelError("Property.PropertyCode", "Property code already exists.");
            return Page();
        }

        Property.LastUpdated = DateTime.Now;
        Property.UpdatedBy = User.Identity?.Name;

        _context.Attach(Property).State = Microsoft.EntityFrameworkCore.EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
            
            // Notify all clients via SignalR
            await _hubContext.Clients.All.SendAsync("PropertyUpdated", Property.PropertyCode, "updated");
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!PropertyExists(Property.Id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return RedirectToPage("./Index");
    }

    private bool PropertyExists(int id)
    {
        return (_context.Properties?.Any(e => e.Id == id)).GetValueOrDefault();
    }
}

