using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Threading.Tasks;

namespace AffiliatePortal;

[Authorize]
public class DashboardModel : PageModel
{
    // We only need the UserManager for this page's logic.
    private readonly UserManager<Affiliate> _userManager;

    // The constructor is now simpler and only asks for one service.
    public DashboardModel(UserManager<Affiliate> userManager)
    {
        _userManager = userManager;
    }

    public string AffiliateFirstName { get; set; } = "Affiliate";
    public string ReferralCode { get; set; } = "N/A";

    public async Task<IActionResult> OnGetAsync()
    {
        try
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                // This part remains the same. It's good practice.
                return RedirectToPage("/Account/Logout", new { area = "Identity" });
            }

            AffiliateFirstName = user.FirstName ?? "New Affiliate";
            ReferralCode = user.ReferralCode ?? "CODE-PENDING";

            // If everything works, show the page.
            return Page();
        }
        catch (Exception ex)
        {
            // If an error still occurs, this will print it directly to the Output window.
            Console.WriteLine("--- DASHBOARD CRASH ---");
            Console.WriteLine(ex.ToString());
            Console.WriteLine("--- END DASHBOARD CRASH ---");

            // Redirect to the homepage to prevent the white screen.
            return RedirectToPage("/Index");
        }
    }
}

