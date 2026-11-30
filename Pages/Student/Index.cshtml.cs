using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace KeycloakStudentDemo.Pages.Student;

[Authorize]
public class IndexModel : PageModel
{
    public string DisplayName { get; private set; } = "Student";
    public string Initials { get; private set; } = "S";
    public string? Email { get; private set; }
    public string? Username { get; private set; }
    public string Subject { get; private set; } = "—";
    public IReadOnlyList<Claim> Claims { get; private set; } = [];

    public void OnGet()
    {
        var principal = User;
        DisplayName = principal.FindFirst("name")?.Value
            ?? principal.FindFirst("preferred_username")?.Value
            ?? principal.Identity?.Name
            ?? "Student";
        Initials = string.Join("", DisplayName.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2).Select(x => char.ToUpperInvariant(x[0])));
        Email = principal.FindFirst("email")?.Value;
        Username = principal.FindFirst("preferred_username")?.Value;
        Subject = principal.FindFirst("sub")?.Value ?? "—";
        Claims = principal.Claims.OrderBy(c => c.Type).ToArray();
    }
}
