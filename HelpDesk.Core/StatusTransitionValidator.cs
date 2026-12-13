using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Core
{
    public class StatusTransitionValidator
    {
        // матрица допустимых переходов статусов
        private static readonly Dictionary<TicketStatus, TicketStatus[]> AllowedTransitions = new()
        {
            [TicketStatus.New] = new[] { TicketStatus.InProgress, TicketStatus.Cancelled },
            [TicketStatus.InProgress] = new[] { TicketStatus.WaitingForParts, TicketStatus.Resolved, TicketStatus.Cancelled },
            [TicketStatus.WaitingForParts] = new[] { TicketStatus.InProgress, TicketStatus.Cancelled },
            [TicketStatus.Resolved] = new[] { TicketStatus.Closed, TicketStatus.InProgress },
            [TicketStatus.Closed] = Array.Empty<TicketStatus>(),
            [TicketStatus.Cancelled] = Array.Empty<TicketStatus>()
        };

        public bool CanTransition(TicketStatus from, TicketStatus to) =>
            AllowedTransitions.TryGetValue(from, out var allowed) && allowed.Contains(to);

        public void ValidateTransition(TicketStatus from, TicketStatus to)
        {
            if (from == to)
                throw new DomainException($"Заявка уже находится в статусе {to}.");

            if (!CanTransition(from, to))
                throw new DomainException($"Недопустимый переход статуса из {from} в {to}.");
        }
    }
}
