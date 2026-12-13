using System;
using System.Collections.Generic;

namespace HelpDesk.Data.Entities;

public partial class TicketsStatus
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<TicketStatusHistory> TicketStatusHistoryIdFromStatusNavigations { get; set; } = new List<TicketStatusHistory>();

    public virtual ICollection<TicketStatusHistory> TicketStatusHistoryIdToStatusNavigations { get; set; } = new List<TicketStatusHistory>();

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
