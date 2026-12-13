using System;
using System.Collections.Generic;

namespace HelpDesk.Data.Entities;

public partial class Subdivision
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();

    public virtual ICollection<Equipment> Equipment { get; set; } = new List<Equipment>();
}
