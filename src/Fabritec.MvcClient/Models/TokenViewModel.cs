namespace Fabritec.MvcClient.Models;

public sealed class TokenViewModel
{
    public string? AccessToken { get; init; }

    public string? RefreshToken { get; init; }

    public string? IdToken { get; init; }
}
