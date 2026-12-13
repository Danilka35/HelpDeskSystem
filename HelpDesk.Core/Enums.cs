using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Core
{
    // перечисления статусов и приоритетов
    public enum TicketStatus
    {
        New = 1,
        InProgress = 2,
        WaitingForParts = 3,
        Resolved = 4,
        Closed = 5,
        Cancelled = 6
    }

    public enum TicketPriority
    {
        Low = 1,
        Normal = 2,
        High = 3,
        Critical = 4
    }
}
