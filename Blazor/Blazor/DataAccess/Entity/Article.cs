using System;
using System.Collections.Generic;

namespace Blazor.DataAccess.Entity;

public partial class Article
{
    public int ArticleId { get; set; }

    public string Title { get; set; } = null!;

    public string Content { get; set; } = null!;

    public DateTime PublicationDate { get; set; }

    public int JournalNumber { get; set; }

    public int AuthorId { get; set; }

    public int CategoryId { get; set; }

    public int FeeId { get; set; }

    public virtual Author Author { get; set; } = null!;

    public virtual Category Category { get; set; } = null!;

    public virtual Fee Fee { get; set; } = null!;
}
