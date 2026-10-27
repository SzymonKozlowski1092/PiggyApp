using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Globalization;

namespace PiggyApp.Frontend.Presentation.ViewModels.Expenses;

public sealed record ExpenseListItemViewModel(Guid Id, string Name, string Detail, string Total);
public sealed record ExpenseMemberViewModel(Guid Id, string Name);
public sealed record SettlementListItemViewModel(string Description, string Amount, string Date);

public static class ExpenseAmount
{
    public static string Format(decimal amount, string currencyCode)
        => $"{amount.ToString("0.########", CultureInfo.CurrentCulture)} {currencyCode}";

    public static bool TryParse(string? text, out decimal value)
        => decimal.TryParse(text?.Trim().Replace(',', '.'), NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
            CultureInfo.InvariantCulture, out value);
}

public partial class ExpenseItemDetailViewModel : ObservableObject
{
    public string Name { get; init; } = string.Empty;
    public string UnitCost { get; init; } = string.Empty;
    public string Quantity { get; init; } = string.Empty;
    public string Total { get; init; } = string.Empty;
    public string[] Allocations { get; init; } = [];
    public string Participants => IsExpanded
        ? string.Join(Environment.NewLine, Allocations)
        : string.Join(" · ", Allocations.Take(4));
    public bool CanExpand => Allocations.Length > 4;
    public string ExpandText => IsExpanded ? "Zwiń" : $"Rozwiń (+{Allocations.Length - 4})";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Participants))]
    [NotifyPropertyChangedFor(nameof(ExpandText))]
    public partial bool IsExpanded { get; set; }

    [RelayCommand]
    private void ToggleMembers() => IsExpanded = !IsExpanded;
}

public partial class ExpenseParticipantViewModel : ObservableObject
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;

    [ObservableProperty]
    public partial bool IsSelected { get; set; }

    [RelayCommand]
    private void Toggle() => IsSelected = !IsSelected;
}

public partial class ExpensePayerViewModel : ObservableObject
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;

    [ObservableProperty]
    public partial string Amount { get; set; } = string.Empty;
}

