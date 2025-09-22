/*
* ====================================================================================
* Affiliate Portal - FINAL CORRECTED VERSION
* This is the master file for your application's setup and database model.
* ====================================================================================
*/

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AffiliatePortal;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // --- Database Connection ---
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));

        // --- Identity (User Management) ---
        builder.Services.AddDefaultIdentity<Affiliate>(options => options.SignIn.RequireConfirmedAccount = false)
            .AddEntityFrameworkStores<ApplicationDbContext>();

        // --- Razor Pages Service ---
        builder.Services.AddRazorPages(options =>
        {
            options.Conventions.AuthorizePage("/Dashboard");
        });

        var app = builder.Build();

        // Enable detailed errors in dev (shows yellow screen for exceptions/404s)
        if (app.Environment.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
            app.UseStatusCodePagesWithReExecute("/Error?status={0}");  // Catches 404s too, redirects to Error.cshtml with details
        }

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseStaticFiles();
        app.UseRouting();

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapRazorPages();

        app.Run();
    }
}

// ====================================================================================
// DATABASE & ENTITY MODELS
// ====================================================================================

public class ApplicationDbContext : IdentityDbContext<Affiliate>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<Customer> Customers { get; set; }
    public DbSet<Subscription> Subscriptions { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Commission> Commissions { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Affiliate>()
            .HasOne(a => a.UplineAffiliate)
            .WithMany(a => a.DownlineAffiliates)
            .HasForeignKey(a => a.UplineAffiliateId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.ClientSetNull);

        builder.Entity<Subscription>()
            .HasOne(s => s.Customer)
            .WithMany()
            .HasForeignKey(s => s.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Transaction>()
            .HasOne(t => t.Subscription)
            .WithMany()
            .HasForeignKey(t => t.SubscriptionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Commission>()
            .HasOne(c => c.Transaction)
            .WithMany()
            .HasForeignKey(c => c.TransactionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

// Your custom user class
public class Affiliate : IdentityUser
{
    [Required]
    [StringLength(100)]
    public string FirstName { get; set; } = null!;

    [Required]
    [StringLength(100)]
    public string LastName { get; set; } = null!;

    [Required]
    [StringLength(50)]
    public string ReferralCode { get; set; } = null!;

    public DateTime DateRegistered { get; set; } = DateTime.UtcNow;

    public string? UplineAffiliateId { get; set; }
    [ForeignKey("UplineAffiliateId")]
    public virtual Affiliate? UplineAffiliate { get; set; }
    public virtual ICollection<Affiliate> DownlineAffiliates { get; set; } = new List<Affiliate>();
}

public class Customer
{
    [Key]
    public int CustomerId { get; set; }
    public string StripeCustomerId { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;
}

public class Subscription
{
    [Key]
    public int SubscriptionId { get; set; }
    public string StripeSubscriptionId { get; set; } = null!;
    public int CustomerId { get; set; }
    public string PlanName { get; set; } = null!;
    [Column(TypeName = "decimal(18, 2)")]
    public decimal Amount { get; set; }
    public string Status { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    [ForeignKey("CustomerId")]
    public virtual Customer Customer { get; set; } = null!;
}

public class Transaction
{
    [Key]
    public int TransactionId { get; set; }
    public string StripeTransactionId { get; set; } = null!;
    public int SubscriptionId { get; set; }
    [Column(TypeName = "decimal(18, 2)")]
    public decimal Amount { get; set; }
    public DateTime TransactionDate { get; set; }
    public string ReferringAffiliateId { get; set; } = null!;

    [ForeignKey("SubscriptionId")]
    public virtual Subscription Subscription { get; set; } = null!;

    [ForeignKey("ReferringAffiliateId")]
    public virtual Affiliate ReferringAffiliate { get; set; } = null!;
}

public class Commission
{
    [Key]
    public int CommissionId { get; set; }
    public int TransactionId { get; set; }
    public string AffiliateId { get; set; } = null!;
    [Column(TypeName = "decimal(18, 2)")]
    public decimal Amount { get; set; }
    public int TierLevel { get; set; }
    public string Status { get; set; } = "Unpaid";
    public DateTime DateGenerated { get; set; } = DateTime.UtcNow;

    [ForeignKey("TransactionId")]
    public virtual Transaction Transaction { get; set; } = null!;
    [ForeignKey("AffiliateId")]
    public virtual Affiliate Affiliate { get; set; } = null!;
}

