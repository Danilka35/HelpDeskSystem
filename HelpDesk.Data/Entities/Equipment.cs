using System;
using System.Collections.Generic;

namespace HelpDesk.Data.Entities;

public partial class Equipment
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int? IdSubdivision { get; set; }

    public bool? IsDeleted { get; set; }

    public string InventoryNumber { get; set; } = null!;

    public virtual Subdivision? IdSubdivisionNavigation { get; set; }

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
