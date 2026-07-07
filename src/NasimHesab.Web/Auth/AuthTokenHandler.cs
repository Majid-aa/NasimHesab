namespace NasimHesab.Web.Auth;

public class AuthTokenHandler : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = TokenStore.Token;
        Console.WriteLine($"[AuthTokenHandler] Token is: {(string.IsNullOrEmpty(token) ? "NULL/EMPTY" : "SET (" + token.Length + " chars)")}");

        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }
        return await base.SendAsync(request, cancellationToken);
    }
}