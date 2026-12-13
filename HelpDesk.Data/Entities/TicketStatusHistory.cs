using System;
using System.Collections.Generic;

namespace HelpDesk.Data.Entities;

public partial class TicketStatusHistory
{
    public int Id { get; set; }

    public int IdTicket { get; set; }

    public int? IdFromStatus { get; set; }

    public int IdToStatus { get; set; }

    public DateTime ChangedAt { get; set; }

    public int? IdChangedBy { get; set; }

    public virtual Employee? IdChangedByNavigation { get; set; }

    public virtual TicketsStatus? IdFromStatusNavigation { get; set; }

    public virtual Ticket IdTicketNavigation { get; set; } = null!;

    public virtual TicketsStatus IdToStatusNavigation { get; set; } = null!;
}
