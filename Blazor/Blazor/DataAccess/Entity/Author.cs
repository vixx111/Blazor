using System;
using System.Collections.Generic;

namespace Blazor.DataAccess.Entity;

public partial class Author
{
    public int AuthorId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? MiddleName { get; set; }

    public string Email { get; set; } = null!;

    public string Phone { get; set; } = null!;

    public int Age { get; set; }

    public virtual ICollection<Article> Articles { get; set; } = new List<Article>();

    public virtual ICollection<Fee> Fees { get; set; } = new List<Fee>();
}
