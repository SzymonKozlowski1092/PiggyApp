using PiggyApp.Frontend.Presentation.Abstractions.Navigation;
using PiggyApp.Mobile.Common.Navigation;

namespace PiggyApp.Mobile.Common.Pages
{
    public class ParameterizedContentPage : ContentPage, IQueryAttributable
    {
        public async void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (!query.TryGetValue(NavigationParameterKeys.Parameter, out var parameter))
            {
                return;
            }

            if (BindingContext is null)
            {
                throw new InvalidOperationException(
                    $"{GetType().Name} has no BindingContext.");
            }

            var receiverInterface = BindingContext
                .GetType()
                .GetInterfaces()
                .FirstOrDefault(i =>
                    i.IsGenericType &&
                    i.GetGenericTypeDefinition() == typeof(IParameterReceiver<>));

            if (receiverInterface is null)
            {
                throw new InvalidOperationException(
                    $"{BindingContext.GetType().Name} does not implement IParameterReceiver<T>.");
            }

            var expectedParameterType = receiverInterface.GetGenericArguments()[0];

            if (parameter is not null && !expectedParameterType.IsInstanceOfType(parameter))
            {
                throw new InvalidOperationException(
                    $"Invalid navigation parameter. Expected {expectedParameterType.Name}, got {parameter.GetType().Name}.");
            }

            var initializeMethod = receiverInterface.GetMethod(nameof(IParameterReceiver<object>.Initialize));

            if (initializeMethod is null)
            {
                throw new InvalidOperationException(
                    $"Initialize method not found on {receiverInterface.Name}.");
            }

            var task = (Task?)initializeMethod.Invoke(BindingContext, new[] { parameter });

            if (task is not null)
            {
                await task;
            }
        }
    }
}
