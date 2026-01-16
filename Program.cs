using Microsoft.EntityFrameworkCore;
using phoneCaseReworked.Models;
using phoneCaseReworked.Repositories;
using phoneCaseReworked.Services;
using QuestPDF.Infrastructure;

// Configure QuestPDF license (Community license is free)
QuestPDF.Settings.License = LicenseType.Community;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<PhoneCaseDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IProductMetaRepository, SqlProductMetaRepository>();
builder.Services.AddScoped<IVendorRepository, SqlVendorRepository>();
builder.Services.AddScoped<IPurchaseRepository, SqlPurchaseRepository>();
builder.Services.AddScoped<IPaymentRepository, SqlPaymentRepository>();

// Financial module repositories
builder.Services.AddScoped<IBankAccountRepository, SqlBankAccountRepository>();
builder.Services.AddScoped<IExpenseCategoryRepository, SqlExpenseCategoryRepository>();
builder.Services.AddScoped<IExpenseRepository, SqlExpenseRepository>();
builder.Services.AddScoped<ICourierRepository, SqlCourierRepository>();
builder.Services.AddScoped<IAccountTransferRepository, SqlAccountTransferRepository>();
builder.Services.AddScoped<ICashPurchaseRepository, SqlCashPurchaseRepository>();
builder.Services.AddScoped<ICustomerAdvanceRepository, SqlCustomerAdvanceRepository>();

// PDF service
builder.Services.AddScoped<IPdfService, PdfService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=ProductMeta}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
