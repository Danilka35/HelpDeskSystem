using HelpDesk.Core;
using HelpDesk.Data.Context;
using HelpDesk.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Data
{
// работа с заявками, историей статусов и комментариев
    public class EfTicketRepository : ITicketRepository
    {
        private readonly HelpDeskDbContext _context;

        public EfTicketRepository(HelpDeskDbContext context)
        {
            _context = context;
        }

        public List<TicketModel> GetAll()
        {
            var entities = _context.Tickets
                .AsNoTracking()
                .Include(t => t.IdAuthorNavigation)
                .Include(t => t.IdExecutorNavigation)
                .Include(t => t.IdEquipmentNavigation)
                .Include(t => t.TicketStatusHistories)
                .ToList();

            return entities.Select(MapToModel).ToList();
        }

        public TicketModel? GetById(int id)
        {
            var entity = _context.Tickets
                .AsNoTracking()
                .Include(t => t.IdAuthorNavigation)
                .Include(t => t.IdExecutorNavigation)
                .Include(t => t.IdEquipmentNavigation)
                .Include(t => t.TicketStatusHistories)
                .FirstOrDefault(t => t.Id == id);

            return entity == null ? null : MapToModel(entity);
        }

        public int Create(TicketModel ticket)
        {
            using var transaction = _context.Database.BeginTransaction();

            var entity = new Ticket
            {
                Heading = ticket.Heading,
                Description = ticket.Description,
                IdAuthor = ticket.IdAuthor,
                IdExecutor = ticket.IdExecutor,
                IdEquipment = ticket.IdEquipment,
                IdPriority = (int)ticket.Priority,
                IdStatus = (int)TicketStatus.New,
                CreatedAt = DateTime.SpecifyKind(ticket.CreatedAt, DateTimeKind.Unspecified)
            };

            _context.Tickets.Add(entity);
            _context.SaveChanges();

            var history = new TicketStatusHistory
            {
                IdTicket = entity.Id,
                IdFromStatus = null,
                IdToStatus = (int)TicketStatus.New,
                ChangedAt = entity.CreatedAt,
                IdChangedBy = ticket.IdAuthor
            };

            _context.TicketStatusHistories.Add(history);
            _context.SaveChanges();

            transaction.Commit();
            return entity.Id;
        }

        public void Update(TicketModel ticket)
        {
            var entity = _context.Tickets.FirstOrDefault(t => t.Id == ticket.Id)
                ?? throw new NotFoundException($"Заявка Id={ticket.Id} не найдена в БД.");

            entity.Heading = ticket.Heading;
            entity.Description = ticket.Description;
            entity.IdEquipment = ticket.IdEquipment;
            entity.IdPriority = (int)ticket.Priority;
            entity.IdExecutor = ticket.IdExecutor;

            _context.SaveChanges();
        }

        public void ChangeStatus(int ticketId, TicketStatus newStatus, int changedByEmployeeId, DateTime? closedAt)
        {
            using var transaction = _context.Database.BeginTransaction();

            var entity = _context.Tickets.FirstOrDefault(t => t.Id == ticketId)
                ?? throw new NotFoundException($"Заявка Id={ticketId} не найдена в БД.");

            int oldStatus = entity.IdStatus;
            entity.IdStatus = (int)newStatus;

            var history = new TicketStatusHistory
            {
                IdTicket = ticketId,
                IdFromStatus = oldStatus,
                IdToStatus = (int)newStatus,
                ChangedAt = DateTime.SpecifyKind(closedAt ?? DateTime.Now, DateTimeKind.Unspecified),
                IdChangedBy = changedByEmployeeId
            };

            _context.TicketStatusHistories.Add(history);
            _context.SaveChanges();

            transaction.Commit();
        }

        public List<StatusHistoryModel> GetStatusHistory(int ticketId)
        {
            return _context.TicketStatusHistories
                .AsNoTracking()
                .Include(h => h.IdChangedByNavigation)
                .Where(h => h.IdTicket == ticketId)
                .OrderByDescending(h => h.ChangedAt)
                .Select(h => new StatusHistoryModel
                {
                    Id = h.Id,
                    TicketId = h.IdTicket,
                    FromStatus = h.IdFromStatus.HasValue ? (TicketStatus)h.IdFromStatus.Value : null,
                    ToStatus = (TicketStatus)h.IdToStatus,
                    ChangedAt = h.ChangedAt,
                    ChangedByName = h.IdChangedByNavigation != null
                        ? FormatFio(h.IdChangedByNavigation)
                        : "Система"
                })
                .ToList();
        }

        public List<CommentModel> GetComments(int ticketId)
        {
            return _context.Comments
                .AsNoTracking()
                .Include(c => c.IdAuthorNavigation)
                .Where(c => c.IdTicket == ticketId)
                .OrderBy(c => c.CreatedAt)
                .Select(c => new CommentModel
                {
                    Id = c.Id,
                    TicketId = c.IdTicket,
                    AuthorName = FormatFio(c.IdAuthorNavigation),
                    Text = c.Content,
                    CreatedAt = c.CreatedAt
                })
                .ToList();
        }

        public void AddComment(int ticketId, int authorId, string text)
        {
            var comment = new Comment
            {
                IdTicket = ticketId,
                IdAuthor = authorId,
                Content = text,
                CreatedAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified)
            };

            _context.Comments.Add(comment);
            _context.SaveChanges();
        }

        private static TicketModel MapToModel(Ticket t)
        {
            var closedHistory = t.TicketStatusHistories
                .Where(h => h.IdToStatus == (int)TicketStatus.Closed || h.IdToStatus == (int)TicketStatus.Cancelled)
                .OrderByDescending(h => h.ChangedAt)
                .FirstOrDefault();

            return new TicketModel
            {
                Id = t.Id,
                Heading = t.Heading,
                Description = t.Description ?? string.Empty,
                IdAuthor = t.IdAuthor,
                AuthorName = t.IdAuthorNavigation != null ? FormatFio(t.IdAuthorNavigation) : $"ID: {t.IdAuthor}",
                IdExecutor = t.IdExecutor,
                ExecutorName = t.IdExecutorNavigation != null ? FormatFio(t.IdExecutorNavigation) : "Не назначен",
                IdEquipment = t.IdEquipment,
                EquipmentName = t.IdEquipmentNavigation != null
                    ? $"{t.IdEquipmentNavigation.Name} ({t.IdEquipmentNavigation.InventoryNumber})"
                    : $"ID: {t.IdEquipment}",
                Priority = (TicketPriority)t.IdPriority,
                Status = (TicketStatus)t.IdStatus,
                CreatedAt = t.CreatedAt,
                ClosedAt = closedHistory?.ChangedAt
            };
        }

        private static string FormatFio(Employee e) =>
            $"{e.Surname} {e.Name} {e.Patronymic}".Trim();
    }
}