public partial class ExpenseDraftItemViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NeedsReview))]
    [NotifyPropertyChangedFor(nameof(ReviewText))]
    [NotifyPropertyChangedFor(nameof(RowSummary))]
    public partial string Name { get; set; } = string.Empty;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Total))]
    [NotifyPropertyChangedFor(nameof(AmountSummary))]
    [NotifyPropertyChangedFor(nameof(RowSummary))]
    [NotifyPropertyChangedFor(nameof(HasValidAmount))]
    [NotifyPropertyChangedFor(nameof(NeedsReview))]
    [NotifyPropertyChangedFor(nameof(ReviewText))]
    [NotifyPropertyChangedFor(nameof(ReceiptWarning))]
    [NotifyPropertyChangedFor(nameof(ReceiptTotalText))]
    public partial string CurrencyCode { get; set; } = string.Empty;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LineTotal))]
    [NotifyPropertyChangedFor(nameof(Total))]
    [NotifyPropertyChangedFor(nameof(ReceiptWarning))]
    [NotifyPropertyChangedFor(nameof(ReceiptTotalText))]
    [NotifyPropertyChangedFor(nameof(HasValidAmount))]
    [NotifyPropertyChangedFor(nameof(NeedsReview))]
    [NotifyPropertyChangedFor(nameof(ReviewText))]
    [NotifyPropertyChangedFor(nameof(AmountSummary))]
    [NotifyPropertyChangedFor(nameof(RowSummary))]
    public partial int CurrencyPrecision { get; set; } = 2;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LineTotal))]
    [NotifyPropertyChangedFor(nameof(Total))]
    [NotifyPropertyChangedFor(nameof(ReceiptWarning))]
    [NotifyPropertyChangedFor(nameof(ReceiptTotalText))]
    [NotifyPropertyChangedFor(nameof(HasValidAmount))]
    [NotifyPropertyChangedFor(nameof(NeedsReview))]
    [NotifyPropertyChangedFor(nameof(ReviewText))]
    [NotifyPropertyChangedFor(nameof(AmountSummary))]
    [NotifyPropertyChangedFor(nameof(RowSummary))]
    public partial string PriceText { get; set; } = string.Empty;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LineTotal))]
    [NotifyPropertyChangedFor(nameof(Total))]
    [NotifyPropertyChangedFor(nameof(ReceiptWarning))]
    [NotifyPropertyChangedFor(nameof(ReceiptTotalText))]
    [NotifyPropertyChangedFor(nameof(HasValidAmount))]
    [NotifyPropertyChangedFor(nameof(NeedsReview))]
    [NotifyPropertyChangedFor(nameof(ReviewText))]
    [NotifyPropertyChangedFor(nameof(AmountSummary))]
    [NotifyPropertyChangedFor(nameof(RowSummary))]
    public partial string QuantityText { get; set; } = "1";
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ToggleDetailsText))]
    public partial bool IsExpanded { get; set; }
    public string ToggleDetailsText => IsExpanded ? "Zwiń" : "Edytuj";
    public decimal? ReceiptTotal { get; init; }
    public string ReceiptCurrencyCode { get; init; } = string.Empty;
    public string ReceiptTotalText => ReceiptTotal is decimal total && !string.IsNullOrEmpty(ReceiptWarning)
        ? $"Na paragonie: {ExpenseAmount.Format(total, ReceiptCurrencyCode).TrimEnd()}"
        : string.Empty;
    public string ReceiptWarning => ReceiptTotal is null ? string.Empty
        : !HasValidAmount
            ? "Sprawdź cenę i ilość."
            : LineTotal != ReceiptTotal
                ? "Cena × ilość nie zgadza się z paragonem."
                : string.Empty;
    public bool HasValidAmount
    {
        get
        {
            if (string.IsNullOrWhiteSpace(CurrencyCode) ||
                !ExpenseAmount.TryParse(PriceText, out var price) || price <= 0 || price > 999_999_999_999_999.9999m ||
                !ExpenseAmount.TryParse(QuantityText, out var quantity) || quantity <= 0 || quantity > 9_999_999_999.9999m ||
                decimal.Round(price, CurrencyPrecision) != price || decimal.Round(quantity, 4) != quantity)
                return false;
            try
            {
                var total = decimal.Round(checked(price * quantity), CurrencyPrecision, MidpointRounding.ToEven);
                return total > 0 && total <= 999_999_999_999_999.9999m;
            }
            catch (OverflowException) { return false; }
        }
    }
    public bool NeedsReview => !HasValidAmount || string.IsNullOrWhiteSpace(Name) || Name.Trim().Length > 200 ||
        Participants.Count == 0 || !string.IsNullOrEmpty(ReceiptWarning);
    public string ReviewText => string.IsNullOrWhiteSpace(Name) || Name.Trim().Length > 200 ? "Sprawdź nazwę"
        : !HasValidAmount ? "Sprawdź kwoty"
        : !string.IsNullOrEmpty(ReceiptWarning) ? "Sprawdź sumę"
        : Participants.Count == 0 ? "Wybierz podział"
        : string.Empty;
    public string AmountSummary => HasValidAmount
        ? $"{Quantity.ToString("0.####", CultureInfo.CurrentCulture)} × {ExpenseAmount.Format(UnitCost, CurrencyCode)}"
        : "Uzupełnij cenę i ilość";
    public string ParticipantsSummary => Participants.Count == 0 ? "Bez podziału"
        : Participants.Count <= 2 ? string.Join(", ", Participants.Select(member => member.Name))
        : $"{Participants[0].Name} +{Participants.Count - 1}";
    public string RowSummary => !HasValidAmount ? AmountSummary
        : $"{AmountSummary} · {(string.IsNullOrEmpty(ReviewText) ? ParticipantsSummary : ReviewText)}";
    public decimal UnitCost => ExpenseAmount.TryParse(PriceText, out var value) ? value : 0;
    public decimal Quantity => ExpenseAmount.TryParse(QuantityText, out var value) ? value : 0;
    public decimal LineTotal
    {
        get
        {
            try { return decimal.Round(UnitCost * Quantity, CurrencyPrecision, MidpointRounding.ToEven); }
            catch (OverflowException) { return 0; }
        }
    }
    public string Total => HasValidAmount ? ExpenseAmount.Format(LineTotal, CurrencyCode) : "—";
    public List<ExpenseMemberViewModel> Participants { get; set; } = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ParticipantsSummary))]
    [NotifyPropertyChangedFor(nameof(NeedsReview))]
    [NotifyPropertyChangedFor(nameof(ReviewText))]
    [NotifyPropertyChangedFor(nameof(RowSummary))]
    public partial string ParticipantsText { get; set; } = string.Empty;

    public void UpdateParticipants(IEnumerable<ExpenseMemberViewModel> participants)
    {
        Participants = participants.ToList();
        ParticipantsText = string.Join(" · ", Participants.Select(member => member.Name));
        // A different selection can have the same display names.
        OnPropertyChanged(nameof(ParticipantsSummary));
        OnPropertyChanged(nameof(NeedsReview));
        OnPropertyChanged(nameof(ReviewText));
        OnPropertyChanged(nameof(RowSummary));
    }
}
