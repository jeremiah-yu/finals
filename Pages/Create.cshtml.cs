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
public class CreateModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly IHubContext<PropertyHub> _hubContext;

    public CreateModel(ApplicationDbContext context, IHubContext<PropertyHub> hubContext)
    {
        _context = context;
        _hubContext = hubContext;
    }

    public IActionResult OnGet()
    {
        return Page();
    }

    [BindProperty]
    public Property Property { get; set; } = default!;

    [BindProperty]
    public int Quantity { get; set; } = 1;

    private async Task<string> GeneratePropertyCodeAsync()
    {
        // Get all property codes that start with "PROP-"
        var existingCodes = await _context.Properties
            .Where(p => p.PropertyCode.StartsWith("PROP-"))
            .Select(p => p.PropertyCode)
            .ToListAsync();

        int nextNumber = 1;
        
        if (existingCodes.Any())
        {
            // Extract all numbers from property codes
            var numbers = new List<int>();
            foreach (var code in existingCodes)
            {
                // Handle formats like "PROP-001" or "PROP-001-001"
                var parts = code.Split('-');
                if (parts.Length >= 2 && int.TryParse(parts[1], out int number))
                {
                    numbers.Add(number);
                }
            }
            
            if (numbers.Any())
            {
                nextNumber = numbers.Max() + 1;
            }
        }

        return $"PROP-{nextNumber:D3}";
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid || _context.Properties == null || Property == null)
        {
            return Page();
        }

        if (Quantity < 1)
        {
            ModelState.AddModelError("Quantity", "Quantity must be at least 1.");
            return Page();
        }

        var propertiesToAdd = new List<Property>();
        var basePropertyCode = await GeneratePropertyCodeAsync();
        var lastUpdated = DateTime.Now;
        var updatedBy = User.Identity?.Name;

        // Create multiple property items based on quantity
        for (int i = 1; i <= Quantity; i++)
        {
            var property = new Property
            {
                PropertyCode = Quantity > 1 ? $"{basePropertyCode}-{i:D3}" : basePropertyCode,
                PropertyName = Property.PropertyName,
                Category = Property.Category,
                Description = Property.Description,
                Location = Property.Location,
                Status = Property.Status,
                Quantity = 1, // Each item is quantity 1
                DateReceived = Property.DateReceived,
                SerialNumber = !string.IsNullOrEmpty(Property.SerialNumber) && Quantity > 1 
                    ? $"{Property.SerialNumber}-{i:D3}" 
                    : Property.SerialNumber,
                ImageUrl = Property.ImageUrl,
                LastUpdated = lastUpdated,
                UpdatedBy = updatedBy,
                Remarks = Property.Remarks
            };

            // Check if property code already exists (shouldn't happen, but just in case)
            if (await _context.Properties.AnyAsync(p => p.PropertyCode == property.PropertyCode))
            {
                // If code exists, generate a new one
                basePropertyCode = await GeneratePropertyCodeAsync();
                property.PropertyCode = Quantity > 1 ? $"{basePropertyCode}-{i:D3}" : basePropertyCode;
            }

            propertiesToAdd.Add(property);
        }

        // Add all properties to database
        _context.Properties.AddRange(propertiesToAdd);
        await _context.SaveChangesAsync();

        // Notify all clients via SignalR for each created property
        foreach (var prop in propertiesToAdd)
        {
            await _hubContext.Clients.All.SendAsync("PropertyCreated", prop.PropertyCode);
        }

        // Redirect to Index page to show all created items
        if (Quantity > 1)
        {
            TempData["SuccessMessage"] = $"Successfully created {Quantity} property items, each with a unique ID!";
        }
        return RedirectToPage("./Index");
    }
}

