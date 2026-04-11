using System;
using System.Collections.Generic;

namespace Blazor.DataAccess.Entity;

public partial class Fee
{
    public int FeeId { get; set; }

    public decimal Amount { get; set; }

    public DateTime PaymentDate { get; set; }

    public string Status { get; set; } = null!;

    public string? Description { get; set; }

    public int AuthorId { get; set; }

    public virtual ICollection<Article> Articles { get; set; } = new List<Article>();

    public virtual Author Author { get; set; } = null!;
}
