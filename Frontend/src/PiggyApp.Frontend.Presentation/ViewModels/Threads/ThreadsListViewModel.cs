using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Expenses.Queries;
using PiggyApp.Frontend.Application.Threads.Queries.GetLoggedInUserThreads;
using PiggyApp.Frontend.Contracts.Threads.Responses;
using PiggyApp.Frontend.Core.Constants.Threads;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;
using PiggyApp.Frontend.Presentation.ViewModels.Threads.Parameters;
using PiggyApp.Frontend.Presentation.ViewModels.Settings;
using PiggyApp.Frontend.Presentation.Common;

namespace PiggyApp.Frontend.Presentation.ViewModels.Threads
{
    public partial class ThreadsListViewModel(
        IMediator mediator,
        IPopupService popupService,
        INavigationService navigationService,
        ISecureStorageService secureStorage) : ObservableObject
    {
        private const int PageSize = 20;
        private const double GroupListItemSpacing = 8;

        private readonly SemaphoreSlim _loadLock = new(1, 1);
        private CancellationTokenSource? _loadCancellation;
        private ThreadTypeFilter _threadType;
        private int _configurationVersion;
        private int _currentPage;
        private int _totalPages;
        private bool _isConfigured;

        [ObservableProperty]
        public partial string PageTitle { get; set; } = string.Empty;

        [ObservableProperty]
        public partial double ListItemSpacing { get; set; } = GroupListItemSpacing;

        [ObservableProperty]
        public partial string SearchPlaceholder { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string? SearchPhrase { get; set; }

        [ObservableProperty]
        public partial ObservableCollection<ThreadListItemViewModel> Threads { get; set; } = new();

        [ObservableProperty]
        public partial bool IsLoading { get; set; }

        [ObservableProperty]
        public partial bool IsRefreshing { get; set; }

        [ObservableProperty]
        public partial bool CanLoadMore { get; set; }

        [ObservableProperty]
        public partial string EmptyTitle { get; set; } = string.Empty;

        [ObservableProperty]
        public partial string EmptyMessage { get; set; } = string.Empty;

        public async Task ConfigureAsync(ThreadTypeFilter threadType)
        {
            if (_isConfigured && _threadType == threadType)
            {
                await LoadPageAsync(reset: true, replaceCurrentLoad: true);
                return;
            }

            _isConfigured = true;
            _threadType = threadType;
            _configurationVersion++;
            _loadCancellation?.Cancel();

            SearchPhrase = null;
            Threads.Clear();
            ResetPagination();
            UpdatePresentationText();

            await LoadPageAsync(
                reset: true,
                replaceCurrentLoad: true,
                expectedConfigurationVersion: _configurationVersion);
        }

        [RelayCommand]
        private Task SettingsAsync() => navigationService.GoToAsync<SettingsViewModel>();

        [RelayCommand]
        private Task OpenThreadAsync(ThreadListItemViewModel thread)
            => navigationService.GoToAsync<ThreadDetailsViewModel, ThreadNavigationParameter>(
                new(thread.Id, thread.Name, _threadType == ThreadTypeFilter.Contact));

        [RelayCommand]
        private async Task NewThreadAsync()
        {
            var action = _threadType == ThreadTypeFilter.Contact
                ? await popupService.ShowAsync<ContactsChoiceViewModel, Nothing, ContactCreationAction>(Nothing.Value)
                : await popupService.ShowAsync<GroupsChoiceViewModel, Nothing, ContactCreationAction>(Nothing.Value);
            if (action == ContactCreationAction.Cancel) return;

            // Both steps are real modals above the current list, as in Figma.
            // PopupService waits for the editor to close before refreshing or navigating.
            var result = await popupService.ShowAsync<ThreadEditorViewModel, ThreadEditorNavigationParameter, ThreadEditorResult>(
                new(_threadType, action));
            if (result is null) return;
            await LoadPageAsync(reset: true, replaceCurrentLoad: true);
            if (result.CreatedThread is not null)
                await navigationService.GoToAsync<ThreadDetailsViewModel, ThreadNavigationParameter>(result.CreatedThread);
            else if (result.Joined)
                await popupService.ShowInfoAsync("Zaproszenie przyjęte", "Rachunek lub kontakt znajdziesz na swojej liście.");
        }

        [RelayCommand]
        private Task SearchAsync()
            => LoadPageAsync(reset: true, replaceCurrentLoad: true);

        [RelayCommand]
        private async Task RefreshAsync()
        {
            IsRefreshing = true;
            await LoadPageAsync(reset: true, replaceCurrentLoad: true);
        }

        [RelayCommand]
        private Task LoadMoreAsync()
        {
            if (!CanLoadMore || IsLoading)
            {
                return Task.CompletedTask;
            }

            return LoadPageAsync(reset: false);
        }

        private async Task LoadPageAsync(
            bool reset,
            bool replaceCurrentLoad = false,
            int? expectedConfigurationVersion = null)
        {
            var configurationVersion = expectedConfigurationVersion ?? _configurationVersion;
            if (replaceCurrentLoad)
            {
                _loadCancellation?.Cancel();
                await _loadLock.WaitAsync();
            }
            else if (!await _loadLock.WaitAsync(0))
            {
                IsRefreshing = false;
                return;
            }

            CancellationTokenSource? cancellation = null;
            try
            {
                if (configurationVersion != _configurationVersion)
                {
                    return;
                }

                cancellation = new CancellationTokenSource();
                _loadCancellation = cancellation;
                IsLoading = true;

                if (reset)
                {
                    ResetPagination();
                }

                var pageNumber = reset ? 1 : _currentPage + 1;
                var result = await mediator.Send(
                    new GetPagedLoggedUserThreadsQuery(
                        NormalizeSearchPhrase(SearchPhrase),
                        pageNumber,
                        PageSize,
                        _threadType),
                    cancellation.Token);

                if (configurationVersion != _configurationVersion)
                {
                    return;
                }

                if (!result.IsSuccess)
                {
                    await HandleFailureAsync(
                        result.Error?.Message ?? "Nie udało się pobrać listy. Spróbuj ponownie za chwilę.",
                        reset);
                    return;
                }

                var pagedThreads = result.Value!;
                if (reset)
                {
                    Threads.Clear();
                }

                var newItems = pagedThreads.Items.Select(MapToListItem).ToList();
                foreach (var thread in newItems)
                {
                    Threads.Add(thread);
                }

                _currentPage = pageNumber;
                _totalPages = pagedThreads.TotalPages;
                CanLoadMore = _currentPage < _totalPages;
                UpdateEmptyState();

                // GET /threads has no balance or latest chat message. Balances come from
                // the existing Expenses API; the nonexistent chat preview is replaced by currency.
                var userId = await secureStorage.GetUserIdAsync();
                using var balanceSlots = new SemaphoreSlim(4);
                await Task.WhenAll(newItems.Select(async item =>
                {
                    await balanceSlots.WaitAsync(cancellation.Token);
                    try
                    {
                        var balances = await mediator.Send(new GetThreadBalancesQuery(item.Id), cancellation.Token);
                        var ownBalance = balances.IsSuccess && userId.HasValue
                            ? balances.Value!.Members.FirstOrDefault(member => member.ProfileId == userId)
                            : null;
                        item.BalanceText = ownBalance is null
                            ? "Saldo niedostępne"
                            : $"{(item.IsContact ? string.Empty : "Bilans: ")}{ownBalance.Balance:0.####} {balances.Value!.CurrencyCode}";
                        item.BalanceColor = ownBalance?.Balance < 0 ? "#E50B0B" : ownBalance?.Balance > 0 ? "#00B106" : "#0084FF";
                    }
                    finally { balanceSlots.Release(); }
                }));
            }
            catch (OperationCanceledException)
            {
                // Zmiana filtra lub ponowienie wyszukiwania zastępuje poprzednie żądanie.
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                await HandleFailureAsync(
                    "Wystąpił nieoczekiwany błąd. Spróbuj ponownie za chwilę.",
                    reset);
            }
            finally
            {
                if (ReferenceEquals(_loadCancellation, cancellation))
                {
                    _loadCancellation = null;
                }

                cancellation?.Dispose();
                IsLoading = false;
                IsRefreshing = false;
                _loadLock.Release();
            }
        }

        private async Task HandleFailureAsync(string message, bool reset)
        {
            CanLoadMore = false;

            if (reset && Threads.Count == 0)
            {
                EmptyTitle = GetLoadFailureTitle();
                EmptyMessage = message;
                return;
            }

            await popupService.ShowErrorAsync(GetLoadFailureTitle(), message);
        }

        private void ResetPagination()
        {
            _currentPage = 0;
            _totalPages = 0;
            CanLoadMore = false;
        }

        private void UpdatePresentationText()
        {
            ListItemSpacing = _threadType == ThreadTypeFilter.Contact ? 0 : GroupListItemSpacing;
            if (_threadType == ThreadTypeFilter.Group)
            {
                PageTitle = "Rachunki";
                SearchPlaceholder = "Wyszukaj rachunek";
            }
            else
            {
                PageTitle = "Kontakty";
                SearchPlaceholder = "Wyszukaj kontakt";
            }

            UpdateEmptyState();
        }

        private void UpdateEmptyState()
        {
            if (Threads.Count > 0)
            {
                EmptyTitle = string.Empty;
                EmptyMessage = string.Empty;
                return;
            }

            if (_threadType == ThreadTypeFilter.Group)
            {
                EmptyTitle = string.IsNullOrWhiteSpace(SearchPhrase)
                    ? "Nie masz jeszcze grup"
                    : "Brak grup";
                EmptyMessage = string.IsNullOrWhiteSpace(SearchPhrase)
                    ? "Twoje grupy pojawią się tutaj."
                    : "Nie znaleziono grup dla tej frazy.";
                return;
            }

            EmptyTitle = string.IsNullOrWhiteSpace(SearchPhrase)
                ? "Nie masz jeszcze kontaktów"
                : "Brak kontaktów";
            EmptyMessage = string.IsNullOrWhiteSpace(SearchPhrase)
                ? "Twoje kontakty pojawią się tutaj."
                : "Nie znaleziono kontaktów dla tej frazy.";
        }

        private string GetLoadFailureTitle()
            => _threadType == ThreadTypeFilter.Group
                ? "Nie udało się pobrać grup"
                : "Nie udało się pobrać kontaktów";

        private ThreadListItemViewModel MapToListItem(ThreadPreviewResponseDto thread)
            => new(
                thread.Id,
                thread.Name,
                GetInitial(thread.Name),
                thread.CurrencyCode,
                _threadType == ThreadTypeFilter.Contact);

        private static string? NormalizeSearchPhrase(string? searchPhrase)
            => string.IsNullOrWhiteSpace(searchPhrase)
                ? null
                : searchPhrase.Trim();

        private static string GetInitial(string value)
        {
            var firstLetter = value
                .Trim()
                .FirstOrDefault(char.IsLetterOrDigit);

            return firstLetter == default
                ? "?"
                : char.ToUpperInvariant(firstLetter).ToString();
        }
    }

    public partial class ThreadListItemViewModel(Guid id, string name, string initial, string currencyCode, bool isContact) : ObservableObject
    {
        public Guid Id { get; } = id;
        public string Name { get; } = name;
        public string Initial { get; } = initial;
        public string CurrencyCode { get; } = currencyCode;
        public bool IsContact { get; } = isContact;
        public string ImageSource => IsContact ? "figma_avatar.png" : "figma_thread.png";

        [ObservableProperty]
        public partial string BalanceText { get; set; } = "Pobieranie salda…";

        [ObservableProperty]
        public partial string BalanceColor { get; set; } = "#0084FF";
    }
}
