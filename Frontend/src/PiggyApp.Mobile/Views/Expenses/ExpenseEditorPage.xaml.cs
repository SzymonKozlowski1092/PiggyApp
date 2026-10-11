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
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs args)
    {
        if (args.PropertyName != nameof(ExpenseEditorViewModel.IsParticipantEditorOpen)) return;
        Dispatcher.Dispatch(() =>
        {
            if (_viewModel.IsParticipantEditorOpen) ParticipantSearchEntry.Focus();
            else AddProductButton.Focus();
        });
    }

    protected override bool OnBackButtonPressed()
    {
        if (_viewModel.IsParticipantEditorOpen)
            _viewModel.CloseParticipantsCommand.Execute(null);
        else
            _ = _viewModel.CancelCommand.ExecuteAsync(null);
        return true;
    }
}
