using Microsoft.Playwright;

namespace CuraTests.Pages;

/// <summary>Appointment Confirmation page (appointment.php#summary).</summary>
public class ConfirmationPage : BasePage
{
    public ConfirmationPage(IPage page) : base(page)
    {
    }

    public ILocator Title => Page.Locator("h2", new() { HasText = "Appointment Confirmation" });
    private ILocator Notice => Page.Locator("#summary p.lead");
    private ILocator GoHomeLink => Page.Locator("a", new() { HasText = "Go to Homepage" });

    public async Task<ConfirmationPage> WaitForLoadAsync()
    {
        await Title.WaitForAsync();
        return this;
    }

    public async Task<bool> IsDisplayedAsync() => await Title.CountAsync() > 0;

    /// <summary>The lead paragraph under the confirmation heading.</summary>
    public async Task<string> NoticeAsync() => (await Notice.InnerTextAsync()).Trim();

    /// <summary>facility, hospital_readmission, program, visit_date or comment.</summary>
    public async Task<string> FieldAsync(string id) =>
        (await Page.Locator($"#summary #{id}").InnerTextAsync()).Trim();

    public async Task<HomePage> GoToHomepageAsync()
    {
        await GoHomeLink.ClickAsync();
        return await new HomePage(Page).WaitForLoadAsync();
    }
}
