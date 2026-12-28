using Microsoft.Playwright;

namespace CuraTests.Pages;

/// <summary>The hamburger menu (#menu-toggle) that slides in #sidebar-wrapper with Home, Login or History/Profile/Logout.</summary>
public class SideMenu : BasePage
{
    public SideMenu(IPage page) : base(page)
    {
    }

    private ILocator Toggle => Page.Locator("#menu-toggle");
    private ILocator Links => Page.Locator("#sidebar-wrapper a:not(#menu-close)");
    private ILocator MenuItems => Page.Locator("#sidebar-wrapper li:not(.sidebar-brand) a");

    public async Task<SideMenu> OpenAsync()
    {
        await Toggle.ClickAsync();
        await Links.First.WaitForAsync();
        return this;
    }

    private ILocator Wrapper => Page.Locator("#sidebar-wrapper");

    /// <summary>
    /// Closes the menu with the cross at its top. The hamburger toggle is drawn over the cross, so a
    /// pointer click would land on the toggle; the click event is dispatched on the cross itself.
    /// </summary>
    public Task CloseAsync() => Page.Locator("#menu-close").DispatchEventAsync("click");

    /// <summary>The panel carries the class "active" while it is slid in; waits for the expected state.</summary>
    public Task ExpectOpenAsync(bool open)
    {
        var active = new System.Text.RegularExpressions.Regex(@"(^|\s)active(\s|$)");
        return open
            ? Assertions.Expect(Wrapper).ToHaveClassAsync(active)
            : Assertions.Expect(Wrapper).Not.ToHaveClassAsync(active);
    }

    public async Task<IReadOnlyList<string>> LinksAsync() =>
        (await Links.AllInnerTextsAsync()).Select(t => t.Trim()).Where(t => t.Length > 0).ToList();

    /// <summary>Clicks a menu link and waits for the navigation it triggers (Home reloads the same URL, so a URL wait would not do).</summary>
    public async Task ChooseAsync(string linkText)
    {
        var link = Page.Locator("#sidebar-wrapper a").Filter(new() { HasText = linkText }).First;
#pragma warning disable CS0612, CS0618
        await Page.RunAndWaitForNavigationAsync(() => link.ClickAsync());
#pragma warning restore CS0612, CS0618
        await Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
    }

    /// <summary>The menu entries below the brand link, in order: Home, Login or Home, History, Profile, Logout.</summary>
    public async Task<IReadOnlyList<string>> MenuItemsAsync() =>
        (await MenuItems.AllInnerTextsAsync()).Select(t => t.Trim()).Where(t => t.Length > 0).ToList();
}
