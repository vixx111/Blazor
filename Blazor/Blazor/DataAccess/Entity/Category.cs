using System;
using System.Collections.Generic;

namespace Blazor.DataAccess.Entity;

public partial class Category
{
    public int CategoryId { get; set; }

    public string Name { get; set; } = null!;

    public string Description { get; set; } = null!;

    public virtual ICollection<Article> Articles { get; set; } = new List<Article>();
}
