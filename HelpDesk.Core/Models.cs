using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Core
{
    // чистые модели предметной области
    public class TicketModel
    {
        public int Id { get; set; }
        public string Heading { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int IdAuthor { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public int? IdExecutor { get; set; }
        public string ExecutorName { get; set; } = "Не назначен";
        public int IdEquipment { get; set; }
        public string EquipmentName { get; set; } = string.Empty;
        public TicketPriority Priority { get; set; } = TicketPriority.Normal;
        public TicketStatus Status { get; set; } = TicketStatus.New;
        public DateTime CreatedAt { get; set; }
        public DateTime? ClosedAt { get; set; }
        public bool IsOverdue { get; set; }
    }

    public class LookupItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public override string ToString() => Name;
    }

    public class StatusHistoryModel
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public TicketStatus? FromStatus { get; set; }
        public TicketStatus ToStatus { get; set; }
        public string ChangedByName { get; set; } = string.Empty;
        public DateTime ChangedAt { get; set; }
    }

    public class CommentModel
    {
        public int Id { get; set; }
        public int TicketId { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class TicketStatistics
    {
        public int TotalCount { get; set; }
        public int OpenCount { get; set; }
        public int ClosedCount { get; set; }
        public int OverdueCount { get; set; }
        public double AverageResolutionHours { get; set; }
    }
}
