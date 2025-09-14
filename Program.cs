using System;
using EventSphere.Models.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


// Configure Entity Framework with SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Data")));

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Seed demo data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    // Create database and schema if they do not exist (no migrations required for demo)
    db.Database.EnsureCreated();
    if (!db.Users.Any())
    {
        var admin = new EventSphere.Models.User { FirstName = "System", LastName = "Admin", Email = "admin@example.com", Role = "Admin", Status = "Approved" };
        var organizer = new EventSphere.Models.User { FirstName = "Olivia", LastName = "Organizer", Email = "org@example.com", Role = "Organizer", Status = "Approved" };
        db.Users.AddRange(admin, organizer);
        db.SaveChanges();

        db.Events.AddRange(new EventSphere.Models.Event
        {
            Title = "Tech Fest 2025",
            Description = "Annual technical festival.",
            EventDate = DateTime.UtcNow.AddDays(10),
            OrganizerId = organizer.Id,
            Status = "Approved",
            MaxAttendees = 200,
            Category = "Technical",
            Venue = "Auditorium"
        }, new EventSphere.Models.Event
        {
            Title = "Cultural Night",
            Description = "An evening of performances.",
            EventDate = DateTime.UtcNow.AddDays(20),
            OrganizerId = organizer.Id,
            Status = "Pending",
            MaxAttendees = 150,
            Category = "Cultural",
            Venue = "Main Lawn"
        });
        db.SaveChanges();

        db.Announcements.AddRange(
            new EventSphere.Models.Announcement { Title = "Welcome", Content = "Welcome to EventSphere!" },
            new EventSphere.Models.Announcement { Title = "New Events", Content = "Check out upcoming events this month." }
        );
        db.SaveChanges();

        var evt = db.Events.First();
        db.Galleries.AddRange(
            new EventSphere.Models.Gallery { EventId = evt.Id, FileType = "image", FileUrl = "/favicon.ico", Caption = "Event Poster" }
        );
        db.SaveChanges();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

// Expose current role from cookie via a simple middleware
app.Use(async (context, next) =>
{
    var role = context.Request.Cookies["role"] ?? "Visitor";
    context.Items["role"] = role;
    await next();
});

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
