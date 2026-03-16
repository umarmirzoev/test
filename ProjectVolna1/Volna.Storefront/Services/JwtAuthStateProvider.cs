using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Components.Authorization;

namespace Volna.Storefront.Services;

public class JwtAuthStateProvider : AuthenticationStateProvider
{
    private readonly BrowserStorageService _storage;
    private const string TokenKey = "auth_token";

    public JwtAuthStateProvider(BrowserStorageService storage)
    {
        _storage = storage;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var token = await _storage.GetItemAsync(TokenKey);
        if (string.IsNullOrWhiteSpace(token))
            return Anonymous();

        var identity = new ClaimsIdentity(ParseClaims(token), "jwt");
        return new AuthenticationState(new ClaimsPrincipal(identity));
    }

    public async Task MarkUserAuthenticatedAsync(string token)
    {
        await _storage.SetItemAsync(TokenKey, token);
        var identity = new ClaimsIdentity(ParseClaims(token), "jwt");
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(new ClaimsPrincipal(identity))));
    }

    public async Task LogoutAsync()
    {
        await _storage.RemoveItemAsync(TokenKey);
        NotifyAuthenticationStateChanged(Task.FromResult(Anonymous()));
    }

    public Task<string?> GetTokenAsync() => _storage.GetItemAsync(TokenKey).AsTask();

    private static AuthenticationState Anonymous() =>
        new(new ClaimsPrincipal(new ClaimsIdentity()));

    private static IEnumerable<Claim> ParseClaims(string jwt)
    {
        var payload = jwt.Split('.')[1];
        var jsonBytes = ParseBase64WithoutPadding(payload);
        var keyValuePairs = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(jsonBytes) ?? new();
        var claims = new List<Claim>();

        foreach (var kv in keyValuePairs)
        {
            if (kv.Key == "role" || kv.Key == ClaimTypes.Role || kv.Key == "http://schemas.microsoft.com/ws/2008/06/identity/claims/role")
            {
                if (kv.Value.ValueKind == JsonValueKind.Array)
                {
                    foreach (var role in kv.Value.EnumerateArray())
                        claims.Add(new Claim(ClaimTypes.Role, role.GetString() ?? string.Empty));
                }
                else
                {
                    claims.Add(new Claim(ClaimTypes.Role, kv.Value.GetString() ?? string.Empty));
                }

                continue;
            }

            if (kv.Key == "nameid" || kv.Key == ClaimTypes.NameIdentifier || kv.Key == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier")
                claims.Add(new Claim(ClaimTypes.NameIdentifier, kv.Value.GetString() ?? string.Empty));
            else if (kv.Key == "unique_name" || kv.Key == "name" || kv.Key == ClaimTypes.Name || kv.Key == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name")
                claims.Add(new Claim(ClaimTypes.Name, kv.Value.GetString() ?? string.Empty));
            else if (kv.Key == "email" || kv.Key == ClaimTypes.Email)
                claims.Add(new Claim(ClaimTypes.Email, kv.Value.GetString() ?? string.Empty));
            else
                claims.Add(new Claim(kv.Key, kv.Value.ToString()));
        }

        return claims;
    }

    private static byte[] ParseBase64WithoutPadding(string base64)
    {
        var output = base64.Replace('-', '+').Replace('_', '/');
        switch (output.Length % 4)
        {
            case 2: output += "=="; break;
            case 3: output += "="; break;
        }

        return Convert.FromBase64String(output);
    }
}
