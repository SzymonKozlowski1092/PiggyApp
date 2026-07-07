using PiggyApp.Frontend.Presentation.ViewModels.Groups;

namespace PiggyApp.Mobile.Views.Groups;

public partial class GroupsListPage : ContentPage
{
    private readonly GroupsListViewModel _viewModel;

    public GroupsListPage(GroupsListViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _viewModel.InitializeAsync();
    }
}
