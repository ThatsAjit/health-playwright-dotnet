using System.Text.RegularExpressions;
using CuraTests.Pages;
using CuraTests.Support;
using NUnit.Framework;
using Reqnroll;

namespace CuraTests.Steps;

/// <summary>Direct access to patient pages, the side menu's open and close controls and the footer furniture.</summary>
[Binding]
public sealed class AccessSteps
{
    private readonly ScenarioState _state;

    public AccessSteps(ScenarioState state)
    {
        _state = state;
    }

    /// <summary>Types the address of a page instead of using a link, e.g. history.php.</summary>
    [When("I open the page {string} directly")]
    public Task WhenIOpenThePageDirectly(string page) => _state.Page.GotoAsync(TestConfig.BaseUrl.TrimEnd('/') + "/" + page);

    [When("I open the side menu")]
    public Task WhenIOpenTheSideMenu() => new SideMenu(_state.Page).OpenAsync();

    [When("I close the side menu")]
    public Task WhenICloseTheSideMenu() => new SideMenu(_state.Page).CloseAsync();

    [Given("I tick hospital readmission and untick it again")]
    [When("I tick hospital readmission and untick it again")]
    public async Task WhenITickHospitalReadmissionAndUntickItAgain()
    {
        var page = _state.RequireAppointment();
        await page.SetReadmissionAsync(true);
        Assert.That(await page.IsReadmissionAppliedAsync(), Is.True, "Readmission ticked");
        await page.SetReadmissionAsync(false);
        Assert.That(await page.IsReadmissionAppliedAsync(), Is.False, "Readmission still ticked");
    }

    [Then("the side menu is open")]
    public Task ThenTheSideMenuIsOpen() => new SideMenu(_state.Page).ExpectOpenAsync(true);

    [Then("the side menu is closed")]
    public Task ThenTheSideMenuIsClosed() => new SideMenu(_state.Page).ExpectOpenAsync(false);

    [Then("the footer social icons are:")]
    public async Task ThenTheFooterSocialIconsAre(DataTable table)
    {
        var expected = new List<string> { table.Header.First() };
        expected.AddRange(table.Rows.Select(r => r[0]));
        Assert.That(await new Footer(_state.Page).SocialIconsAsync(), Is.EqualTo(expected), "Footer social icons");
    }

    [Then("the footer copyright is {string} followed by a year")]
    public async Task ThenTheFooterCopyrightIsFollowedByAYear(string text)
    {
        var copyright = await new Footer(_state.Page).CopyrightAsync();
        Assert.That(copyright, Does.Match("^" + Regex.Escape(text) + @" 20\d{2}$"), "Footer copyright");
    }
}
