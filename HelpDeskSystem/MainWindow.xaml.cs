using HelpDesk.Core;
using HelpDesk.Data;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HelpDeskSystem
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private const string ConnectionString = "Host=localhost;Port=5432;Database=IS_23_2_zayvki;Username=postgres;Password=postgres";

        private readonly TicketService _ticketService;
        private readonly ITicketRepository _ticketRepo;
        private readonly ILookupRepository _lookupRepo;
        private TicketModel? _selectedTicket;
        private bool _isInitializing = true;

        public MainWindow()
        {
            InitializeComponent();

            var context = HelpDeskDbContextFactory.Create(ConnectionString);
            _ticketRepo = new EfTicketRepository(context);
            _lookupRepo = new EfLookupRepository(context);
            _ticketService = new TicketService(_ticketRepo);

            InitControls();
            _isInitializing = false;
            LoadData();
        }

        private void InitControls()
        {
            StatusFilterBox.Items.Add("Все");
            foreach (TicketStatus st in Enum.GetValues<TicketStatus>())
            {
                StatusFilterBox.Items.Add(st);
                TargetStatusBox.Items.Add(st);
            }
            StatusFilterBox.SelectedIndex = 0;

            PriorityFilterBox.Items.Add("Все");
            foreach (TicketPriority pr in Enum.GetValues<TicketPriority>())
            {
                PriorityFilterBox.Items.Add(pr);
                PriorityBox.Items.Add(pr);
            }
            PriorityFilterBox.SelectedIndex = 0;
            PriorityBox.SelectedItem = TicketPriority.Normal;

            var employees = _lookupRepo.GetEmployees();
            AuthorBox.ItemsSource = employees;
            if (employees.Count > 0) AuthorBox.SelectedIndex = 0;

            var executors = new List<LookupItem> { new() { Id = 0, Name = "— Не назначен —" } };
            executors.AddRange(employees);
            ExecutorBox.ItemsSource = executors;
            ExecutorBox.SelectedIndex = 0;

            var equipment = _lookupRepo.GetEquipment();
            EquipmentBox.ItemsSource = equipment;
            if (equipment.Count > 0) EquipmentBox.SelectedIndex = 0;
        }

        private void LoadData()
        {
            try
            {
                TicketStatus? status = StatusFilterBox.SelectedItem is TicketStatus st ? st : null;
                TicketPriority? priority = PriorityFilterBox.SelectedItem is TicketPriority pr ? pr : null;
                string? search = SearchBox.Text;

                TicketsGrid.ItemsSource = _ticketService.GetTickets(status, priority, search);

                var stats = _ticketService.CalculateStatistics();
                StatsTextBlock.Text = $"Всего: {stats.TotalCount}   |   Открытых: {stats.OpenCount}   |   " +
                                      $"Закрытых: {stats.ClosedCount}   |   Просроченных (SLA): {stats.OverdueCount}   |   " +
                                      $"Среднее время закрытия: {stats.AverageResolutionHours} ч.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            if (!_isInitializing) LoadData();
        }

        private void ResetFilter_Click(object sender, RoutedEventArgs e)
        {
            _isInitializing = true;
            SearchBox.Text = string.Empty;
            StatusFilterBox.SelectedIndex = 0;
            PriorityFilterBox.SelectedIndex = 0;
            _isInitializing = false;
            LoadData();
        }

        private void NewTicket_Click(object sender, RoutedEventArgs e)
        {
            TicketsGrid.SelectedItem = null;
            _selectedTicket = null;
            FormTitleText.Text = "Создание новой заявки";
            HeadingBox.Text = string.Empty;
            DescriptionBox.Text = string.Empty;
            PriorityBox.SelectedItem = TicketPriority.Normal;
            ExecutorBox.SelectedIndex = 0;
            AuthorBox.IsEnabled = true;
            HistoryList.ItemsSource = null;
            CommentsList.ItemsSource = null;
        }

        private void TicketsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TicketsGrid.SelectedItem is not TicketModel ticket) return;

            _selectedTicket = ticket;
            FormTitleText.Text = $"Редактирование заявки №{ticket.Id} ({ticket.Status})";
            HeadingBox.Text = ticket.Heading;
            DescriptionBox.Text = ticket.Description;
            EquipmentBox.SelectedValue = ticket.IdEquipment;
            AuthorBox.SelectedValue = ticket.IdAuthor;
            AuthorBox.IsEnabled = false;
            ExecutorBox.SelectedValue = ticket.IdExecutor ?? 0;
            PriorityBox.SelectedItem = ticket.Priority;
            TargetStatusBox.SelectedItem = ticket.Status;

            HistoryList.ItemsSource = _ticketRepo.GetStatusHistory(ticket.Id);
            CommentsList.ItemsSource = _ticketRepo.GetComments(ticket.Id);
        }

        private void SaveTicket_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int execId = ExecutorBox.SelectedValue is int id && id > 0 ? id : 0;
                var model = new TicketModel
                {
                    Id = _selectedTicket?.Id ?? 0,
                    Heading = HeadingBox.Text,
                    Description = DescriptionBox.Text,
                    IdEquipment = EquipmentBox.SelectedValue is int eqId ? eqId : 0,
                    IdAuthor = AuthorBox.SelectedValue is int authId ? authId : 0,
                    IdExecutor = execId > 0 ? execId : null,
                    Priority = PriorityBox.SelectedItem is TicketPriority pr ? pr : TicketPriority.Normal
                };

                if (_selectedTicket == null)
                {
                    int newId = _ticketService.CreateTicket(model);
                    MessageBox.Show($"Заявка №{newId} успешно создана!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    NewTicket_Click(sender, e);
                }
                else
                {
                    _ticketService.UpdateTicket(model);
                    MessageBox.Show("Изменения сохранены.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                LoadData();
            }
            catch (Exception ex) when (ex is DomainException || ex is NotFoundException)
            {
                MessageBox.Show(ex.Message, "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                var details = ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show($"Ошибка сохранения: {details}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ChangeStatus_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedTicket == null)
            {
                MessageBox.Show("Сначала выберите заявку в таблице слева.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (TargetStatusBox.SelectedItem is not TicketStatus targetStatus) return;

            try
            {
                int changedBy = AuthorBox.SelectedValue is int authId && authId > 0 ? authId : 1;
                _ticketService.ChangeStatus(_selectedTicket.Id, targetStatus, changedBy);
                MessageBox.Show($"Статус изменён на {targetStatus}.", "Статус обновлён", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadData();
            }
            catch (Exception ex) when (ex is DomainException || ex is NotFoundException)
            {
                MessageBox.Show(ex.Message, "Недопустимый переход", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                var details = ex.InnerException?.Message ?? ex.Message;
                MessageBox.Show($"Ошибка смены статуса: {details}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddComment_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedTicket == null)
            {
                MessageBox.Show("Выберите заявку для добавления комментария.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                int authorId = AuthorBox.SelectedValue is int authId && authId > 0 ? authId : 1;
                _ticketService.AddComment(_selectedTicket.Id, authorId, NewCommentBox.Text);
                NewCommentBox.Text = string.Empty;
                CommentsList.ItemsSource = _ticketRepo.GetComments(_selectedTicket.Id);
            }
            catch (DomainException ex)
            {
                MessageBox.Show(ex.Message, "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }

}