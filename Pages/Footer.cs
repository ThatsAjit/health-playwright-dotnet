using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace CuraTests.Pages;

/// <summary>The page footer: clinic name, postal address, phone and e-mail link, present on every page.</summary>
public class Footer : BasePage
{
    public Footer(IPage page) : base(page)
    {
    }

    private ILocator Name => Page.Locator("footer h4");
    private ILocator Address => Page.Locator("footer p").First;
    private ILocator Phone => Page.Locator("footer ul.list-unstyled li").First;
    private ILocator Email => Page.Locator("footer a[href^='mailto:']");

    public async Task<string> NameAsync() => (await Name.InnerTextAsync()).Trim();

    /// <summary>The address with its line break collapsed to a single space.</summary>
    public async Task<string> AddressAsync() => Regex.Replace((await Address.InnerTextAsync()).Trim(), @"\s+", " ");

    public async Task<string> PhoneAsync() => (await Phone.InnerTextAsync()).Trim();

    public async Task<string> EmailAsync() => (await Email.InnerTextAsync()).Trim();

    public async Task<string> EmailLinkAsync() => await Email.GetAttributeAsync("href") ?? "";
}
