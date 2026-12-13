using System;
using System.Collections.Generic;

namespace HelpDesk.Data.Entities;

public partial class Ticket
{
    public int Id { get; set; }

    public int IdAuthor { get; set; }

    public int IdEquipment { get; set; }

    public string Heading { get; set; } = null!;

    public string? Description { get; set; }

    public int IdPriority { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? IdExecutor { get; set; }

    public int IdStatus { get; set; }

    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public virtual Employee IdAuthorNavigation { get; set; } = null!;

    public virtual Equipment IdEquipmentNavigation { get; set; } = null!;

    public virtual Employee? IdExecutorNavigation { get; set; }

    public virtual TicketsPriority IdPriorityNavigation { get; set; } = null!;

    public virtual TicketsStatus IdStatusNavigation { get; set; } = null!;

    public virtual ICollection<TicketStatusHistory> TicketStatusHistories { get; set; } = new List<TicketStatusHistory>();
}
