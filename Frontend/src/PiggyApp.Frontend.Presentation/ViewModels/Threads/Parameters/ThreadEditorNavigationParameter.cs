using PiggyApp.Frontend.Core.Constants.Threads;

namespace PiggyApp.Frontend.Presentation.ViewModels.Threads.Parameters;

public enum ContactCreationAction
{
    Cancel,
    EnterCode,
    GenerateCode,
    CreatePlaceholder
}

public sealed record ThreadEditorNavigationParameter(
    ThreadTypeFilter ThreadType,
    ContactCreationAction Action = ContactCreationAction.Cancel);
