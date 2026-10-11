using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MediatR;
using PiggyApp.Frontend.Application.Abstractions.Storage;
using PiggyApp.Frontend.Application.Threads.Commands.CreateInviteCode;
using PiggyApp.Frontend.Application.Threads.Queries.GetThreadDetails;
using PiggyApp.Frontend.Core.Constants.Threads;
using PiggyApp.Frontend.Presentation.Abstractions.Navigation;
using PiggyApp.Frontend.Presentation.ViewModels.Threads.Parameters;

namespace PiggyApp.Frontend.Presentation.ViewModels.Threads;

public partial class ThreadSettingsViewModel(IMediator mediator, INavigationService navigationService,
    IPopupService popupService, ISecureStorageService secureStorage)
    : ObservableObject, IParameterReceiver<ThreadNavigationParameter>
{
    private ThreadNavigationParameter? _thread;
    [ObservableProperty] public partial string Name { get; set; } = string.Empty;
    [ObservableProperty] public partial string CurrencyCode { get; set; } = string.Empty;
    [ObservableProperty] public partial string PageTitle { get; set; } = "Ustawienia rachunku";
    [ObservableProperty] public partial string ThreadImage { get; set; } = "figma_thread.png";
    [ObservableProperty] public partial ObservableCollection<ThreadMemberViewModel> Members { get; set; } = new();
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ShowInviteCommand))]
    public partial bool IsBusy { get; set; }
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ShowInviteCommand))]
    public partial bool CanInvite { get; set; }
    [ObservableProperty] public partial string InviteCode { get; set; } = string.Empty;
    [ObservableProperty] public partial bool HasInviteCode { get; set; }
    [ObservableProperty] public partial bool HasError { get; set; }
    [ObservableProperty] public partial string ErrorMessage { get; set; } = string.Empty;
    private bool CanShowInvite => CanInvite && !IsBusy;

    public Task Initialize(ThreadNavigationParameter parameter)
    {
        _thread = parameter;
        Name = parameter.Name;
        PageTitle = parameter.IsContact ? "Ustawienia kontaktu" : "Ustawienia rachunku";
        ThreadImage = parameter.IsContact ? "figma_avatar.png" : "figma_thread.png";
        return RefreshAsync();
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        if (_thread is null || IsBusy) return;
        IsBusy = true;
        HasError = false;
        CanInvite = false;
        InviteCode = string.Empty;
        HasInviteCode = false;
        try
        {
            var result = await mediator.Send(new GetThreadDetailsQuery(_thread.ThreadId));
            if (!result.IsSuccess) { HasError = true; ErrorMessage = result.Error?.Message ?? "Nie udało się pobrać ustawień."; return; }
            var details = result.Value!;
            var userId = await secureStorage.GetUserIdAsync();
            Name = details.Name; CurrencyCode = details.CurrencyCode;
            Members.Clear();
            foreach (var member in details.Members)
                Members.Add(new(member.DisplayName, member.Role.Id switch { 1 => "Właściciel", 2 => "Administrator", _ => "Członek" }, member.ProfileId is null ? "Kontakt bez konta" : string.Empty));
            CanInvite = !_thread.IsContact && userId.HasValue && details.Members.Any(member => member.ProfileId == userId && member.Role.Id is 1 or 2);
        }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); HasError = true; ErrorMessage = "Nie udało się pobrać ustawień. Spróbuj ponownie."; }
        finally { IsBusy = false; }
    }

    [RelayCommand(CanExecute = nameof(CanShowInvite))]
    private async Task ShowInviteAsync()
    {
        if (_thread is null || IsBusy || !CanInvite) return;
        IsBusy = true;
        InviteCode = string.Empty;
        HasInviteCode = false;
        try
        {
            // The create endpoint returns an existing active group code or creates a new one.
            var result = await mediator.Send(new CreateInviteCodeCommand(ThreadTypeFilter.Group, _thread.ThreadId, null));
            if (!result.IsSuccess) { await popupService.ShowErrorAsync("Zaproszenie", result.Error?.Message ?? "Nie udało się pobrać kodu."); return; }
            InviteCode = result.Value!.Code; HasInviteCode = true;
        }
        catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex); await popupService.ShowErrorAsync("Zaproszenie", "Nie udało się pobrać kodu. Spróbuj ponownie."); }
        finally { IsBusy = false; }
    }

    // Threads API has no PUT/PATCH/DELETE, leave-thread, member-removal, role-change,
    // or display-name-change endpoint. Figma edit/member administration/quit dialogs
    // therefore become readable details, and destructive actions are not simulated.
    [RelayCommand] private Task GoBackAsync() => navigationService.GoBackAsync();
}

public sealed record ThreadMemberViewModel(string Name, string Role, string Description);
