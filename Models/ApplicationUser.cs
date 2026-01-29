using Microsoft.AspNetCore.Identity;

namespace IdentityTP.Models;

public class ApplicationUser: IdentityUser
{
    public string City { get; set; }
    
}