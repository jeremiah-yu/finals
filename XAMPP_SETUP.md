# XAMPP Setup Guide para sa Property Inventory

## Step 1: I-start ang MySQL sa XAMPP

1. Buksan ang **XAMPP Control Panel**
2. Hanapin ang **MySQL** sa listahan
3. I-click ang **Start** button sa tabi ng MySQL
4. Hintayin na maging **green** ang status ng MySQL (nangangahulugang running na)

## Step 2: I-check ang MySQL Port

1. Sa XAMPP Control Panel, i-click ang **Config** button sa tabi ng MySQL
2. Piliin ang **my.ini** o **my.cnf**
3. Hanapin ang `port` setting (karaniwan ay `3306`)
4. Kung iba ang port number, i-update ang connection string sa `appsettings.json`

## Step 3: I-check ang MySQL Password (Optional)

Kung may password ang MySQL mo:
1. Buksan ang **phpMyAdmin** (i-click ang **Admin** button sa tabi ng MySQL)
2. O kaya i-check kung may password ka na naka-set
3. Kung may password, i-update ang `appsettings.json`:
   ```json
   "DefaultConnection": "Server=localhost;Port=3306;Database=PropertyInventoryDB;User=root;Password=YOUR_PASSWORD;"
   ```

## Step 4: Gumawa ng Database (Optional - Automatic na gagawa ang EF Core)

**Option A: Automatic (Recommended)**
- Hindi mo na kailangan gumawa ng database manually
- Gagawin ito ng Entity Framework Core kapag nag-run ka ng `dotnet ef database update`

**Option B: Manual (Kung gusto mo)**
1. Buksan ang **phpMyAdmin** (i-click ang **Admin** button)
2. I-click ang **New** sa left sidebar
3. Ilagay ang database name: `PropertyInventoryDB`
4. Piliin ang **Collation**: `utf8mb4_general_ci`
5. I-click ang **Create**

## Step 5: I-run ang Migration

Pagkatapos na naka-start ang MySQL, i-run ang mga commands na ito sa terminal:

```bash
cd "C:\Users\Admin\OneDrive\Desktop\finals"
dotnet restore
dotnet ef migrations add InitialMySqlMigration
dotnet ef database update
```

## Step 6: I-run ang Application

```bash
dotnet run
```

## Troubleshooting

### Problem: Hindi ma-start ang MySQL
- **Solution**: I-check kung may ibang application na gumagamit ng port 3306
- I-click ang **Config** → **my.ini** at palitan ang port number kung kailangan

### Problem: "Access denied" error
- **Solution**: I-check kung tama ang username at password sa `appsettings.json`
- Default XAMPP MySQL: User = `root`, Password = walang password (empty)

### Problem: "Can't connect to MySQL server"
- **Solution**: 
  1. Siguraduhin na naka-start ang MySQL sa XAMPP
  2. I-check kung tama ang port number (default: 3306)
  3. I-check kung naka-block ng firewall

### Problem: "Unknown database"
- **Solution**: Hindi problema ito - gagawin ng EF Core ang database automatically kapag nag-run ng migration

## Important Notes

- **Default XAMPP MySQL Settings:**
  - Server: `localhost`
  - Port: `3306`
  - User: `root`
  - Password: (walang password by default)

- **Kung may password ka:**
  - I-update ang `appsettings.json` connection string
  - Ilagay ang password sa `Password=` part

- **Kung iba ang port mo:**
  - I-update ang `Port=` sa connection string


