using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PiggyApp.Expenses.Api.Controllers;
using PiggyApp.Expenses.Application.Extensions;
using PiggyApp.Expenses.Infrastructure.Extensions;

namespace PiggyApp.Expenses.Api;

public static class ExpensesModule
{
    public static void AddExpensesModule(this IMvcBuilder mvc, IHostApplicationBuilder builder)
    {
        builder.Services.AddApplication();
        builder.AddInfrastructure();
        mvc.AddApplicationPart(typeof(ExpensesController).Assembly);
    }
}
