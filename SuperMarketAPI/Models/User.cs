 using System;
using System.Collections.Generic;

namespace SuperMarketAPI.Models;

public partial class User
{
    public int UserId { get; set; }

    public string UserName { get; set; } = null!;

    public string UserPassword { get; set; } = null!;

    public string UserRole { get; set; } = null!;

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
