using Microsoft.Playwright;
using CuraTests.Support;

namespace CuraTests.Pages;

/// <summary>CURA home page with the Make Appointment button and the slide-out menu.</summary>
public class HomePage : BasePage
{
    public HomePage(IPage page) : base(page)
    {
    }

    public ILocator MakeAppointmentButton => Page.Locator("#btn-make-appointment");

    public async Task<HomePage> OpenAsync()
    {
        await Page.GotoAsync(TestConfig.BaseUrl.TrimEnd('/') + "/");
        return await WaitForLoadAsync();
    }

    public async Task<HomePage> WaitForLoadAsync()
    {
        await MakeAppointmentButton.WaitForAsync();
        return this;
    }

    public Task<bool> IsDisplayedAsync() => MakeAppointmentButton.IsVisibleAsync();

    public async Task<string> TitleAsync() => (await Page.TitleAsync()).Trim();

    /// <summary>The big heading in the hero banner.</summary>
    public async Task<string> HeroHeadingAsync() => (await Page.Locator("h1").First.InnerTextAsync()).Trim();

    /// <summary>The tagline under the hero heading.</summary>
    public async Task<string> HeroTaglineAsync() => (await Page.Locator("h3").First.InnerTextAsync()).Trim();

    /// <summary>Clicking Make Appointment opens the login page when logged out, or the appointment form when logged in.</summary>
    public Task ClickMakeAppointmentAsync() => MakeAppointmentButton.ClickAsync();
}
