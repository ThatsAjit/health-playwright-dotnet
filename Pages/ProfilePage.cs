using Microsoft.Playwright;

namespace CuraTests.Pages;

/// <summary>Profile page (profile.php#profile); the demo only shows an "Under construction." notice and a Logout button.</summary>
public class ProfilePage : BasePage
{
    public ProfilePage(IPage page) : base(page)
    {
    }

    public ILocator Title => Page.Locator("#profile h2");
    private ILocator Notice => Page.Locator("#profile p.lead").First;

    public async Task<ProfilePage> WaitForLoadAsync()
    {
        await Title.WaitForAsync();
        return this;
    }

    public async Task<bool> IsDisplayedAsync() => await Title.CountAsync() > 0 && (await Title.InnerTextAsync()).Trim() == "Profile";

    /// <summary>The first lead paragraph, "Under construction." on the demo.</summary>
    public async Task<string> NoticeAsync() => (await Notice.InnerTextAsync()).Trim();
}
