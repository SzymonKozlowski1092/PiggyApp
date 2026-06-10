namespace PiggyApp.Frontend.Application.Common.Result
{
    public sealed record AppError(
        int Code,
        string Message);
}
