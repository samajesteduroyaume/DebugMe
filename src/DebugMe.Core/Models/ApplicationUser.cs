using System;
using Microsoft.AspNetCore.Identity;

namespace DebugMe.Core.Models;

public class ApplicationUser : IdentityUser
{
    public Guid? TeamId { get; set; }
    public virtual Team? Team { get; set; }
}
