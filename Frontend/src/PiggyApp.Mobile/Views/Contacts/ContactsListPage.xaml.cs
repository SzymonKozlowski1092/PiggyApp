using PiggyApp.Frontend.Presentation.ViewModels.Contacts;

namespace PiggyApp.Mobile.Views.Contacts;

public partial class ContactsListPage : ContentPage
{
    private readonly ContactsListViewModel _viewModel;

    public ContactsListPage(ContactsListViewModel viewModel)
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
