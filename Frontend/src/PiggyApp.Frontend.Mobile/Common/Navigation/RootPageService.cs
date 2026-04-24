using PiggyApp.Frontend.Mobile.Abstractions.Common.Navigation;

namespace PiggyApp.Frontend.Mobile.Common.Navigation
{
    internal sealed class RootPageService : IRootPageService
    {
        public void SetRootPage(Page page)
        {
            var window = Microsoft.Maui.Controls.Application.Current?.Windows.FirstOrDefault();
            if (window is not null)
                window.Page = page;
        }
    }
}
