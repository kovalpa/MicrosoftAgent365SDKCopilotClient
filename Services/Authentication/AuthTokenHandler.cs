using System.Net.Http.Headers;
using Microsoft.Identity.Web;

namespace m365SdkCsClient.Services.Authentication
{
    internal class AuthTokenHandler(
        IHttpContextAccessor httpContextAccessor,
        ITokenAcquisition tokenAcquisition,
        CopilotScope copilotScope,
        ILogger<AuthTokenHandler> logger)
        : DelegatingHandler
    {
        private readonly string _scope = copilotScope.Value;

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (request.Headers.Authorization is null)
            {
                var context = httpContextAccessor.HttpContext
                    ?? throw new InvalidOperationException("No HttpContext available");

                if (context.User.Identity?.IsAuthenticated != true)
                {
                    throw new InvalidOperationException("User is not authenticated");
                }

                try
                {
                    var accessToken = await tokenAcquisition
                        .GetAccessTokenForUserAsync(new[] { _scope });

                    request.Headers.Authorization =
                        new AuthenticationHeaderValue("Bearer", accessToken);
                }
                catch (MicrosoftIdentityWebChallengeUserException ex)
                {
                    logger.LogWarning(ex, "Token acquisition failed - user needs to re-authenticate");
                    throw new InvalidOperationException("Session expired. Please sign out and sign back in.");
                }
            }

            return await base.SendAsync(request, cancellationToken);
        }
    }
}