using Microsoft.Playwright;

namespace CuraTests.Pages;

/// <summary>Login page (profile.php#login). The demo account is printed on the page itself.</summary>
public class LoginPage : BasePage
{
    public LoginPage(IPage page) : base(page)
    {
    }

    public ILocator Username => Page.Locator("#txt-username");
    private ILocator Password => Page.Locator("#txt-password");
    private ILocator LoginButton => Page.Locator("#btn-login");
    public ILocator Error => Page.Locator("p.text-danger");
    public ILocator Hint => Page.Locator("p", new() { HasText = "Please login to make appointment" });
    private ILocator DemoUsername => Page.Locator("input[aria-describedby='demo_username_label']");
    private ILocator DemoPassword => Page.Locator("input[aria-describedby='demo_password_label']");

    public async Task<LoginPage> WaitForLoadAsync()
    {
        await Username.WaitForAsync();
        return this;
    }

    public Task<bool> IsDisplayedAsync() => Username.IsVisibleAsync();

    public async Task<string> HintAsync() => (await Hint.InnerTextAsync()).Trim();

    /// <summary>The demo username printed in the read-only "Demo account" block.</summary>
    public async Task<string> DemoUsernameAsync() => (await DemoUsername.InputValueAsync()).Trim();

    public async Task<string> DemoPasswordAsync() => (await DemoPassword.InputValueAsync()).Trim();

    public async Task<bool> AreDemoFieldsReadOnlyAsync() =>
        await DemoUsername.GetAttributeAsync("readonly") != null && await DemoPassword.GetAttributeAsync("readonly") != null;

    /// <summary>Submits the form; the caller decides whether to expect the appointment page or an error.</summary>
    public async Task LoginAsync(string username, string password)
    {
        await Username.FillAsync(username);
        await Password.FillAsync(password);
        await LoginButton.ClickAsync();
    }

    public async Task<AppointmentPage> LoginExpectingSuccessAsync(string username, string password)
    {
        await LoginAsync(username, password);
        return await new AppointmentPage(Page).WaitForLoadAsync();
    }

    public async Task<string> ErrorMessageAsync() => (await Error.InnerTextAsync()).Trim();
}
