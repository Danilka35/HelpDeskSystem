using FluentAssertions;
using HelpDesk.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelpDesk.Tests.Unit
{
    public class TicketServiceTests
    {
        private readonly FakeTicketRepository _repo;
        private readonly TicketService _service;

        public TicketServiceTests()
        {
            _repo = new FakeTicketRepository();
            _service = new TicketService(_repo);
        }

        [Fact]
        public void CreateTicket_ValidData_SetsNewStatusAndReturnsId()
        {
            // Arrange
            var ticket = new TicketModel
            {
                Heading = "Не печатает принтер HP",
                Description = "Замятие бумаги в лотке 2",
                IdAuthor = 1,
                IdEquipment = 10,
                Priority = TicketPriority.High
            };

            // Act
            int id = _service.CreateTicket(ticket);

            // Assert
            id.Should().Be(1);
            var saved = _repo.GetById(id);
            saved.Should().NotBeNull();
            saved!.Status.Should().Be(TicketStatus.New);
            _repo.GetStatusHistory(id).Should().HaveCount(1);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public void CreateTicket_EmptyHeading_ThrowsDomainException(string heading)
        {
            // Arrange
            var ticket = new TicketModel { Heading = heading, IdAuthor = 1, IdEquipment = 1 };

            // Act
            Action act = () => _service.CreateTicket(ticket);

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*Заголовок*");
        }

        [Fact]
        public void CreateTicket_HeadingTooLong_ThrowsDomainException()
        {
            // Arrange
            var ticket = new TicketModel { Heading = new string('A', 201), IdAuthor = 1, IdEquipment = 1 };

            // Act
            Action act = () => _service.CreateTicket(ticket);

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*200*");
        }

        [Fact]
        public void CreateTicket_DescriptionTooLong_ThrowsDomainException()
        {
            // Arrange
            var ticket = new TicketModel
            {
                Heading = "Тест",
                Description = new string('B', 2001),
                IdAuthor = 1,
                IdEquipment = 1
            };

            // Act
            Action act = () => _service.CreateTicket(ticket);

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*2000*");
        }

        [Fact]
        public void CreateTicket_MissingEquipment_ThrowsDomainException()
        {
            // Arrange
            var ticket = new TicketModel { Heading = "Тест", IdAuthor = 1, IdEquipment = 0 };

            // Act
            Action act = () => _service.CreateTicket(ticket);

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*оборудование*");
        }

        [Fact]
        public void UpdateTicket_ClosedTicket_ThrowsDomainException()
        {
            // Arrange
            int id = _service.CreateTicket(new TicketModel { Heading = "Заявка", IdAuthor = 1, IdEquipment = 1, IdExecutor = 2 });
            _service.ChangeStatus(id, TicketStatus.InProgress, 2);
            _service.ChangeStatus(id, TicketStatus.Resolved, 2);
            _service.ChangeStatus(id, TicketStatus.Closed, 1);

            // Act
            Action act = () => _service.UpdateTicket(new TicketModel { Id = id, Heading = "Новое имя", IdAuthor = 1, IdEquipment = 1 });

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*закрытую*");
        }

        [Fact]
        public void ChangeStatus_ToInProgressWithoutExecutor_ThrowsDomainException()
        {
            // Arrange
            int id = _service.CreateTicket(new TicketModel { Heading = "Без исполнителя", IdAuthor = 1, IdEquipment = 1, IdExecutor = null });

            // Act
            Action act = () => _service.ChangeStatus(id, TicketStatus.InProgress, 1);

            // Assert
            act.Should().Throw<DomainException>().WithMessage("*исполнителя*");
        }

        [Fact]
        public void ChangeStatus_ValidLifecycle_UpdatesStatusAndRecordsHistory()
        {
            // Arrange
            int id = _service.CreateTicket(new TicketModel { Heading = "Ремонт ПК", IdAuthor = 1, IdEquipment = 1, IdExecutor = 2 });

            // Act
            _service.ChangeStatus(id, TicketStatus.InProgress, 2);
            _service.ChangeStatus(id, TicketStatus.Resolved, 2);
            _service.ChangeStatus(id, TicketStatus.Closed, 1);

            // Assert
            var ticket = _repo.GetById(id)!;
            ticket.Status.Should().Be(TicketStatus.Closed);
            ticket.ClosedAt.Should().NotBeNull();
            _repo.GetStatusHistory(id).Should().HaveCount(4);
        }

        [Theory]
        [InlineData(TicketStatus.New, TicketStatus.Closed)]
        [InlineData(TicketStatus.New, TicketStatus.Resolved)]
        [InlineData(TicketStatus.Closed, TicketStatus.InProgress)]
        [InlineData(TicketStatus.Cancelled, TicketStatus.New)]
        public void ChangeStatus_InvalidTransition_ThrowsDomainException(TicketStatus from, TicketStatus to)
        {
            // Arrange
            var validator = new StatusTransitionValidator();

            // Act
            Action act = () => validator.ValidateTransition(from, to);

            // Assert
            act.Should().Throw<DomainException>();
        }

        [Fact]
        public void ChangeStatus_NonExistentTicket_ThrowsNotFoundException()
        {
            // Arrange
            int nonExistentId = 999;

            // Act
            Action act = () => _service.ChangeStatus(nonExistentId, TicketStatus.InProgress, 1);

            // Assert
            act.Should().Throw<NotFoundException>();
        }

        [Fact]
        public void SlaCalculator_CriticalTicketOver4Hours_ReturnsTrue()
        {
            // Arrange
            var sla = new SlaCalculator();
            var created = new DateTime(2026, 12, 10, 10, 0, 0);
            var ticket = new TicketModel { CreatedAt = created, Priority = TicketPriority.Critical, Status = TicketStatus.InProgress };

            // Act
            var isOverdueAfter5Hours = sla.IsOverdue(ticket, created.AddHours(5));
            var isOverdueAfter3Hours = sla.IsOverdue(ticket, created.AddHours(3));

            // Assert
            isOverdueAfter5Hours.Should().BeTrue();
            isOverdueAfter3Hours.Should().BeFalse();
        }

        [Fact]
        public void SlaCalculator_ClosedTicketOverDeadline_ReturnsFalse()
        {
            // Arrange
            var sla = new SlaCalculator();
            var created = new DateTime(2026, 12, 10, 10, 0, 0);
            var ticket = new TicketModel { CreatedAt = created, Priority = TicketPriority.Critical, Status = TicketStatus.Closed };

            // Act
            var isOverdue = sla.IsOverdue(ticket, created.AddHours(50));

            // Assert
            isOverdue.Should().BeFalse();
        }

        [Fact]
        public void GetTickets_WithFiltersAndSearch_ReturnsMatchingTickets()
        {
            // Arrange
            _service.CreateTicket(new TicketModel { Heading = "Сломался сканер", IdAuthor = 1, IdEquipment = 1, Priority = TicketPriority.High });
            _service.CreateTicket(new TicketModel { Heading = "Замена картриджа", IdAuthor = 1, IdEquipment = 2, Priority = TicketPriority.Low });

            // Act
            var result = _service.GetTickets(statusFilter: TicketStatus.New, priorityFilter: TicketPriority.High, search: "сканер");

            // Assert
            result.Should().HaveCount(1);
            result[0].Heading.Should().Contain("сканер");
        }

        [Fact]
        public void AddComment_EmptyText_ThrowsDomainException()
        {
            // Arrange
            int id = _service.CreateTicket(new TicketModel { Heading = "Тест", IdAuthor = 1, IdEquipment = 1 });

            // Act
            Action act = () => _service.AddComment(id, 1, "   ");

            // Assert
            act.Should().Throw<DomainException>();
        }

        [Fact]
        public void CalculateStatistics_MixedTickets_CalculatesCountsAndAverageCorrectly()
        {
            // Arrange
            var t1 = new TicketModel { Id = 1, CreatedAt = DateTime.Now.AddHours(-10), ClosedAt = DateTime.Now.AddHours(-4), Status = TicketStatus.Closed, Priority = TicketPriority.Normal };
            var t2 = new TicketModel { Id = 2, CreatedAt = DateTime.Now.AddHours(-20), Status = TicketStatus.InProgress, Priority = TicketPriority.Critical };
            _repo.Tickets.AddRange(new[] { t1, t2 });

            // Act
            var stats = _service.CalculateStatistics();

            // Assert
            stats.TotalCount.Should().Be(2);
            stats.ClosedCount.Should().Be(1);
            stats.OpenCount.Should().Be(1);
            stats.OverdueCount.Should().Be(1);
            stats.AverageResolutionHours.Should().Be(6.0);
        }
    }
}
