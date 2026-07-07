using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using PiggyApp.Frontend.Application.Threads.Contacts.Queries.GetLoggedInUserContacts;
using PiggyApp.Frontend.Contracts.Threads.Contacts.Responses;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;

namespace PiggyApp.Frontend.Presentation.ViewModels.Contacts
{
    public partial class ContactsListViewModel(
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
        public partial ObservableCollection<ContactListItemViewModel> Contacts { get; set; } = new();

        [ObservableProperty]
        public partial bool IsLoading { get; set; }

        [ObservableProperty]
        public partial bool IsRefreshing { get; set; }

        [ObservableProperty]
        public partial bool CanLoadMore { get; set; }

        [ObservableProperty]
        public partial string EmptyTitle { get; set; } = "Nie masz jeszcze kontaktów";

        [ObservableProperty]
        public partial string EmptyMessage { get; set; } = "Twoje kontakty pojawią się tutaj.";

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
                var result = await mediator.Send(new GetPagedLoggedUserContactsQuery(
                    NormalizeSearchPhrase(SearchPhrase),
                    pageNumber,
                    PageSize));

                if (!result.IsSuccess)
                {
                    await HandleFailureAsync(
                        result.Error?.Message ?? "Nie udało się pobrać kontaktów. Spróbuj ponownie za chwilę.",
                        reset);
                    return;
                }

                var pagedContacts = result.Value!;
                if (reset)
                {
                    Contacts.Clear();
                }

                foreach (var contact in pagedContacts.Items)
                {
                    Contacts.Add(MapToListItem(contact));
                }

                _currentPage = pageNumber;
                _totalPages = pagedContacts.TotalPages;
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

            if (reset && Contacts.Count == 0)
            {
                EmptyTitle = "Nie udało się pobrać kontaktów";
                EmptyMessage = message;
                return;
            }

            await popupService.ShowErrorAsync("Nie udało się pobrać kontaktów", message);
        }

        private void UpdateEmptyState()
        {
            if (Contacts.Count > 0)
            {
                EmptyTitle = string.Empty;
                EmptyMessage = string.Empty;
                return;
            }

            if (string.IsNullOrWhiteSpace(SearchPhrase))
            {
                EmptyTitle = "Nie masz jeszcze kontaktów";
                EmptyMessage = "Twoje kontakty pojawią się tutaj.";
                return;
            }

            EmptyTitle = "Brak kontaktów";
            EmptyMessage = "Nie znaleziono kontaktów dla tej frazy.";
        }

        private static ContactListItemViewModel MapToListItem(ContactThreadResponseDto contact)
            => new(
                contact.Id,
                contact.Name,
                contact.CurrencyCode,
                GetInitial(contact.Name));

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

    public sealed record ContactListItemViewModel(
        Guid Id,
        string Name,
        string CurrencyCode,
        string Initial);
}
