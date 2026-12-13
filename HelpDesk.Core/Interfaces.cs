using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Core
{
    // контракты репозиториев
    public interface ITicketRepository
    {
        List<TicketModel> GetAll();
        TicketModel? GetById(int id);
        int Create(TicketModel ticket);
        void Update(TicketModel ticket);
        void ChangeStatus(int ticketId, TicketStatus newStatus, int changedByEmployeeId, DateTime? closedAt);
        List<StatusHistoryModel> GetStatusHistory(int ticketId);
        List<CommentModel> GetComments(int ticketId);
        void AddComment(int ticketId, int authorId, string text);
    }

    public interface ILookupRepository
    {
        List<LookupItem> GetEmployees();
        List<LookupItem> GetEquipment();
    }
}
