using System.ComponentModel.DataAnnotations;

namespace PropertyInventory.Models;

public class Property
{
    public int Id { get; set; }

    [Display(Name = "Property Code")]
    public string PropertyCode { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Property Name")]
    public string PropertyName { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Category")]
    public string Category { get; set; } = string.Empty;

    [Display(Name = "Description")]
    public string? Description { get; set; }

    [Required]
    [Display(Name = "Location")]
    public string Location { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Status")]
    public PropertyStatus Status { get; set; } = PropertyStatus.Available;

    [Display(Name = "Quantity")]
    public int Quantity { get; set; } = 1;

    [Display(Name = "Date Received")]
    [DataType(DataType.Date)]
    public DateTime? DateReceived { get; set; }

    [Display(Name = "Serial Number")]
    public string? SerialNumber { get; set; }

    [Display(Name = "Image URL")]
    [DataType(DataType.ImageUrl)]
    public string? ImageUrl { get; set; }

    [Display(Name = "Last Updated")]
    public DateTime LastUpdated { get; set; } = DateTime.Now;

    [Display(Name = "Updated By")]
    public string? UpdatedBy { get; set; }

    [Display(Name = "Remarks")]
    public string? Remarks { get; set; }
}

public enum PropertyStatus
{
    Available,
    InUse,
    UnderMaintenance,
    Damaged,
    Disposed,
    Lost
}

