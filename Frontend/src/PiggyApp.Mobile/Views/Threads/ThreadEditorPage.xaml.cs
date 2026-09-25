using PiggyApp.Frontend.Presentation.ViewModels.Threads;
using PiggyApp.Mobile.Common.Pages;

namespace PiggyApp.Mobile.Views.Threads;

public partial class ThreadEditorPage : ParameterizedContentPage
{
    public ThreadEditorPage(ThreadEditorViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
