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
    public partial string Name { get; set; } = string.Empty;
    public string CurrencyCode { get; init; } = string.Empty;
    public int CurrencyPrecision { get; init; } = 2;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LineTotal))]
    [NotifyPropertyChangedFor(nameof(Total))]
    public partial string PriceText { get; set; } = string.Empty;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LineTotal))]
    [NotifyPropertyChangedFor(nameof(Total))]
    public partial string QuantityText { get; set; } = "1";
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
    public string Total => ExpenseAmount.Format(LineTotal, CurrencyCode);
    public List<ExpenseMemberViewModel> Participants { get; set; } = [];

    [ObservableProperty]
    public partial string ParticipantsText { get; set; } = string.Empty;

    public void UpdateParticipants(IEnumerable<ExpenseMemberViewModel> participants)
    {
        Participants = participants.ToList();
        ParticipantsText = string.Join(" · ", Participants.Select(member => member.Name));
    }
}
