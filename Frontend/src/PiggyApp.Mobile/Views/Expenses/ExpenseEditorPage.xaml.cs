using PiggyApp.Frontend.Presentation.ViewModels.Expenses;
using PiggyApp.Mobile.Common.Pages;
using System.ComponentModel;

namespace PiggyApp.Mobile.Views.Expenses;

public partial class ExpenseEditorPage : ParameterizedContentPage
{
    private readonly ExpenseEditorViewModel _viewModel;

    public ExpenseEditorPage(ExpenseEditorViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
        _viewModel.PropertyChanged += OnViewModelPropertyChanged;
        _viewModel.ProductReviewRequested += OnProductReviewRequested;
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs args)
    {
        if (args.PropertyName == nameof(ExpenseEditorViewModel.IsReadingReceipt))
        {
            Dispatcher.Dispatch(() =>
            {
                if (_viewModel.IsReadingReceipt) CancelReceiptButton.Focus();
                else ImportReceiptButton.Focus();
            });
            return;
        }

        if (args.PropertyName == nameof(ExpenseEditorViewModel.IsAddingProduct))
        {
            Dispatcher.Dispatch(() =>
            {
                if (_viewModel.IsAddingProduct) NewProductNameEntry.Focus();
                else ToggleAddProductButton.Focus();
            });
            return;
        }

        if (args.PropertyName != nameof(ExpenseEditorViewModel.IsParticipantEditorOpen)) return;
        Dispatcher.Dispatch(() =>
        {
            if (_viewModel.IsParticipantEditorOpen) ParticipantSearchEntry.Focus();
            else if (_viewModel.Items.Count > 0) EditAllParticipantsButton.Focus();
            else ToggleAddProductButton.Focus();
        });
    }

    private void OnProductReviewRequested(ExpenseDraftItemViewModel item)
    {
        Dispatcher.Dispatch(async () =>
        {
            var card = ProductItemsLayout.Children.OfType<Border>()
                .FirstOrDefault(candidate => ReferenceEquals(candidate.BindingContext, item));
            if (card is not null)
                await EditorScrollView.ScrollToAsync(card, ScrollToPosition.Start, animated: true);
        });
    }

    protected override bool OnBackButtonPressed()
    {
        if (_viewModel.IsReadingReceipt)
            _viewModel.ImportReceiptCancelCommand.Execute(null);
        else if (_viewModel.IsParticipantEditorOpen)
            _viewModel.CloseParticipantsCommand.Execute(null);
        else
            _ = _viewModel.CancelCommand.ExecuteAsync(null);
        return true;
    }
}
