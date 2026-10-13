using System.Net;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NSubstitute;
using WasabiBot.Api.Features.Music;
using WasabiBot.Api.Frontend;

namespace WasabiBot.UnitTests.Frontend;

public class HomepageTests
{
    [Test]
    public async Task Get_UnauthenticatedUser_ShowsSignInInsteadOfRedirecting()
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            ApplicationName = typeof(App).Assembly.FullName,
            EnvironmentName = "Staging"
        });
        builder.WebHost.UseUrls("http://127.0.0.1:0");
        builder.Logging.ClearProviders();
        builder.Services.AddRazorComponents().AddInteractiveServerComponents();
        builder.Services.AddCascadingAuthenticationState();
        builder.Services.AddDataProtection().UseEphemeralDataProtectionProvider();
        builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options => options.Events.OnRedirectToLogin = context =>
            {
                context.Response.Redirect("/");
                return Task.CompletedTask;
            });
        builder.Services.AddAuthorizationBuilder().AddPolicy("DiscordGuildMember", policy =>
        {
            policy.AddAuthenticationSchemes(CookieAuthenticationDefaults.AuthenticationScheme);
            policy.RequireAuthenticatedUser();
        });
        builder.Services.AddSingleton(Substitute.For<IMusicDashboardService>());
        builder.Services.AddSingleton(Substitute.For<IMusicDashboardControlService>());
        builder.Services.AddSingleton(Substitute.For<IMusicDashboardSearchService>());
        builder.Services.AddSingleton(Substitute.For<IMusicDashboardQueueService>());
        builder.Services.AddSingleton(Substitute.For<IMusicFavoritesService>());

        await using var app = builder.Build();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseAntiforgery();
        app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
        await app.StartAsync();

        using var handler = new HttpClientHandler { AllowAutoRedirect = false };
        using var client = new HttpClient(handler) { BaseAddress = new Uri(app.Urls.Single()) };
        using var response = await client.GetAsync("/");
        var html = await response.Content.ReadAsStringAsync();

        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.OK);
        await Assert.That(response.Headers.Location).IsNull();
        await Assert.That(html).Contains("Sign in to control music");
        await Assert.That(html).Contains("id=\"music-login-link\"");
        await Assert.That(html).DoesNotContain("id=\"music-shell\"");
    }
}
