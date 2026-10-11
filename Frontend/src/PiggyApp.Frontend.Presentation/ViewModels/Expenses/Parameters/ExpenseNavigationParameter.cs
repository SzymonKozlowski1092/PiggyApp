using PiggyApp.Frontend.Presentation.ViewModels.Threads.Parameters;

namespace PiggyApp.Frontend.Presentation.ViewModels.Expenses.Parameters;

public sealed record ExpenseNavigationParameter(ThreadNavigationParameter Thread, Guid? ExpenseId = null);

