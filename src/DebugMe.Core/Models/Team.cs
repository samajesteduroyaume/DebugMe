using System;
using System.Collections.Generic;

namespace DebugMe.Core.Models;

public class Team
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public virtual ICollection<ApplicationUser> Members { get; set; } = new List<ApplicationUser>();
}
