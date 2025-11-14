using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PropertyInventory.Data;
using PropertyInventory.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace PropertyInventory.Pages;

[Authorize(Roles = "Admin")]
public class GalleryModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly IHubContext<PropertyHub> _hubContext;

    public GalleryModel(ApplicationDbContext context, IHubContext<PropertyHub> hubContext)
    {
        _context = context;
        _hubContext = hubContext;
    }

    public IList<PropertyInventory.Models.Property> Properties { get; set; } = default!;

    [BindProperty(SupportsGet = true)]
    public string? SearchString { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? CategoryFilter { get; set; }

    [BindProperty(SupportsGet = true)]
    public PropertyInventory.Models.PropertyStatus? StatusFilter { get; set; }

    public async Task OnGetAsync()
    {
        var properties = from p in _context.Properties
                        select p;

        if (!string.IsNullOrEmpty(SearchString))
        {
            properties = properties.Where(p =>
                p.PropertyName.Contains(SearchString) ||
                p.PropertyCode.Contains(SearchString) ||
                (p.Description != null && p.Description.Contains(SearchString)) ||
                p.Location.Contains(SearchString));
        }

        if (!string.IsNullOrEmpty(CategoryFilter))
        {
            properties = properties.Where(p => p.Category == CategoryFilter);
        }

        if (StatusFilter.HasValue)
        {
            properties = properties.Where(p => p.Status == StatusFilter.Value);
        }

        Properties = await properties.OrderByDescending(p => p.LastUpdated).ToListAsync();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var property = await _context.Properties.FindAsync(id);
        
        if (property == null)
        {
            return NotFound();
        }

        var propertyCode = property.PropertyCode;
        _context.Properties.Remove(property);
        await _context.SaveChangesAsync();

        // Notify all clients via SignalR
        await _hubContext.Clients.All.SendAsync("PropertyDeleted", propertyCode);

        return RedirectToPage("./Gallery");
    }
}

