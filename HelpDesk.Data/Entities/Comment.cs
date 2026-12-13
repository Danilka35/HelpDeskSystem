using System;
using System.Collections.Generic;

namespace HelpDesk.Data.Entities;

public partial class Comment
{
    public int Id { get; set; }

    public int IdTicket { get; set; }

    public int IdAuthor { get; set; }

    public string Content { get; set; } = null!;

    public DateTime CreatedAt { get; set; }

    public virtual Employee IdAuthorNavigation { get; set; } = null!;

    public virtual Ticket IdTicketNavigation { get; set; } = null!;
}
