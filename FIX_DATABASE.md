# Fix Database Schema Error

## Problem
The database schema doesn't match the updated model. We removed `UnitPrice`, `Supplier`, and `WarrantyExpiry` fields and added `ImageUrl` field.

## Solution

### Step 1: Stop the Running Application
1. Find the running application process (PropertyInventory.exe)
2. Press `Ctrl+C` in the terminal where it's running
3. Or close the terminal/Visual Studio

### Step 2: Create Database Migration
Run these commands in your terminal:

```bash
cd "C:\Users\Admin\OneDrive\Desktop\finals"
dotnet ef migrations add RemoveFieldsAddImageUrl
```

### Step 3: Update the Database
```bash
dotnet ef database update
```

### Step 4: Restart the Application
```bash
dotnet run
```

## Alternative: Drop and Recreate Database (if you don't have important data)

If you don't have important data in the database, you can drop and recreate it:

```bash
dotnet ef database drop --force
dotnet ef database update
```

This will delete all existing data and recreate the database with the new schema.

## If Migration Fails

If you get errors about missing columns, you may need to manually edit the migration file to:
1. Remove columns: UnitPrice, Supplier, WarrantyExpiry
2. Add column: ImageUrl (nullable string)

The migration file will be in: `Migrations/[timestamp]_RemoveFieldsAddImageUrl.cs`



