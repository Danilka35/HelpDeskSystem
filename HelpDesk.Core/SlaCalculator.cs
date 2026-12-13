using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Core
{
    // расчёт сроков SLA и просрочки
    public class SlaCalculator
    {
        public TimeSpan GetSlaDuration(TicketPriority priority) => priority switch
        {
            TicketPriority.Critical => TimeSpan.FromHours(4),
            TicketPriority.High => TimeSpan.FromHours(24),
            TicketPriority.Normal => TimeSpan.FromHours(72),
            TicketPriority.Low => TimeSpan.FromHours(168),
            _ => TimeSpan.FromHours(72)
        };

        public DateTime GetDeadline(DateTime createdAt, TicketPriority priority) =>
            createdAt.Add(GetSlaDuration(priority));

        public bool IsOverdue(TicketModel ticket, DateTime currentTime)
        {
            if (ticket.Status == TicketStatus.Closed || ticket.Status == TicketStatus.Cancelled)
                return false;

            return currentTime > GetDeadline(ticket.CreatedAt, ticket.Priority);
        }
    }
}
