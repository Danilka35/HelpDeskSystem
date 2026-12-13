using HelpDesk.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Tests.Unit
{
    public class FakeTicketRepository : ITicketRepository
    {
        public List<TicketModel> Tickets { get; } = new();
        public List<StatusHistoryModel> History { get; } = new();
        public List<CommentModel> Comments { get; } = new();
        private int _nextId = 1;

        public List<TicketModel> GetAll() => Tickets.ToList();

        public TicketModel? GetById(int id) => Tickets.FirstOrDefault(t => t.Id == id);

        public int Create(TicketModel ticket)
        {
            ticket.Id = _nextId++;
            Tickets.Add(ticket);
            History.Add(new StatusHistoryModel
            {
                Id = History.Count + 1,
                TicketId = ticket.Id,
                FromStatus = null,
                ToStatus = TicketStatus.New,
                ChangedAt = ticket.CreatedAt
            });
            return ticket.Id;
        }

        public void Update(TicketModel ticket)
        {
            var existing = GetById(ticket.Id) ?? throw new NotFoundException("Не найдена");
            existing.Heading = ticket.Heading;
            existing.Description = ticket.Description;
            existing.IdEquipment = ticket.IdEquipment;
            existing.Priority = ticket.Priority;
            existing.IdExecutor = ticket.IdExecutor;
        }

        public void ChangeStatus(int ticketId, TicketStatus newStatus, int changedByEmployeeId, DateTime? closedAt)
        {
            var existing = GetById(ticketId) ?? throw new NotFoundException("Не найдена");
            var old = existing.Status;
            existing.Status = newStatus;
            if (closedAt.HasValue) existing.ClosedAt = closedAt;

            History.Add(new StatusHistoryModel
            {
                Id = History.Count + 1,
                TicketId = ticketId,
                FromStatus = old,
                ToStatus = newStatus,
                ChangedAt = closedAt ?? DateTime.Now
            });
        }

        public List<StatusHistoryModel> GetStatusHistory(int ticketId) =>
            History.Where(h => h.TicketId == ticketId).ToList();

        public List<CommentModel> GetComments(int ticketId) =>
            Comments.Where(c => c.TicketId == ticketId).ToList();

        public void AddComment(int ticketId, int authorId, string text)
        {
            Comments.Add(new CommentModel
            {
                Id = Comments.Count + 1,
                TicketId = ticketId,
                Text = text,
                CreatedAt = DateTime.Now
            });
        }
    }
}
