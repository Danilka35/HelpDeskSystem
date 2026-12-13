using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Core
{
    public class TicketService
    {
        // основной сервис с валидацией, сменой статусов и расчётом статистики
        private readonly ITicketRepository _ticketRepo;
        private readonly SlaCalculator _slaCalculator;
        private readonly StatusTransitionValidator _transitionValidator;

        public TicketService(
            ITicketRepository ticketRepo,
            SlaCalculator? slaCalculator = null,
            StatusTransitionValidator? transitionValidator = null)
        {
            _ticketRepo = ticketRepo;
            _slaCalculator = slaCalculator ?? new SlaCalculator();
            _transitionValidator = transitionValidator ?? new StatusTransitionValidator();
        }

        public List<TicketModel> GetTickets(TicketStatus? statusFilter = null, TicketPriority? priorityFilter = null, string? search = null)
        {
            var tickets = _ticketRepo.GetAll();
            var now = DateTime.Now;

            foreach (var t in tickets)
                t.IsOverdue = _slaCalculator.IsOverdue(t, now);

            var query = tickets.AsEnumerable();

            if (statusFilter.HasValue)
                query = query.Where(t => t.Status == statusFilter.Value);

            if (priorityFilter.HasValue)
                query = query.Where(t => t.Priority == priorityFilter.Value);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLowerInvariant();
                query = query.Where(t =>
                    t.Heading.ToLowerInvariant().Contains(s) ||
                    t.Description.ToLowerInvariant().Contains(s) ||
                    t.EquipmentName.ToLowerInvariant().Contains(s));
            }

            return query.OrderByDescending(t => t.CreatedAt).ToList();
        }

        public int CreateTicket(TicketModel ticket)
        {
            ValidateTicketFields(ticket);
            ticket.Status = TicketStatus.New;
            ticket.CreatedAt = DateTime.Now;
            return _ticketRepo.Create(ticket);
        }

        public void UpdateTicket(TicketModel ticket)
        {
            var existing = _ticketRepo.GetById(ticket.Id)
                ?? throw new NotFoundException($"Заявка с Id={ticket.Id} не найдена.");

            if (existing.Status == TicketStatus.Closed || existing.Status == TicketStatus.Cancelled)
                throw new DomainException("Нельзя редактировать закрытую или отменённую заявку.");

            ValidateTicketFields(ticket);
            _ticketRepo.Update(ticket);
        }

        public void ChangeStatus(int ticketId, TicketStatus newStatus, int changedByEmployeeId)
        {
            var ticket = _ticketRepo.GetById(ticketId)
                ?? throw new NotFoundException($"Заявка с Id={ticketId} не найдена.");

            _transitionValidator.ValidateTransition(ticket.Status, newStatus);

            if (newStatus == TicketStatus.InProgress && ticket.IdExecutor == null)
                throw new DomainException("Нельзя перевести заявку в работу без назначенного исполнителя.");

            DateTime? closedAt = (newStatus == TicketStatus.Closed || newStatus == TicketStatus.Cancelled)
                ? DateTime.Now
                : null;

            _ticketRepo.ChangeStatus(ticketId, newStatus, changedByEmployeeId, closedAt);
        }

        public void AddComment(int ticketId, int authorId, string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new DomainException("Текст комментария не может быть пустым.");

            var ticket = _ticketRepo.GetById(ticketId)
                ?? throw new NotFoundException($"Заявка с Id={ticketId} не найдена.");

            _ticketRepo.AddComment(ticketId, authorId, text.Trim());
        }

        public TicketStatistics CalculateStatistics()
        {
            var tickets = _ticketRepo.GetAll();
            var now = DateTime.Now;
            var stats = new TicketStatistics { TotalCount = tickets.Count };
            double totalResolutionHours = 0;
            int resolvedWithDates = 0;

            foreach (var t in tickets)
            {
                if (t.Status == TicketStatus.Closed || t.Status == TicketStatus.Cancelled)
                {
                    stats.ClosedCount++;
                    if (t.ClosedAt.HasValue)
                    {
                        totalResolutionHours += (t.ClosedAt.Value - t.CreatedAt).TotalHours;
                        resolvedWithDates++;
                    }
                }
                else
                {
                    stats.OpenCount++;
                    if (_slaCalculator.IsOverdue(t, now))
                        stats.OverdueCount++;
                }
            }

            stats.AverageResolutionHours = resolvedWithDates > 0
                ? Math.Round(totalResolutionHours / resolvedWithDates, 1)
                : 0;

            return stats;
        }

        private static void ValidateTicketFields(TicketModel ticket)
        {
            if (string.IsNullOrWhiteSpace(ticket.Heading))
                throw new DomainException("Заголовок заявки не может быть пустым.");

            if (ticket.Heading.Length > 200)
                throw new DomainException("Заголовок заявки не должен превышать 200 символов.");

            if (ticket.Description?.Length > 2000)
                throw new DomainException("Описание заявки не должно превышать 2000 символов.");

            if (ticket.IdAuthor <= 0)
                throw new DomainException("Не указан автор заявки.");

            if (ticket.IdEquipment <= 0)
                throw new DomainException("Не выбрано оборудование.");
        }
    }
}
