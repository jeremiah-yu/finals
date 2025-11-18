# Property Inventory - Simple Setup Guide

## 🎯 Main Tables (2 lang ang importante)

1. **`Users`** - Admin users (Email, Password, FullName)
2. **`Properties`** - Property inventory (23 items na-seed)

## 📁 Clean Project Structure

```
finals/
├── Data/
│   ├── ApplicationDbContext.cs    ← Database: Users & Properties
│   └── SeedData.cs                 ← 23 properties seed data
├── Models/
│   ├── ApplicationUser.cs          ← User model
│   └── Property.cs                  ← Property model
├── Migrations/                      ← 1 clean migration
│   └── InitialCleanMigration.cs
├── Pages/                           ← UI pages
├── Services/                        ← QR Code service
└── wwwroot/                         ← CSS & JS files
```

## 🗄️ Database sa XAMPP

**Main Tables:**
- `Users` - Admin users
- `Properties` - Property inventory (23 items)

**Supporting Tables (ignore mo lang):**
- `Roles`, `UserRoles`, etc. - Required ng ASP.NET Identity framework

## ⚙️ Setup Commands

```bash
# 1. I-start ang MySQL sa XAMPP
# 2. I-run ang migration
dotnet ef database update

# 3. I-run ang application
dotnet run
```

## 📝 Important Notes

- **Migrations folder** - Kailangan ng EF Core (hindi puwedeng tanggalin)
- **Identity tables** - Kailangan ng ASP.NET Identity (hindi puwedeng tanggalin)
- **Focus mo lang** - Users at Properties tables

## ✅ Summary

- **2 main tables**: Users at Properties
- **Clean structure**: 1 migration lang
- **23 properties**: Auto-seed sa database
- **Simple setup**: Focus lang sa importante

**Malinis at organized na!** ✅

