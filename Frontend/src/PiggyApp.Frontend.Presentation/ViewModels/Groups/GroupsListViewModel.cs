using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using PiggyApp.Frontend.Application.Threads.Groups.Queries.GetLoggedInUserGroups;
using PiggyApp.Frontend.Contracts.Threads.Groups.Responses;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;

namespace PiggyApp.Frontend.Presentation.ViewModels.Groups
{
    public partial class GroupsListViewModel(
        IMediator mediator,
        IPopupService popupService) : ObservableObject
    {
        private const int PageSize = 20;

        private int _currentPage;
        private int _totalPages;
        private bool _isInitialized;

        [ObservableProperty]
        public partial string? SearchPhrase { get; set; }

        [ObservableProperty]
        public partial ObservableCollection<GroupListItemViewModel> Groups { get; set; } = new();

        [ObservableProperty]
        public partial bool IsLoading { get; set; }

        [ObservableProperty]
        public partial bool IsRefreshing { get; set; }

        [ObservableProperty]
        public partial bool CanLoadMore { get; set; }

        [ObservableProperty]
        public partial string EmptyTitle { get; set; } = "Nie masz jeszcze grup";

        [ObservableProperty]
        public partial string EmptyMessage { get; set; } = "Twoje grupy pojawią się tutaj.";

        public async Task InitializeAsync()
        {
            if (_isInitialized)
            {
                return;
            }

            _isInitialized = true;
            await LoadPageAsync(reset: true);
        }

        [RelayCommand]
        private Task SearchAsync()
            => LoadPageAsync(reset: true);

        [RelayCommand]
        private async Task RefreshAsync()
        {
            IsRefreshing = true;
            await LoadPageAsync(reset: true);
        }

        [RelayCommand]
        private Task LoadMoreAsync()
        {
            if (!CanLoadMore)
            {
                return Task.CompletedTask;
            }

            return LoadPageAsync(reset: false);
        }

        private async Task LoadPageAsync(bool reset)
        {
            if (IsLoading)
            {
                IsRefreshing = false;
                return;
            }

            try
            {
                IsLoading = true;

                if (reset)
                {
                    _currentPage = 0;
                    _totalPages = 0;
                    CanLoadMore = false;
                }

                var pageNumber = reset ? 1 : _currentPage + 1;
                var result = await mediator.Send(new GetPagedLoggedUserGroupsQuery(
                    NormalizeSearchPhrase(SearchPhrase),
                    pageNumber,
                    PageSize));

                if (!result.IsSuccess)
                {
                    await HandleFailureAsync(
                        result.Error?.Message ?? "Nie udało się pobrać grup. Spróbuj ponownie za chwilę.",
                        reset);
                    return;
                }

                var pagedGroups = result.Value!;
                if (reset)
                {
                    Groups.Clear();
                }

                foreach (var group in pagedGroups.Items)
                {
                    Groups.Add(MapToListItem(group));
                }

                _currentPage = pageNumber;
                _totalPages = pagedGroups.TotalPages;
                CanLoadMore = _currentPage < _totalPages;
                UpdateEmptyState();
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
                IsLoading = false;
                IsRefreshing = false;
            }
        }

        private async Task HandleFailureAsync(string message, bool reset)
        {
            CanLoadMore = false;

            if (reset && Groups.Count == 0)
            {
                EmptyTitle = "Nie udało się pobrać grup";
                EmptyMessage = message;
                return;
            }

            await popupService.ShowErrorAsync("Nie udało się pobrać grup", message);
        }

        private void UpdateEmptyState()
        {
            if (Groups.Count > 0)
            {
                EmptyTitle = string.Empty;
                EmptyMessage = string.Empty;
                return;
            }

            if (string.IsNullOrWhiteSpace(SearchPhrase))
            {
                EmptyTitle = "Nie masz jeszcze grup";
                EmptyMessage = "Twoje grupy pojawią się tutaj.";
                return;
            }

            EmptyTitle = "Brak grup";
            EmptyMessage = "Nie znaleziono grup dla tej frazy.";
        }

        private static GroupListItemViewModel MapToListItem(GroupPreviewResponseDto group)
            => new(
                group.Id,
                group.Name,
                group.CurrencyCode,
                GetInitial(group.Name));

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

    public sealed record GroupListItemViewModel(
        Guid Id,
        string Name,
        string CurrencyCode,
        string Initial);
}
