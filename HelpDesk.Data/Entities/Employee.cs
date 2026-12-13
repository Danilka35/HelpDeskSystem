using System;
using System.Collections.Generic;

namespace HelpDesk.Data.Entities;

public partial class Employee
{
    public int Id { get; set; }

    public string Surname { get; set; } = null!;

    public string Name { get; set; } = null!;

    public string? Patronymic { get; set; }

    public int IdJobTitle { get; set; }

    public int? IdSubdivision { get; set; }

    public bool IsDeleted { get; set; }

    public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();

    public virtual JobTitle IdJobTitleNavigation { get; set; } = null!;

    public virtual Subdivision? IdSubdivisionNavigation { get; set; }

    public virtual ICollection<Ticket> TicketIdAuthorNavigations { get; set; } = new List<Ticket>();

    public virtual ICollection<Ticket> TicketIdExecutorNavigations { get; set; } = new List<Ticket>();

    public virtual ICollection<TicketStatusHistory> TicketStatusHistories { get; set; } = new List<TicketStatusHistory>();
}
