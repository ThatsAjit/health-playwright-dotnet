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

    /// <summary>Names of the Font Awesome social icons in the footer, in order: facebook, twitter, dribbble.</summary>
    public async Task<IReadOnlyList<string>> SocialIconsAsync() =>
        await Page.Locator("footer ul.list-inline li i").EvaluateAllAsync<string[]>(
            "els => els.map(e => ([...e.classList].find(c => c.startsWith('fa-') && c !== 'fa-fw' && !/^fa-\\dx$/.test(c)) || '').slice(3))");

    /// <summary>The copyright line, e.g. "Copyright © CURA Healthcare Service 2026".</summary>
    public async Task<string> CopyrightAsync() =>
        Regex.Replace((await Page.Locator("footer p.text-muted").InnerTextAsync()).Trim(), @"\s+", " ");

    public async Task<string> NameAsync() => (await Name.InnerTextAsync()).Trim();

    /// <summary>The address with its line break collapsed to a single space.</summary>
    public async Task<string> AddressAsync() => Regex.Replace((await Address.InnerTextAsync()).Trim(), @"\s+", " ");

    public async Task<string> PhoneAsync() => (await Phone.InnerTextAsync()).Trim();

    public async Task<string> EmailAsync() => (await Email.InnerTextAsync()).Trim();

    public async Task<string> EmailLinkAsync() => await Email.GetAttributeAsync("href") ?? "";
}
