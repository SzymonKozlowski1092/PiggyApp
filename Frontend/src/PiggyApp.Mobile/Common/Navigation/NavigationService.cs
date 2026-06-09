using PiggyApp.Frontend.Presentation.Abstractions.Navigation;

namespace PiggyApp.Mobile.Common.Navigation
{
    internal class NavigationService : INavigationService
    {
        public async Task GoBackAsync()
        {
            var shell = Shell.Current;
            if (shell is null)
                throw new InvalidOperationException("Shell.Current is null. Navigation requires an active Shell.");

            await shell.GoToAsync("..");
        }

        public async Task GoToAndClearStackAsync<TViewModel>() where TViewModel : class
        {
            var route = GetRouteForViewModel<TViewModel>();
            var shell = Shell.Current;
            if (shell is null)
                throw new InvalidOperationException("Shell.Current is null. Navigation requires an active Shell.");

            await shell.GoToAsync($"//{route}");
        }

        public async Task GoToAsync<TViewModel>() where TViewModel : class
        {
            var route = GetRouteForViewModel<TViewModel>();
            var shell = Shell.Current;
            if (shell is null)
                throw new InvalidOperationException("Shell.Current is null. Navigation requires an active Shell.");

            await shell.GoToAsync(route);
        }

        public Task GoToAsync<TViewModel, TParameter>(TParameter parameter)
            where TViewModel : class
        {
            var route = GetRouteForViewModel<TViewModel>();

            var shell = Shell.Current;
            if (shell is null)
            {
                throw new InvalidOperationException("Shell.Current is null.");
            }

            return shell.GoToAsync(route, new Dictionary<string, object>
            {
                [NavigationParameterKeys.Parameter] = parameter!
            });
        }

        private static string GetRouteForViewModel<TViewModel>()
        {
            var viewModelName = typeof(TViewModel).Name;
            var pageName = viewModelName.EndsWith("ViewModel")
                ? viewModelName.Substring(0, viewModelName.Length - "ViewModel".Length) + "Page"
                : viewModelName + "Page";

            return pageName;
        }
    }
}
