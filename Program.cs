using CAPA.Data;
using CAPA.Service;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();
builder.Services.AddHostedService<NotificationBackgroundService>();
builder.Services.AddAuthorization(options =>
{
    // Policy 1: Allows configuration and high-level approval
    options.AddPolicy("CanApproveWorkflow", policy =>
        policy.RequireRole("Admin", "QA Manager"));

    // Policy 2: Allows creation of new incidents
    options.AddPolicy("CanInitiateIncident", policy =>
        policy.RequireRole("Admin", "QA Manager", "Initiator"));

    // Policy 3: Allows editing of RCA and Action status
    options.AddPolicy("CanInvestigate", policy =>
        policy.RequireRole("Admin", "QA Manager", "Investigator", "Department Lead"));

    // Policy 4: Allows read-only access to all data
    options.AddPolicy("CanViewReports", policy =>
        policy.RequireRole("Admin", "QA Manager", "Department Lead", "Viewer"));
});

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<AppDbContext>();
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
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
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();
