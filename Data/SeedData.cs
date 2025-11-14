using Microsoft.AspNetCore.Identity;
using PropertyInventory.Models;

namespace PropertyInventory.Data;

public static class SeedData
{
    public static async Task InitializeAsync(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        // Database should be created via migrations, not EnsureCreatedAsync

        // Create Admin role if it doesn't exist
        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(new IdentityRole("Admin"));
        }

        // Create default admin user if it doesn't exist
        var adminEmail = "admin@cdm.edu.ph";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);

        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                FullName = "System Administrator",
                CreatedAt = DateTime.Now
            };

            var result = await userManager.CreateAsync(adminUser, "Admin@123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }

        // Seed sample properties if database is empty
        if (!context.Properties.Any())
        {
            var properties = new List<Property>
            {
                new Property
                {
                    PropertyCode = "PROP-001",
                    PropertyName = "Desktop Computer",
                    Category = "IT Equipment",
                    Description = "Dell OptiPlex Desktop Computer",
                    Location = "Computer Lab 1",
                    Status = PropertyStatus.InUse,
                    Quantity = 1,
                    DateReceived = new DateTime(2023, 1, 15),
                    SerialNumber = "DL-2023-001",
                    ImageUrl = "https://via.placeholder.com/400x300?text=Desktop+Computer",
                    LastUpdated = DateTime.Now,
                    UpdatedBy = adminUser?.Email,
                    Remarks = "Assigned to Computer Lab"
                },
                new Property
                {
                    PropertyCode = "PROP-002",
                    PropertyName = "Projector",
                    Category = "Audio-Visual Equipment",
                    Description = "Epson Projector 3000 Lumens",
                    Location = "Main Auditorium",
                    Status = PropertyStatus.Available,
                    Quantity = 1,
                    DateReceived = new DateTime(2023, 3, 20),
                    SerialNumber = "EP-2023-002",
                    ImageUrl = "https://via.placeholder.com/400x300?text=Projector",
                    LastUpdated = DateTime.Now,
                    UpdatedBy = adminUser?.Email,
                    Remarks = "Available for use"
                },
                // Create 5 separate Office Chair items, each with unique ID
                new Property
                {
                    PropertyCode = "PROP-003-001",
                    PropertyName = "Office Chair",
                    Category = "Furniture",
                    Description = "Ergonomic Office Chair",
                    Location = "Faculty Room",
                    Status = PropertyStatus.InUse,
                    Quantity = 1,
                    DateReceived = new DateTime(2023, 5, 10),
                    SerialNumber = null,
                    ImageUrl = "https://via.placeholder.com/400x300?text=Office+Chair",
                    LastUpdated = DateTime.Now,
                    UpdatedBy = adminUser?.Email,
                    Remarks = "Chair 1 of 5"
                },
                new Property
                {
                    PropertyCode = "PROP-003-002",
                    PropertyName = "Office Chair",
                    Category = "Furniture",
                    Description = "Ergonomic Office Chair",
                    Location = "Faculty Room",
                    Status = PropertyStatus.InUse,
                    Quantity = 1,
                    DateReceived = new DateTime(2023, 5, 10),
                    SerialNumber = null,
                    ImageUrl = "https://via.placeholder.com/400x300?text=Office+Chair",
                    LastUpdated = DateTime.Now,
                    UpdatedBy = adminUser?.Email,
                    Remarks = "Chair 2 of 5"
                },
                new Property
                {
                    PropertyCode = "PROP-003-003",
                    PropertyName = "Office Chair",
                    Category = "Furniture",
                    Description = "Ergonomic Office Chair",
                    Location = "Faculty Room",
                    Status = PropertyStatus.InUse,
                    Quantity = 1,
                    DateReceived = new DateTime(2023, 5, 10),
                    SerialNumber = null,
                    ImageUrl = "https://via.placeholder.com/400x300?text=Office+Chair",
                    LastUpdated = DateTime.Now,
                    UpdatedBy = adminUser?.Email,
                    Remarks = "Chair 3 of 5"
                },
                new Property
                {
                    PropertyCode = "PROP-003-004",
                    PropertyName = "Office Chair",
                    Category = "Furniture",
                    Description = "Ergonomic Office Chair",
                    Location = "Faculty Room",
                    Status = PropertyStatus.InUse,
                    Quantity = 1,
                    DateReceived = new DateTime(2023, 5, 10),
                    SerialNumber = null,
                    ImageUrl = "https://via.placeholder.com/400x300?text=Office+Chair",
                    LastUpdated = DateTime.Now,
                    UpdatedBy = adminUser?.Email,
                    Remarks = "Chair 4 of 5"
                },
                new Property
                {
                    PropertyCode = "PROP-003-005",
                    PropertyName = "Office Chair",
                    Category = "Furniture",
                    Description = "Ergonomic Office Chair",
                    Location = "Faculty Room",
                    Status = PropertyStatus.InUse,
                    Quantity = 1,
                    DateReceived = new DateTime(2023, 5, 10),
                    SerialNumber = null,
                    ImageUrl = "https://via.placeholder.com/400x300?text=Office+Chair",
                    LastUpdated = DateTime.Now,
                    UpdatedBy = adminUser?.Email,
                    Remarks = "Chair 5 of 5"
                }
            };

            context.Properties.AddRange(properties);
            await context.SaveChangesAsync();
        }
    }
}

