using Microsoft.AspNetCore.Identity;

namespace AspCore.Identity
{
    public class AdminIdentityUser : IdentityUser
    {
        public string DisplayName { get; set; } 
        public string RawPassword { get; set; } 
    }
}
