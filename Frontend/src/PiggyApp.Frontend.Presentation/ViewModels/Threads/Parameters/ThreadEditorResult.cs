namespace PiggyApp.Frontend.Presentation.ViewModels.Threads.Parameters;

// A popup closes before its caller refreshes the list or opens the created thread.
public sealed record ThreadEditorResult(ThreadNavigationParameter? CreatedThread = null, bool Joined = false);

