using Microsoft.AspNetCore.Identity;

namespace JobPortal.EntityModel
{
    public class ApplicationIdentityUser : IdentityUser
    {
        public int? OrgId { get; set; }
    }
}