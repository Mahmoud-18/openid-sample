namespace Fabritec.AuthServer.Models;

public sealed class LoggedOutViewModel
{
    public required string FinalRedirectUri { get; init; }

    public IReadOnlyList<string> FrontChannelLogoutUris { get; init; } = [];
}
