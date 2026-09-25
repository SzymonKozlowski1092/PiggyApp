using PiggyApp.Frontend.Presentation.ViewModels.Threads;
using PiggyApp.Mobile.Common.Pages;

namespace PiggyApp.Mobile.Views.Threads;

public partial class ThreadDetailsPage : ParameterizedContentPage
{
    private readonly ThreadDetailsViewModel _viewModel;
    private bool _hasAppeared;
    public ThreadDetailsPage(ThreadDetailsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // First load belongs to the navigation parameter receiver. Returning from
        // an expense/editor must refresh the current summary, without double-loading entry.
        if (_hasAppeared) await _viewModel.RefreshAsync();
        _hasAppeared = true;
    }
}
