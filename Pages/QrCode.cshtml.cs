using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PropertyInventory.Data;
using PropertyInventory.Services;

namespace PropertyInventory.Pages;

[Authorize(Roles = "Admin")]
public class QrCodeModel : PageModel
{
    private readonly ApplicationDbContext _context;
    private readonly QrCodeService _qrCodeService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public QrCodeModel(ApplicationDbContext context, QrCodeService qrCodeService, IHttpContextAccessor httpContextAccessor)
    {
        _context = context;
        _qrCodeService = qrCodeService;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var property = await _context.Properties.FindAsync(id);
        
        if (property == null)
        {
            return NotFound();
        }

        // Generate QR code data - contains property details page URL
        var request = _httpContextAccessor.HttpContext?.Request;
        var baseUrl = $"{request?.Scheme}://{request?.Host}";
        var detailsUrl = $"{baseUrl}/Details/{property.Id}";
        
        // QR code will contain: Property Code, Name, and URL to details page
        var qrData = $"Property Code: {property.PropertyCode}\n" +
                     $"Name: {property.PropertyName}\n" +
                     $"ID: {property.Id}\n" +
                     $"URL: {detailsUrl}";

        var qrCodeBytes = _qrCodeService.GenerateQrCode(qrData, pixelsPerModule: 10);
        
        return File(qrCodeBytes, "image/png", $"QRCode-{property.PropertyCode}.png");
    }
}

