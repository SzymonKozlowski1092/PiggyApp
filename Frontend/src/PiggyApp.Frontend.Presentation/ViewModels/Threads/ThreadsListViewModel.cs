using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using PiggyApp.Frontend.Application.Threads.Queries.GetLoggedInUserThreads;
using PiggyApp.Frontend.Contracts.Threads.Responses;
using PiggyApp.Frontend.Core.Constants.Threads;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;

namespace PiggyApp.Frontend.Presentation.ViewModels.Threads
{
    public partial class ThreadsListViewModel(
        IMediator mediator,
        IPopupService popupService) : ObservableObject
    {
        private const int PageSize = 20;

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

                foreach (var thread in pagedThreads.Items)
                {
                    Threads.Add(MapToListItem(thread));
                }

                _currentPage = pageNumber;
                _totalPages = pagedThreads.TotalPages;
                CanLoadMore = _currentPage < _totalPages;
                UpdateEmptyState();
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
            if (_threadType == ThreadTypeFilter.Group)
            {
                PageTitle = "Grupy";
                SearchPlaceholder = "Wyszukaj grupę";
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

        private static ThreadListItemViewModel MapToListItem(ThreadPreviewResponseDto thread)
            => new(
                thread.Id,
                thread.Name,
                GetInitial(thread.Name));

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

    public sealed record ThreadListItemViewModel(
        Guid Id,
        string Name,
        string Initial);
}
