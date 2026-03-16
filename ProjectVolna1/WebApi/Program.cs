using Domain.Models;
using Infrastructure.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IO;

var builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend", policy =>
    {
        policy.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin();
    });
});
builder.Services
    .AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(builder.Environment.ContentRootPath, "dpkeys")))
    .SetApplicationName("Volna.WebApi");

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=volna.db";

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.Password.RequireDigit = false;
        options.Password.RequireLowercase = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequiredLength = 6;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

var jwtSection = builder.Configuration.GetSection("Jwt");
var jwtKey = jwtSection["Key"] ?? "VolnaSuperSecretKeyChangeInProduction12345";
var jwtIssuer = jwtSection["Issuer"] ?? "VolnaApi";
var jwtAudience = jwtSection["Audience"] ?? "VolnaClient";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateIssuerSigningKey = true,
        ValidateLifetime = true,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IBrandService, BrandService>();
builder.Services.AddScoped<IBannerService, BannerService>();
builder.Services.AddScoped<IPromotionService, PromotionService>();
builder.Services.AddScoped<IShippingService, ShippingService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IWishlistService, WishlistService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IAddressService, AddressService>();
builder.Services.AddScoped<IStorefrontService, StorefrontService>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    if (db.Database.GetMigrations().Any())
        db.Database.Migrate();
    else
        db.Database.EnsureCreated();

    var baseCategories = new[]
    {
        "Home Appliances",
        "TV and Audio",
        "Climate",
        "Kitchen",
        "Cleaning",
        "Computers"
    };

    var existingCategoryNames = db.Categories.Select(c => c.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
    var categoriesToAdd = baseCategories
        .Where(name => !existingCategoryNames.Contains(name))
        .Select(name => new Category { Name = name })
        .ToList();
    if (categoriesToAdd.Count > 0)
    {
        db.Categories.AddRange(categoriesToAdd);
        db.SaveChanges();
    }

    var baseBrands = new[]
    {
        "Volna Tech",
        "Samsung",
        "LG",
        "Bosch",
        "Xiaomi"
    };

    var existingBrandNames = db.Brands.Select(b => b.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
    var brandsToAdd = baseBrands
        .Where(name => !existingBrandNames.Contains(name))
        .Select(name => new Brand { Name = name, LogoUrl = string.Empty })
        .ToList();
    if (brandsToAdd.Count > 0)
    {
        db.Brands.AddRange(brandsToAdd);
        db.SaveChanges();
    }

    var categoryIds = db.Categories.ToDictionary(x => x.Name, x => x.Id, StringComparer.OrdinalIgnoreCase);
    var brandIds = db.Brands.ToDictionary(x => x.Name, x => x.Id, StringComparer.OrdinalIgnoreCase);

    var categorySeedId = categoryIds["Home Appliances"];
    var brandSeedId = brandIds["Volna Tech"];

    if (categoryIds.TryGetValue("Default Category", out var defaultCategoryId) && defaultCategoryId != categorySeedId)
    {
        var productsInDefaultCategory = db.Products.Where(p => p.CategoryId == defaultCategoryId).ToList();
        foreach (var product in productsInDefaultCategory)
            product.CategoryId = categorySeedId;

        var subCategoriesInDefault = db.Set<SubCategory>().Where(s => s.CategoryId == defaultCategoryId).ToList();
        foreach (var sub in subCategoriesInDefault)
            sub.CategoryId = categorySeedId;

        var defaultCategory = db.Categories.FirstOrDefault(c => c.Id == defaultCategoryId);
        if (defaultCategory != null)
            db.Categories.Remove(defaultCategory);

        db.SaveChanges();
        categoryIds = db.Categories.ToDictionary(x => x.Name, x => x.Id, StringComparer.OrdinalIgnoreCase);
    }

    if (brandIds.TryGetValue("Default Brand", out var defaultBrandId) && defaultBrandId != brandSeedId)
    {
        var productsInDefaultBrand = db.Products.Where(p => p.BrandId == defaultBrandId).ToList();
        foreach (var product in productsInDefaultBrand)
            product.BrandId = brandSeedId;

        var defaultBrand = db.Brands.FirstOrDefault(b => b.Id == defaultBrandId);
        if (defaultBrand != null)
            db.Brands.Remove(defaultBrand);

        db.SaveChanges();
        brandIds = db.Brands.ToDictionary(x => x.Name, x => x.Id, StringComparer.OrdinalIgnoreCase);
    }
    var nowSeed = DateTime.UtcNow;

    var sampleProducts = new List<Product>
    {
        new()
        {
            Name = "Volna Smart TV 55",
            Description = "4K UHD smart TV with vivid HDR panel.",
            Price = 4999,
            OldPrice = 5499,
            DiscountPercent = 9,
            ImageUrl = "https://images.unsplash.com/photo-1593784991095-a205069470b6?auto=format&fit=crop&w=1200&q=80",
            CategoryId = categorySeedId,
            BrandId = brandSeedId,
            StockQuantity = 12,
            IsPopular = true,
            IsInstallmentAvailable = true,
            InstallmentMonths = 12,
            CreatedAt = nowSeed
        },
        new()
        {
            Name = "Volna Frost 420",
            Description = "No-frost refrigerator with multi-air flow cooling.",
            Price = 3890,
            OldPrice = 4250,
            DiscountPercent = 8,
            ImageUrl = "https://images.unsplash.com/photo-1586208958839-06c17cacdf08?auto=format&fit=crop&w=1200&q=80",
            CategoryId = categorySeedId,
            BrandId = brandSeedId,
            StockQuantity = 8,
            IsPopular = true,
            IsInstallmentAvailable = true,
            InstallmentMonths = 10,
            CreatedAt = nowSeed.AddMinutes(-10)
        },
        new()
        {
            Name = "Volna Wash Pro",
            Description = "Front-load washing machine, 9kg, silent drive.",
            Price = 2999,
            OldPrice = 3399,
            DiscountPercent = 11,
            ImageUrl = "https://images.unsplash.com/photo-1626806787461-102c1bfaaea1?auto=format&fit=crop&w=1200&q=80",
            CategoryId = categorySeedId,
            BrandId = brandSeedId,
            StockQuantity = 10,
            IsPopular = true,
            IsInstallmentAvailable = true,
            InstallmentMonths = 9,
            CreatedAt = nowSeed.AddMinutes(-20)
        },
        new()
        {
            Name = "Volna Air Pure X",
            Description = "HEPA purifier with smart PM2.5 monitoring.",
            Price = 1450,
            ImageUrl = "https://images.unsplash.com/photo-1631549916768-4119b4123a8f?auto=format&fit=crop&w=1200&q=80",
            CategoryId = categorySeedId,
            BrandId = brandSeedId,
            StockQuantity = 15,
            IsPopular = false,
            IsInstallmentAvailable = true,
            InstallmentMonths = 6,
            CreatedAt = nowSeed.AddMinutes(-30)
        },
        new()
        {
            Name = "Volna Wave Microwave",
            Description = "900W microwave oven with grill mode.",
            Price = 1190,
            ImageUrl = "https://images.unsplash.com/photo-1574269909862-7e1d70bb8078?auto=format&fit=crop&w=1200&q=80",
            CategoryId = categorySeedId,
            BrandId = brandSeedId,
            StockQuantity = 14,
            IsPopular = false,
            IsInstallmentAvailable = false,
            CreatedAt = nowSeed.AddMinutes(-40)
        },
        new()
        {
            Name = "Volna Sound Max",
            Description = "Wireless home speaker with deep bass.",
            Price = 980,
            ImageUrl = "https://images.unsplash.com/photo-1589003077984-894e133dabab?auto=format&fit=crop&w=1200&q=80",
            CategoryId = categorySeedId,
            BrandId = brandSeedId,
            StockQuantity = 20,
            IsPopular = true,
            IsInstallmentAvailable = false,
            CreatedAt = nowSeed.AddMinutes(-50)
        },
        new()
        {
            Name = "Volna Gamer Pro 16",
            Description = "Gaming laptop 16-inch, RTX-class graphics and fast SSD.",
            Price = 8990,
            OldPrice = 9590,
            DiscountPercent = 6,
            ImageUrl = "https://images.unsplash.com/photo-1593642634443-44adaa06623a?auto=format&fit=crop&w=1200&q=80",
            CategoryId = categorySeedId,
            BrandId = brandSeedId,
            StockQuantity = 6,
            IsPopular = true,
            IsInstallmentAvailable = true,
            InstallmentMonths = 18,
            CreatedAt = nowSeed.AddMinutes(-60)
        },
        new()
        {
            Name = "Volna Breeze AC 12",
            Description = "Inverter air conditioner with rapid cooling mode.",
            Price = 4590,
            OldPrice = 4990,
            DiscountPercent = 8,
            ImageUrl = "https://images.unsplash.com/photo-1581276879432-15a19d654956?auto=format&fit=crop&w=1200&q=80",
            CategoryId = categorySeedId,
            BrandId = brandSeedId,
            StockQuantity = 9,
            IsPopular = true,
            IsInstallmentAvailable = true,
            InstallmentMonths = 12,
            CreatedAt = nowSeed.AddMinutes(-70)
        },
        new()
        {
            Name = "Volna Cook Master 4",
            Description = "Built-in electric oven with 12 cooking programs.",
            Price = 3490,
            OldPrice = 3790,
            DiscountPercent = 7,
            ImageUrl = "https://images.unsplash.com/photo-1577048982766-5cb3b4d0fd8e?auto=format&fit=crop&w=1200&q=80",
            CategoryId = categorySeedId,
            BrandId = brandSeedId,
            StockQuantity = 7,
            IsPopular = false,
            IsInstallmentAvailable = true,
            InstallmentMonths = 9,
            CreatedAt = nowSeed.AddMinutes(-80)
        },
        new()
        {
            Name = "Volna Jet Vacuum V2",
            Description = "Cordless vacuum cleaner with turbo brush.",
            Price = 1690,
            ImageUrl = "https://images.unsplash.com/photo-1558317374-067fb5f30001?auto=format&fit=crop&w=1200&q=80",
            CategoryId = categorySeedId,
            BrandId = brandSeedId,
            StockQuantity = 16,
            IsPopular = true,
            IsInstallmentAvailable = true,
            InstallmentMonths = 6,
            CreatedAt = nowSeed.AddMinutes(-90)
        },
        new()
        {
            Name = "Volna Chef Blender X",
            Description = "High-speed blender for smoothies and sauces.",
            Price = 690,
            ImageUrl = "https://images.unsplash.com/photo-1570222094114-d054a817e56b?auto=format&fit=crop&w=1200&q=80",
            CategoryId = categorySeedId,
            BrandId = brandSeedId,
            StockQuantity = 24,
            IsPopular = false,
            IsInstallmentAvailable = false,
            CreatedAt = nowSeed.AddMinutes(-100)
        },
        new()
        {
            Name = "Volna Steam Iron S9",
            Description = "Steam iron with ceramic soleplate and anti-drip system.",
            Price = 420,
            ImageUrl = "https://images.unsplash.com/photo-1594223274512-ad4803739b7c?auto=format&fit=crop&w=1200&q=80",
            CategoryId = categorySeedId,
            BrandId = brandSeedId,
            StockQuantity = 25,
            IsPopular = false,
            IsInstallmentAvailable = false,
            CreatedAt = nowSeed.AddMinutes(-110)
        },
        new()
        {
            Name = "Volna Coffee One Touch",
            Description = "Automatic coffee machine with cappuccino mode.",
            Price = 2590,
            OldPrice = 2890,
            DiscountPercent = 10,
            ImageUrl = "https://images.unsplash.com/photo-1517701550927-30cf4ba1f9d1?auto=format&fit=crop&w=1200&q=80",
            CategoryId = categorySeedId,
            BrandId = brandSeedId,
            StockQuantity = 11,
            IsPopular = true,
            IsInstallmentAvailable = true,
            InstallmentMonths = 8,
            CreatedAt = nowSeed.AddMinutes(-120)
        },
        new()
        {
            Name = "Volna Robo Clean R1",
            Description = "Smart robot vacuum with LiDAR navigation.",
            Price = 2190,
            OldPrice = 2490,
            DiscountPercent = 12,
            ImageUrl = "https://images.unsplash.com/photo-1581578731548-c64695cc6952?auto=format&fit=crop&w=1200&q=80",
            CategoryId = categorySeedId,
            BrandId = brandSeedId,
            StockQuantity = 13,
            IsPopular = true,
            IsInstallmentAvailable = true,
            InstallmentMonths = 7,
            CreatedAt = nowSeed.AddMinutes(-130)
        },
        new()
        {
            Name = "Volna Cinema Bar 7.1",
            Description = "Premium soundbar system with wireless subwoofer.",
            Price = 3290,
            OldPrice = 3590,
            DiscountPercent = 8,
            ImageUrl = "https://images.unsplash.com/photo-1545454675-3531b543be5d?auto=format&fit=crop&w=1200&q=80",
            CategoryId = categorySeedId,
            BrandId = brandSeedId,
            StockQuantity = 9,
            IsPopular = true,
            IsInstallmentAvailable = true,
            InstallmentMonths = 8,
            CreatedAt = nowSeed.AddMinutes(-140)
        },
        new()
        {
            Name = "Volna Air Fry Master",
            Description = "Digital air fryer with 8 cooking presets.",
            Price = 990,
            OldPrice = 1190,
            DiscountPercent = 17,
            ImageUrl = "https://images.unsplash.com/photo-1612198790709-0ff08cb726e8?auto=format&fit=crop&w=1200&q=80",
            CategoryId = categorySeedId,
            BrandId = brandSeedId,
            StockQuantity = 18,
            IsPopular = true,
            IsInstallmentAvailable = false,
            CreatedAt = nowSeed.AddMinutes(-150)
        },
        new()
        {
            Name = "Volna Smart Kettle K7",
            Description = "Wi-Fi kettle with temperature presets and app control.",
            Price = 520,
            ImageUrl = "https://images.unsplash.com/photo-1570222094114-d054a817e56b?auto=format&fit=crop&w=1200&q=80",
            CategoryId = categorySeedId,
            BrandId = brandSeedId,
            StockQuantity = 27,
            IsPopular = false,
            IsInstallmentAvailable = false,
            CreatedAt = nowSeed.AddMinutes(-160)
        },
        new()
        {
            Name = "Volna Nano Purifier P3",
            Description = "Compact purifier for bedroom and office spaces.",
            Price = 1280,
            OldPrice = 1490,
            DiscountPercent = 14,
            ImageUrl = "https://images.unsplash.com/photo-1602810318383-e386cc2a3ccf?auto=format&fit=crop&w=1200&q=80",
            CategoryId = categorySeedId,
            BrandId = brandSeedId,
            StockQuantity = 21,
            IsPopular = true,
            IsInstallmentAvailable = true,
            InstallmentMonths = 6,
            CreatedAt = nowSeed.AddMinutes(-170)
        },
        new()
        {
            Name = "Volna Ice Maker Mini",
            Description = "Countertop ice maker for home and office use.",
            Price = 1430,
            OldPrice = 1590,
            DiscountPercent = 10,
            ImageUrl = "https://images.unsplash.com/photo-1556911220-bff31c812dba?auto=format&fit=crop&w=1200&q=80",
            CategoryId = categorySeedId,
            BrandId = brandSeedId,
            StockQuantity = 12,
            IsPopular = false,
            IsInstallmentAvailable = true,
            InstallmentMonths = 5,
            CreatedAt = nowSeed.AddMinutes(-180)
        },
        new()
        {
            Name = "Volna Dishwasher D60",
            Description = "60 cm dishwasher with auto eco and intensive modes.",
            Price = 4120,
            OldPrice = 4490,
            DiscountPercent = 8,
            ImageUrl = "https://images.unsplash.com/photo-1626806787461-102c1bfaaea1?auto=format&fit=crop&w=1200&q=80",
            CategoryId = categorySeedId,
            BrandId = brandSeedId,
            StockQuantity = 8,
            IsPopular = true,
            IsInstallmentAvailable = true,
            InstallmentMonths = 12,
            CreatedAt = nowSeed.AddMinutes(-190)
        },
        new()
        {
            Name = "Volna Smart Fan F8",
            Description = "Silent smart fan with night mode and timer.",
            Price = 760,
            ImageUrl = "https://images.unsplash.com/photo-1578632767115-351597cf2477?auto=format&fit=crop&w=1200&q=80",
            CategoryId = categorySeedId,
            BrandId = brandSeedId,
            StockQuantity = 32,
            IsPopular = false,
            IsInstallmentAvailable = false,
            CreatedAt = nowSeed.AddMinutes(-200)
        },
        new()
        {
            Name = "Volna Pro Mixer M9",
            Description = "Stand mixer with metal gear and multiple attachments.",
            Price = 1740,
            OldPrice = 1990,
            DiscountPercent = 12,
            ImageUrl = "https://images.unsplash.com/photo-1610701596007-11502861dcfa?auto=format&fit=crop&w=1200&q=80",
            CategoryId = categorySeedId,
            BrandId = brandSeedId,
            StockQuantity = 15,
            IsPopular = true,
            IsInstallmentAvailable = true,
            InstallmentMonths = 6,
            CreatedAt = nowSeed.AddMinutes(-210)
        },
        new()
        {
            Name = "Volna Smart Heater H10",
            Description = "Energy-efficient room heater with thermostat control.",
            Price = 1320,
            OldPrice = 1490,
            DiscountPercent = 11,
            ImageUrl = "https://images.unsplash.com/photo-1544723795-3fb6469f5b39?auto=format&fit=crop&w=1200&q=80",
            CategoryId = categorySeedId,
            BrandId = brandSeedId,
            StockQuantity = 19,
            IsPopular = true,
            IsInstallmentAvailable = true,
            InstallmentMonths = 5,
            CreatedAt = nowSeed.AddMinutes(-220)
        },
        new()
        {
            Name = "Volna Mini Projector P8",
            Description = "Portable projector with full HD support and wireless casting.",
            Price = 2740,
            OldPrice = 3090,
            DiscountPercent = 12,
            ImageUrl = "https://images.unsplash.com/photo-1527443224154-c4a3942d3acf?auto=format&fit=crop&w=1200&q=80",
            CategoryId = categorySeedId,
            BrandId = brandSeedId,
            StockQuantity = 10,
            IsPopular = true,
            IsInstallmentAvailable = true,
            InstallmentMonths = 9,
            CreatedAt = nowSeed.AddMinutes(-230)
        },
        new()
        {
            Name = "Volna Blender Go B2",
            Description = "Compact personal blender for shakes and smoothies.",
            Price = 450,
            ImageUrl = "https://images.unsplash.com/photo-1514995669114-6081e934b693?auto=format&fit=crop&w=1200&q=80",
            CategoryId = categorySeedId,
            BrandId = brandSeedId,
            StockQuantity = 28,
            IsPopular = false,
            IsInstallmentAvailable = false,
            CreatedAt = nowSeed.AddMinutes(-240)
        },
        new()
        {
            Name = "Volna Water Dispenser WD1",
            Description = "Hot/cold water dispenser for home and office.",
            Price = 1180,
            OldPrice = 1330,
            DiscountPercent = 11,
            ImageUrl = "https://images.unsplash.com/photo-1556911220-e15b29be8c8f?auto=format&fit=crop&w=1200&q=80",
            CategoryId = categorySeedId,
            BrandId = brandSeedId,
            StockQuantity = 14,
            IsPopular = false,
            IsInstallmentAvailable = true,
            InstallmentMonths = 4,
            CreatedAt = nowSeed.AddMinutes(-250)
        }
    };

    var productCategoryMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["Volna Smart TV 55"] = "TV and Audio",
        ["Volna Sound Max"] = "TV and Audio",
        ["Volna Cinema Bar 7.1"] = "TV and Audio",
        ["Volna Mini Projector P8"] = "TV and Audio",
        ["Volna Breeze AC 12"] = "Climate",
        ["Volna Smart Fan F8"] = "Climate",
        ["Volna Smart Heater H10"] = "Climate",
        ["Volna Wave Microwave"] = "Kitchen",
        ["Volna Chef Blender X"] = "Kitchen",
        ["Volna Coffee One Touch"] = "Kitchen",
        ["Volna Air Fry Master"] = "Kitchen",
        ["Volna Smart Kettle K7"] = "Kitchen",
        ["Volna Pro Mixer M9"] = "Kitchen",
        ["Volna Blender Go B2"] = "Kitchen",
        ["Volna Frost 420"] = "Home Appliances",
        ["Volna Wash Pro"] = "Home Appliances",
        ["Volna Cook Master 4"] = "Home Appliances",
        ["Volna Ice Maker Mini"] = "Home Appliances",
        ["Volna Dishwasher D60"] = "Home Appliances",
        ["Volna Jet Vacuum V2"] = "Cleaning",
        ["Volna Robo Clean R1"] = "Cleaning",
        ["Volna Steam Iron S9"] = "Cleaning",
        ["Volna Air Pure X"] = "Cleaning",
        ["Volna Nano Purifier P3"] = "Cleaning",
        ["Volna Gamer Pro 16"] = "Computers",
        ["Volna Water Dispenser WD1"] = "Home Appliances"
    };

    var productBrandMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["Volna Smart TV 55"] = "Samsung",
        ["Volna Frost 420"] = "LG",
        ["Volna Wash Pro"] = "Bosch",
        ["Volna Air Pure X"] = "Xiaomi",
        ["Volna Wave Microwave"] = "LG",
        ["Volna Sound Max"] = "Samsung",
        ["Volna Gamer Pro 16"] = "Xiaomi",
        ["Volna Breeze AC 12"] = "LG",
        ["Volna Cook Master 4"] = "Bosch",
        ["Volna Jet Vacuum V2"] = "Xiaomi",
        ["Volna Chef Blender X"] = "Bosch",
        ["Volna Steam Iron S9"] = "Bosch",
        ["Volna Coffee One Touch"] = "Samsung",
        ["Volna Robo Clean R1"] = "Xiaomi",
        ["Volna Cinema Bar 7.1"] = "Samsung",
        ["Volna Air Fry Master"] = "Xiaomi",
        ["Volna Smart Kettle K7"] = "Xiaomi",
        ["Volna Nano Purifier P3"] = "Xiaomi",
        ["Volna Ice Maker Mini"] = "LG",
        ["Volna Dishwasher D60"] = "Bosch",
        ["Volna Smart Fan F8"] = "Xiaomi",
        ["Volna Pro Mixer M9"] = "Bosch",
        ["Volna Smart Heater H10"] = "Xiaomi",
        ["Volna Mini Projector P8"] = "Samsung",
        ["Volna Blender Go B2"] = "Xiaomi",
        ["Volna Water Dispenser WD1"] = "LG"
    };

    foreach (var product in sampleProducts)
    {
        if (productCategoryMap.TryGetValue(product.Name, out var catName) && categoryIds.TryGetValue(catName, out var catId))
            product.CategoryId = catId;

        if (productBrandMap.TryGetValue(product.Name, out var brandName) && brandIds.TryGetValue(brandName, out var bId))
            product.BrandId = bId;
    }

    var existingNames = db.Products.Select(p => p.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
    var toInsert = sampleProducts.Where(p => !existingNames.Contains(p.Name)).ToList();
    if (toInsert.Count > 0)
    {
        db.Products.AddRange(toInsert);
        db.SaveChanges();
    }

    var existingProducts = db.Products.Where(p => productCategoryMap.Keys.Contains(p.Name)).ToList();
    var hasProductRebalance = false;
    foreach (var product in existingProducts)
    {
        if (productCategoryMap.TryGetValue(product.Name, out var catName) && categoryIds.TryGetValue(catName, out var catId) && product.CategoryId != catId)
        {
            product.CategoryId = catId;
            hasProductRebalance = true;
        }

        if (productBrandMap.TryGetValue(product.Name, out var bName) && brandIds.TryGetValue(bName, out var bId) && product.BrandId != bId)
        {
            product.BrandId = bId;
            hasProductRebalance = true;
        }
    }

    if (hasProductRebalance)
        db.SaveChanges();

    var sampleBanners = new List<Banner>
    {
        new()
        {
            Title = "Spring Electronics Deals",
            ImageUrl = "https://images.unsplash.com/photo-1518770660439-4636190af475?auto=format&fit=crop&w=1400&q=80",
            Link = "/catalog"
        },
        new()
        {
            Title = "Installment Week",
            ImageUrl = "https://images.unsplash.com/photo-1541807084-5c52b6b3adef?auto=format&fit=crop&w=1400&q=80",
            Link = "/installment"
        }
    };

    var existingBannerTitles = db.Banners.Select(x => x.Title).ToHashSet(StringComparer.OrdinalIgnoreCase);
    var bannersToInsert = sampleBanners.Where(x => !existingBannerTitles.Contains(x.Title)).ToList();
    if (bannersToInsert.Count > 0)
    {
        db.Banners.AddRange(bannersToInsert);
        db.SaveChanges();
    }

    var samplePromotions = new List<Promotion>
    {
        new()
        {
            Title = "Smart Home Bundle",
            Description = "Save up to 15% on selected smart appliances.",
            StartDate = DateTime.UtcNow.Date,
            EndDate = DateTime.UtcNow.Date.AddDays(21),
            BannerImage = "https://images.unsplash.com/photo-1558002038-1055907df827?auto=format&fit=crop&w=1200&q=80"
        },
        new()
        {
            Title = "Weekend Flash Sale",
            Description = "Limited-time discounts on kitchen electronics.",
            StartDate = DateTime.UtcNow.Date,
            EndDate = DateTime.UtcNow.Date.AddDays(7),
            BannerImage = "https://images.unsplash.com/photo-1484704849700-f032a568e944?auto=format&fit=crop&w=1200&q=80"
        }
    };

    var existingPromotionTitles = db.Promotions.Select(x => x.Title).ToHashSet(StringComparer.OrdinalIgnoreCase);
    var promotionsToInsert = samplePromotions.Where(x => !existingPromotionTitles.Contains(x.Title)).ToList();
    if (promotionsToInsert.Count > 0)
    {
        db.Promotions.AddRange(promotionsToInsert);
        db.SaveChanges();
    }

    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    foreach (var roleName in new[] { "SuperAdmin", "Admin", "User" })
    {
        if (!await roleManager.RoleExistsAsync(roleName))
            await roleManager.CreateAsync(new IdentityRole(roleName));
    }

    const string adminEmail = "admin@volna.tj";
    const string adminPassword = "Admin123";
    var adminUser = await userManager.FindByEmailAsync(adminEmail);
    if (adminUser == null)
    {
        adminUser = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            FullName = "Volna Super Admin",
            CreatedAt = DateTime.UtcNow
        };
        var createAdmin = await userManager.CreateAsync(adminUser, adminPassword);
        if (createAdmin.Succeeded)
            await userManager.AddToRoleAsync(adminUser, "SuperAdmin");
    }
    else if (!await userManager.IsInRoleAsync(adminUser, "SuperAdmin"))
    {
        await userManager.AddToRoleAsync(adminUser, "SuperAdmin");
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("frontend");
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
