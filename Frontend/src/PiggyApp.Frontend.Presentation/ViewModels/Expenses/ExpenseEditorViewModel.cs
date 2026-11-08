using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Expenses.Commands;
using PiggyApp.Frontend.Application.Expenses.Queries;
using PiggyApp.Frontend.Application.Threads.Queries.GetThreadDetails;
using PiggyApp.Frontend.Application.UserProfile.Currencies.Queries;
using PiggyApp.Frontend.Contracts.Expenses.Requests;
using PiggyApp.Frontend.Contracts.Expenses.Responses;
using PiggyApp.Frontend.Contracts.UserProfile.Currency.Responses;
using PiggyApp.Frontend.Presentation.Abstractions.Media;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;
using PiggyApp.Frontend.Presentation.ViewModels.Expenses.Parameters;

namespace PiggyApp.Frontend.Presentation.ViewModels.Expenses;

public partial class ExpenseEditorViewModel(
    IMediator mediator, ISecureStorageService secureStorage,
    INavigationService navigationService, IPopupService popupService, IReceiptPhotoPicker receiptPhotoPicker)
    : ObservableObject, IParameterReceiver<ExpenseNavigationParameter>
{
    private ExpenseNavigationParameter? _parameter;
    private readonly List<ExpenseMemberViewModel> _members = [];
    private ExpenseDraftItemViewModel? _selectedItem;
    private bool _editAllParticipants;
    private int _currencyPrecision;
    private Guid _createdByThreadMemberId;

    public ObservableCollection<ExpenseDraftItemViewModel> Items { get; } = [];
    public ObservableCollection<ExpensePayerViewModel> Payers { get; } = [];
    public ObservableCollection<CurrencyCatalogResponseDto> Currencies { get; } = [];
    public ObservableCollection<ExpenseParticipantViewModel> AvailableParticipants { get; } = [];
    public ObservableCollection<ExpenseParticipantViewModel> AddedParticipants { get; } = [];
    private List<ExpenseParticipantViewModel> _participantChoices = [];

    [ObservableProperty] public partial string PageTitle { get; set; } = "Dodaj wydatek";
    [ObservableProperty] public partial string ExpenseName { get; set; } = string.Empty;
    [ObservableProperty] public partial string CurrencyCode { get; set; } = string.Empty;
    [ObservableProperty] public partial string ProductName { get; set; } = string.Empty;
    [ObservableProperty] public partial string ProductPrice { get; set; } = string.Empty;
    [ObservableProperty] public partial string ProductQuantity { get; set; } = "1";
    [ObservableProperty] public partial string ErrorMessage { get; set; } = string.Empty;
    [ObservableProperty] public partial string AvailabilityMessage { get; set; } = string.Empty;
    [ObservableProperty] public partial string ParticipantSearch { get; set; } = string.Empty;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsEditorSurfaceEnabled))]
    [NotifyPropertyChangedFor(nameof(CanImportReceipt))]
    public partial bool IsParticipantEditorOpen { get; set; }
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsEditorSurfaceEnabled))]
    [NotifyPropertyChangedFor(nameof(CanImportReceipt))]
    public partial bool IsLoading { get; set; }
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanImportReceipt))]
    [NotifyPropertyChangedFor(nameof(CanEditNewExpenseDetails))]
    public partial bool CanSave { get; set; }
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsCreating))]
    [NotifyPropertyChangedFor(nameof(CanImportReceipt))]
    [NotifyPropertyChangedFor(nameof(CanEditNewExpenseDetails))]
    public partial bool IsEditing { get; set; }
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanImportReceipt))]
    [NotifyPropertyChangedFor(nameof(CanEditNewExpenseDetails))]
    public partial bool IsFormReady { get; set; }
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsEditorSurfaceEnabled))]
    [NotifyPropertyChangedFor(nameof(CanImportReceipt))]
    public partial bool IsReadingReceipt { get; set; }
    [ObservableProperty] public partial string ReceiptStatusMessage { get; set; } = string.Empty;
    [ObservableProperty] public partial bool IsAddingProduct { get; set; }
    [ObservableProperty] public partial string ParticipantEditorTitle { get; set; } = "Podział produktu";
    [ObservableProperty] public partial DateTime? ExpenseDate { get; set; }
    [ObservableProperty] public partial CurrencyCatalogResponseDto? SelectedCurrency { get; set; }

    public bool IsCreating => !IsEditing;
    public bool CanEditNewExpenseDetails => IsCreating && IsFormReady && CanSave;
    public bool CanImportReceipt => CanEditNewExpenseDetails && !IsLoading && !IsReadingReceipt && !IsParticipantEditorOpen;
    public bool IsEditorSurfaceEnabled => !IsParticipantEditorOpen && !IsLoading && !IsReadingReceipt;
    public event Action<ExpenseDraftItemViewModel>? ProductReviewRequested;

    public string Total
    {
        get
        {
            if (Items.Any(item => !item.HasValidAmount)) return "Uzupełnij kwoty";
            try { return ExpenseAmount.Format(Items.Sum(item => item.LineTotal), CurrencyCode); }
            catch (OverflowException) { return "Kwota poza zakresem"; }
        }
    }

    public async Task Initialize(ExpenseNavigationParameter parameter)
    {
        if (IsLoading || IsReadingReceipt) return;
        if (IsFormReady && _parameter?.Thread.ThreadId == parameter.Thread.ThreadId &&
            _parameter?.ExpenseId == parameter.ExpenseId) return;
        _parameter = parameter;
        IsEditing = parameter.ExpenseId.HasValue;
        PageTitle = IsEditing ? "Edytuj wydatek" : "Dodaj wydatek";
        IsLoading = true;
        CanSave = false;
        IsFormReady = false;
        ErrorMessage = string.Empty;
        ReceiptStatusMessage = string.Empty;
        AvailabilityMessage = ExpenseName = ProductName = ProductPrice = string.Empty;
        ProductQuantity = "1";
        IsParticipantEditorOpen = false;
        IsAddingProduct = false;
        _selectedItem = null;
        _editAllParticipants = false;
        _createdByThreadMemberId = Guid.Empty;
        ExpenseDate = DateTime.Today;
        Items.Clear();
        Payers.Clear();
        Currencies.Clear();
        SelectedCurrency = null;
        try
        {
            var result = await mediator.Send(new GetThreadDetailsQuery(parameter.Thread.ThreadId));
            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error?.Message ?? "Nie udało się pobrać uczestników.";
                return;
            }
            var thread = result.Value!;
            CurrencyCode = thread.CurrencyCode;
            var currenciesResult = await mediator.Send(new GetCurrenciesQuery());
            if (!currenciesResult.IsSuccess)
            {
                ErrorMessage = currenciesResult.Error?.Message ?? "Nie udało się pobrać walut.";
                return;
            }
            var currencies = currenciesResult.Value!;
            foreach (var currency in currencies) Currencies.Add(currency);
            _members.Clear();
            _members.AddRange(thread.Members.Select(member => new ExpenseMemberViewModel(member.Id, member.DisplayName)));
            foreach (var member in _members) Payers.Add(new() { Id = member.Id, Name = member.Name });
            var userId = await secureStorage.GetUserIdAsync();
            var myMember = userId.HasValue && userId.Value != Guid.Empty
                ? thread.Members.FirstOrDefault(member => member.ProfileId == userId.Value)
                : null;
            _createdByThreadMemberId = myMember?.Id ?? Guid.Empty;
            if (parameter.ExpenseId is Guid expenseId)
            {
                var expenseResult = await mediator.Send(new GetExpenseQuery(thread.Id, expenseId));
                if (!expenseResult.IsSuccess)
                {
                    ErrorMessage = expenseResult.Error?.Message ?? "Nie udało się pobrać wydatku.";
                    return;
                }
                var expense = expenseResult.Value!;
                ExpenseName = expense.Name;
                CurrencyCode = expense.OriginalCurrencyCode;
                var currency = currencies.FirstOrDefault(currency => currency.Code == CurrencyCode);
                if (currency is null)
                {
                    ErrorMessage = "Waluta wydatku jest niedostępna. Nie można bezpiecznie obliczyć kwot.";
                    return;
                }
                _currencyPrecision = currency.Precision;
                SelectedCurrency = currency;
                ExpenseDate = expense.ExpenseDate.LocalDateTime.Date;
                CanSave = myMember is not null && myMember.Id != Guid.Empty &&
                    (expense.CreatedByThreadMemberId == myMember.Id ||
                     expense.Payers.Any(payer => payer.ThreadMemberId == myMember.Id));
                AvailabilityMessage = CanSave ? string.Empty : "Tylko autor wydatku lub osoba, która za niego zapłaciła, może go edytować.";
                foreach (var item in expense.Items.OrderBy(item => item.Position))
                {
                    var draft = NewItem(item.Name, item.UnitCostOriginalCurrency, item.Quantity);
                    draft.UpdateParticipants(_members.Where(member => item.Allocations.Any(allocation => allocation.ThreadMemberId == member.Id)));
                    AddDraftItem(draft);
                }
                foreach (var payer in expense.Payers)
                {
                    var input = Payers.FirstOrDefault(member => member.Id == payer.ThreadMemberId);
                    if (input is not null) input.Amount = payer.AmountPaidOriginalCurrency.ToString(CultureInfo.CurrentCulture);
                }
                // Publiczny mapper PATCH akceptuje tylko SplitTypeId=1. Nie zmieniamy po cichu
                // istniejącego innego podziału, jeśli takie dane zostały zapisane poza HTTP.
                if (expense.Items.Any(item => item.SplitMethod.Id != 1))
                {
                    CanSave = false;
                    AvailabilityMessage = "Ten wydatek używa podziału, którego edycja jest obecnie niedostępna.";
                }
                // Nie usuwamy historycznych udziałów tylko dlatego, że uczestnika zabrakło
                // w aktualnym DTO wątku. Bez jego membership ID nie można odtworzyć całego PATCH.
                if (expense.Items.SelectMany(item => item.Allocations).Any(allocation => !_members.Any(member => member.Id == allocation.ThreadMemberId)) ||
                    expense.Payers.Any(payer => !_members.Any(member => member.Id == payer.ThreadMemberId)))
                {
                    CanSave = false;
                    AvailabilityMessage = "Nie można edytować tego wydatku, ponieważ dane części jego uczestników są niedostępne.";
                }
            }
            else
            {
                var currency = currencies.FirstOrDefault(currency => currency.Code == CurrencyCode);
                if (currency is null)
                {
                    ErrorMessage = "Waluta rachunku jest niedostępna. Nie można bezpiecznie obliczyć kwot.";
                    return;
                }
                _currencyPrecision = currency.Precision;
                SelectedCurrency = currency;
                CanSave = _createdByThreadMemberId != Guid.Empty;
                AvailabilityMessage = CanSave ? string.Empty : "Tylko zalogowany uczestnik rachunku może dodać wydatek.";
            }
            OnPropertyChanged(nameof(Total));
            IsFormReady = true;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            ErrorMessage = "Nie udało się przygotować formularza. Spróbuj ponownie.";
        }
        finally { IsLoading = false; }
    }

    partial void OnSelectedCurrencyChanged(CurrencyCatalogResponseDto? value)
    {
        var newCode = value?.Code ?? string.Empty;
        if (CurrencyCode != newCode)
        {
            // Payment amounts are denominated in the selected currency, not converted here.
            foreach (var payer in Payers) payer.Amount = string.Empty;
        }
        CurrencyCode = newCode;
        _currencyPrecision = value?.Precision ?? 2;
        foreach (var item in Items)
        {
            item.CurrencyCode = CurrencyCode;
            item.CurrencyPrecision = _currencyPrecision;
        }
        OnPropertyChanged(nameof(Total));
    }

    [RelayCommand(IncludeCancelCommand = true)]
    private async Task ImportReceiptAsync(CancellationToken ct)
    {
        if (!CanImportReceipt || _parameter is null) return;
        IsReadingReceipt = true;
        ErrorMessage = string.Empty;
        var previousStatus = ReceiptStatusMessage;
        var draftApplied = false;
        ReceiptStatusMessage = "Wybierz zdjęcie paragonu…";
        try
        {
            var photo = await receiptPhotoPicker.PickAsync(ct);
            ct.ThrowIfCancellationRequested();
            if (photo is null)
            {
                ReceiptStatusMessage = previousStatus;
                return;
            }
            if (photo.Content.Length == 0 || photo.Content.Length > ParseExpenseReceiptCommand.MaxReceiptPhotoBytes)
            {
                ErrorMessage = "Wybierz niepuste zdjęcie paragonu o rozmiarze do 10 MiB.";
                ReceiptStatusMessage = previousStatus;
                return;
            }
            var isJpeg = photo.ContentType == "image/jpeg" && photo.Content.AsSpan().StartsWith(new byte[] { 0xFF, 0xD8, 0xFF });
            var isPng = photo.ContentType == "image/png" && photo.Content.AsSpan().StartsWith(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A });
            if (!isJpeg && !isPng)
            {
                ErrorMessage = "Wybierz zdjęcie w formacie JPEG lub PNG.";
                ReceiptStatusMessage = previousStatus;
                return;
            }
            if ((Items.Count > 0 || Payers.Any(payer => !string.IsNullOrWhiteSpace(payer.Amount)) ||
                 !string.IsNullOrWhiteSpace(ProductName) || !string.IsNullOrWhiteSpace(ProductPrice)) &&
                !await popupService.ShowConfirmAsync("Wczytaj paragon",
                    "Odczyt zastąpi produkty, datę i walutę w formularzu. Przy zmianie waluty kwoty wpłat zostaną wyczyszczone. Kontynuować?", "Wczytaj"))
            {
                ReceiptStatusMessage = previousStatus;
                return;
            }
            ct.ThrowIfCancellationRequested();
            ReceiptStatusMessage = "Odczytywanie paragonu…";
            var result = await mediator.Send(new ParseExpenseReceiptCommand(
                _parameter.Thread.ThreadId, photo.Content, photo.ContentType), ct);
            ct.ThrowIfCancellationRequested();
            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error?.Message ?? "Nie udało się odczytać paragonu. Spróbuj ponownie.";
                ReceiptStatusMessage = previousStatus;
                return;
            }
            var draft = result.Value!;
            if (draft.ThreadId != _parameter.Thread.ThreadId || draft.Items is null || draft.Items.Count == 0)
            {
                ErrorMessage = "Odpowiedź nie zawiera poprawnych danych paragonu. Spróbuj ponownie.";
                ReceiptStatusMessage = previousStatus;
                return;
            }
            ApplyReceiptDraft(draft);
            draftApplied = true;
            var requiresReview = draft.RequiresReview || draft.Items.Any(item => item.TotalOriginalCurrency is null) ||
                Items.Any(item => string.IsNullOrWhiteSpace(item.Name) || item.Name.Trim().Length > 200 ||
                    !item.HasValidAmount || !string.IsNullOrEmpty(item.ReceiptWarning));
            ReceiptStatusMessage = requiresReview
                ? $"Wczytano {Items.Count} poz. Sprawdź paragon i uzupełnij brakujące dane lub produkty."
                : $"Wczytano {Items.Count} poz. Sprawdź dane i wybierz podział.";
            if (requiresReview)
            {
                await popupService.ShowInfoAsync("Paragon wymaga uzupełnienia",
                    "Nie udało się poprawnie odczytać wszystkich pozycji lub cen. Sprawdź wczytane produkty, uzupełnij brakujące dane i dodaj pominięte pozycje ręcznie.");
            }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            if (!draftApplied) ReceiptStatusMessage = previousStatus;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            ErrorMessage = draftApplied
                ? "Dane paragonu zostały wczytane, ale nie udało się wyświetlić komunikatu. Sprawdź produkty i uzupełnij brakujące dane."
                : "Nie udało się wczytać zdjęcia paragonu. Spróbuj ponownie.";
            if (!draftApplied) ReceiptStatusMessage = previousStatus;
        }
        finally { IsReadingReceipt = false; }
    }

    private void ApplyReceiptDraft(ExpenseReceiptDraftResponseDto draft)
    {
        var currency = Currencies.FirstOrDefault(candidate =>
            string.Equals(candidate.Code, draft.OriginalCurrencyCode, StringComparison.OrdinalIgnoreCase));
        // Prepare all rows before replacing user input. Missing OCR fields stay editable and empty.
        var items = draft.Items.OrderBy(item => item.Position).Select(item => new ExpenseDraftItemViewModel
        {
            Name = item.Name,
            CurrencyCode = currency?.Code ?? string.Empty,
            CurrencyPrecision = currency?.Precision ?? 2,
            PriceText = item.UnitCostOriginalCurrency?.ToString(CultureInfo.CurrentCulture) ?? string.Empty,
            QuantityText = item.Quantity?.ToString(CultureInfo.CurrentCulture) ?? string.Empty,
            ReceiptTotal = item.TotalOriginalCurrency,
            ReceiptCurrencyCode = draft.OriginalCurrencyCode ?? string.Empty,
            ParticipantsText = string.Empty
        }).ToList();
        Items.Clear();
        SelectedCurrency = currency;
        ExpenseDate = draft.ExpenseDate?.ToDateTime(TimeOnly.MinValue);
        if (!string.IsNullOrWhiteSpace(draft.Name)) ExpenseName = draft.Name;
        foreach (var item in items) AddDraftItem(item);
        ProductName = ProductPrice = string.Empty;
        ProductQuantity = "1";
        IsAddingProduct = false;
        OnPropertyChanged(nameof(Total));
    }

    private ExpenseDraftItemViewModel NewItem(string name, decimal price, decimal quantity)
        => new()
        {
            Name = name, CurrencyCode = CurrencyCode, CurrencyPrecision = _currencyPrecision,
            PriceText = price.ToString(CultureInfo.CurrentCulture),
            QuantityText = quantity.ToString(CultureInfo.CurrentCulture)
        };

    private void AddDraftItem(ExpenseDraftItemViewModel item)
    {
        item.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName is nameof(ExpenseDraftItemViewModel.LineTotal) or nameof(ExpenseDraftItemViewModel.HasValidAmount))
                OnPropertyChanged(nameof(Total));
        };
        Items.Add(item);
        OnPropertyChanged(nameof(Total));
    }

    [RelayCommand]
    private void ToggleAddProduct()
    {
        if (!IsFormReady || !IsEditorSurfaceEnabled) return;
        IsAddingProduct = !IsAddingProduct;
        if (IsAddingProduct)
            foreach (var item in Items) item.IsExpanded = false;
    }

    [RelayCommand]
    private void ToggleProductDetails(ExpenseDraftItemViewModel item)
    {
        if (!IsEditorSurfaceEnabled || !Items.Contains(item)) return;
        var expand = !item.IsExpanded;
        foreach (var candidate in Items) candidate.IsExpanded = expand && ReferenceEquals(candidate, item);
        if (expand) IsAddingProduct = false;
    }

    private void RevealProduct(ExpenseDraftItemViewModel item)
    {
        foreach (var candidate in Items) candidate.IsExpanded = ReferenceEquals(candidate, item);
        IsAddingProduct = false;
        ProductReviewRequested?.Invoke(item);
    }

    [RelayCommand]
    private async Task AddProductAsync()
    {
        if (!IsFormReady || !IsEditorSurfaceEnabled) return;
        if (string.IsNullOrWhiteSpace(ProductName) || ProductName.Trim().Length > 200 ||
            !ExpenseAmount.TryParse(ProductPrice, out var price) || price <= 0 ||
            price > 999_999_999_999_999.9999m || decimal.Round(price, _currencyPrecision) != price ||
            !ExpenseAmount.TryParse(ProductQuantity, out var quantity) || quantity <= 0 ||
            quantity > 9_999_999_999.9999m || decimal.Round(quantity, 4) != quantity)
        {
            await popupService.ShowErrorAsync("Sprawdź produkt", $"Wpisz nazwę (maksymalnie 200 znaków), dodatnią cenę (do {_currencyPrecision} miejsc po przecinku) i ilość (do 4 miejsc po przecinku).");
            return;
        }
        try { _ = checked(price * quantity); }
        catch (OverflowException)
        {
            await popupService.ShowErrorAsync("Sprawdź produkt", "Cena lub ilość jest zbyt duża.");
            return;
        }
        var item = NewItem(ProductName.Trim(), price, quantity);
        item.UpdateParticipants(_members);
        AddDraftItem(item);
        ProductName = ProductPrice = string.Empty;
        ProductQuantity = "1";
        IsAddingProduct = false;
    }

    [RelayCommand]
    private async Task RemoveProductAsync(ExpenseDraftItemViewModel item)
    {
        if (!IsEditorSurfaceEnabled) return;
        if (await popupService.ShowConfirmAsync("Usuń produkt", $"Czy usunąć „{item.Name}” z wydatku?", "Usuń"))
        {
            Items.Remove(item);
            OnPropertyChanged(nameof(Total));
        }
    }

    [RelayCommand]
    private void EditParticipants(ExpenseDraftItemViewModel item)
    {
        if (!IsEditorSurfaceEnabled || !Items.Contains(item)) return;
        _selectedItem = item;
        _editAllParticipants = false;
        ParticipantEditorTitle = "Podział produktu";
        OpenParticipants(item.Participants.Select(member => member.Id).ToHashSet());
    }

    [RelayCommand]
    private void EditAllParticipants()
    {
        if (!IsEditorSurfaceEnabled || Items.Count == 0) return;
        _selectedItem = null;
        _editAllParticipants = true;
        ParticipantEditorTitle = "Podział wszystkich produktów";
        // Preselect only a shared existing choice; choosing a new bulk split is explicit.
        var commonSelection = Items[0].Participants.Select(member => member.Id).ToHashSet();
        if (Items.Any(item => !commonSelection.SetEquals(item.Participants.Select(member => member.Id))))
            commonSelection.Clear();
        OpenParticipants(commonSelection);
    }

    private void OpenParticipants(HashSet<Guid> selectedIds)
    {
        ParticipantSearch = string.Empty;
        _participantChoices = _members.Select(member => new ExpenseParticipantViewModel
        {
            Id = member.Id, Name = member.Name,
            IsSelected = selectedIds.Contains(member.Id)
        }).ToList();
        UpdateParticipantLists();
        IsParticipantEditorOpen = true;
    }

    partial void OnParticipantSearchChanged(string value) => UpdateParticipantLists();

    [RelayCommand]
    private void ToggleParticipant(ExpenseParticipantViewModel member)
    {
        member.IsSelected = !member.IsSelected;
        UpdateParticipantLists();
    }

    private void UpdateParticipantLists()
    {
        AvailableParticipants.Clear();
        AddedParticipants.Clear();
        foreach (var member in _participantChoices)
        {
            if (member.IsSelected) AddedParticipants.Add(member);
            else if (string.IsNullOrWhiteSpace(ParticipantSearch) ||
                member.Name.Contains(ParticipantSearch.Trim(), StringComparison.CurrentCultureIgnoreCase))
                AvailableParticipants.Add(member);
        }
    }

    [RelayCommand]
    private async Task SaveParticipantsAsync()
    {
        if (!IsParticipantEditorOpen) return;
        var selected = _participantChoices.Where(member => member.IsSelected).ToList();
        if (selected.Count == 0)
        {
            await popupService.ShowErrorAsync("Wybierz uczestnika", "Produkt musi być przypisany przynajmniej jednej osobie.");
            return;
        }
        var participants = selected.Select(member => new ExpenseMemberViewModel(member.Id, member.Name)).ToList();
        if (_editAllParticipants)
        {
            foreach (var item in Items) item.UpdateParticipants(participants);
        }
        else _selectedItem?.UpdateParticipants(participants);
        CloseParticipants();
    }

    [RelayCommand]
    private void CloseParticipants()
    {
        IsParticipantEditorOpen = false;
        _selectedItem = null;
        _editAllParticipants = false;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (!CanSave || !IsEditorSurfaceEnabled || !IsFormReady || _parameter is null) return;
        ErrorMessage = string.Empty;
        if (!IsEditing && (ExpenseDate is null || SelectedCurrency is null))
        {
            ErrorMessage = "Wybierz datę i walutę wydatku.";
            return;
        }
        if (string.IsNullOrWhiteSpace(ExpenseName) || ExpenseName.Trim().Length > 200)
        {
            ErrorMessage = "Podaj nazwę wydatku (maksymalnie 200 znaków).";
            return;
        }
        var invalidItem = Items.FirstOrDefault(item =>
            string.IsNullOrWhiteSpace(item.Name) || item.Name.Trim().Length > 200 ||
            item.UnitCost <= 0 || item.Quantity <= 0 || item.Participants.Count == 0 ||
            item.UnitCost > 999_999_999_999_999.9999m || item.Quantity > 9_999_999_999.9999m ||
            decimal.Round(item.Quantity, 4) != item.Quantity ||
            decimal.Round(item.UnitCost, _currencyPrecision) != item.UnitCost || !item.HasValidAmount);
        if (Items.Count == 0 || invalidItem is not null)
        {
            ErrorMessage = Items.Count == 0 ? "Dodaj przynajmniej jeden produkt." : "Uzupełnij zaznaczony produkt: nazwę, cenę, ilość i podział.";
            if (invalidItem is not null) RevealProduct(invalidItem);
            else IsAddingProduct = true;
            return;
        }
        var payers = new List<UpdateExpensePayerRequestDto>();
        foreach (var payer in Payers.Where(payer => !string.IsNullOrWhiteSpace(payer.Amount)))
        {
            if (!ExpenseAmount.TryParse(payer.Amount, out var amount) || amount < 0 || amount > 999_999_999_999_999.9999m ||
                decimal.Round(amount, _currencyPrecision) != amount)
            {
                ErrorMessage = $"Sprawdź kwotę wpłaty: {payer.Name}.";
                return;
            }
            if (amount > 0) payers.Add(new(payer.Id, amount));
        }
        try
        {
            if (Items.Any(item => item.LineTotal <= 0 || item.LineTotal > 999_999_999_999_999.9999m) ||
                Items.Sum(item => item.LineTotal) > 999_999_999_999_999.9999m ||
                payers.Sum(payer => payer.AmountPaidOriginalCurrency) != Items.Sum(item => item.LineTotal))
            {
                ErrorMessage = "Suma wpłat musi być równa sumie produktów.";
                return;
            }
        }
        catch (OverflowException)
        {
            ErrorMessage = "Łączna kwota jest zbyt duża.";
            return;
        }
        IsLoading = true;
        var saved = false;
        try
        {
            var items = Items.Select((item, index) => new UpdateExpenseItemRequestDto(item.Name.Trim(),
                item.UnitCost, item.Quantity, 1, item.Participants.Select(member => member.Id).ToList(), index)).ToList();
            var result = _parameter.ExpenseId is Guid expenseId
                ? await mediator.Send(new UpdateExpenseCommand(_parameter.Thread.ThreadId, expenseId,
                    new ExpensePatchRequestDto(ExpenseName.Trim(), payers, items)))
                : await mediator.Send(new CreateExpenseCommand(_parameter.Thread.ThreadId,
                    new CreateExpenseRequestDto(ExpenseName.Trim(), CurrencyCode,
                        new DateTimeOffset(DateTime.SpecifyKind(ExpenseDate!.Value.Date, DateTimeKind.Local)).ToUniversalTime(),
                        _createdByThreadMemberId, payers, items)));
            if (!result.IsSuccess)
            {
                ErrorMessage = result.Error?.Message ?? "Nie udało się zapisać wydatku.";
                return;
            }
            saved = true;
            CanSave = false;
            await navigationService.GoBackAsync();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
            ErrorMessage = saved
                ? "Wydatek został zapisany, ale nie udało się zamknąć formularza. Wróć do listy wydatków."
                : "Nie udało się zapisać wydatku. Spróbuj ponownie.";
        }
        finally { IsLoading = false; }
    }

    [RelayCommand]
    private async Task CancelAsync()
    {
        if (IsReadingReceipt)
        {
            ImportReceiptCommand.Cancel();
            return;
        }
        if (IsLoading) return;
        if ((Items.Count > 0 || !string.IsNullOrWhiteSpace(ExpenseName)) &&
            !await popupService.ShowConfirmAsync("Zamknij formularz", "Niezapisane zmiany zostaną utracone.", "Zamknij"))
            return;
        await navigationService.GoBackAsync();
    }
}
