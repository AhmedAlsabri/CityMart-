using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SOOQ2025.ApiController;              
using SOOQ2025.Date;
using SOOQ2025.Models;
using SOOQ2025.Repository.Implemention;
using SOOQ2025.Repository.Interface;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddIdentity<User, IdentityRole>(

    options =>
    {
        options.Password.RequireDigit = false;
        options.Password.RequiredLength = 8;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireLowercase = false;
    }

    ).AddEntityFrameworkStores<SOOQ2025Context>().AddDefaultTokenProviders();

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<SOOQ2025Context>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("First-connection")).EnableSensitiveDataLogging());


builder.Services.AddScoped<IGenericRepositry<User>, GenericRepositry<User>>();
builder.Services.AddScoped<IRetrailRepositry, RetrailRepositry>();
builder.Services.AddScoped<IGenericRepositry<Sector>, GenericRepositry<Sector>>();
builder.Services.AddScoped<ISectorRepositry, SectorRepositry>();
builder.Services.AddScoped<IGenericRepositry<Wholesaler>, GenericRepositry<Wholesaler>>();
builder.Services.AddScoped<IWholesalerRepositry , WholesalerRepositry>();
builder.Services.AddScoped<IUserRepositry, UserRepositry>();
builder.Services.AddScoped<ISectionRepositry, SectionRepositry>();
builder.Services.AddScoped<IProductRepositry, ProductRepositry>();
builder.Services.AddScoped<IOrdersRepositry, OrdersRepositry>();
builder.Services.AddScoped<IGenericRepositry<Categories>, GenericRepositry<Categories>>();
builder.Services.AddScoped<ICategoriesRepositry, CategoriesRepositry>();

builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{

    app.UseExceptionHandler("/Home/Error");
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles();
app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    //CategoriesApiController
    pattern: "{controller=Home}/{action=Index}/{id?}");
   // pattern: "{controller= sectorApi}/{id?}");
app.Run();
