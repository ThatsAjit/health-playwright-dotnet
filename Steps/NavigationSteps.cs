using CuraTests.Pages;
using CuraTests.Support;
using NUnit.Framework;
using Reqnroll;

namespace CuraTests.Steps;

/// <summary>Side-menu navigation, the profile page and the appointment form's default values.</summary>
[Binding]
public sealed class NavigationSteps
{
    private readonly ScenarioState _state;

    public NavigationSteps(ScenarioState state)
    {
        _state = state;
    }

    [Then("the menu lists exactly:")]
    public async Task ThenTheMenuListsExactly(DataTable table)
    {
        var expected = new List<string> { table.Header.First() };
        expected.AddRange(table.Rows.Select(r => r[0]));
        var items = await (await new SideMenu(_state.Page).OpenAsync()).MenuItemsAsync();
        Assert.That(items, Is.EqualTo(expected), "Menu items");
    }

    [Then("the menu does not offer {string}")]
    public async Task ThenTheMenuDoesNotOffer(string link)
    {
        Assert.That(await (await new SideMenu(_state.Page).OpenAsync()).LinksAsync(), Does.Not.Contain(link));
    }

    [Then("I am on the profile page")]
    public async Task ThenIAmOnTheProfilePage()
    {
        var profile = await new ProfilePage(_state.Page).WaitForLoadAsync();
        Assert.That(await profile.IsDisplayedAsync(), Is.True, "Profile heading is shown");
        Assert.That(_state.Page.Url, Does.Contain("profile.php#profile"));
    }

    [Then("the profile page says {string}")]
    public async Task ThenTheProfilePageSays(string notice)
    {
        Assert.That(await new ProfilePage(_state.Page).NoticeAsync(), Is.EqualTo(notice), "Profile notice");
    }

    /// <summary>Logged in, the form is part of the home page itself, so only its presence is checked, not the URL.</summary>
    [Then("the appointment form is shown")]
    public async Task ThenTheAppointmentFormIsShown()
    {
        var form = await new AppointmentPage(_state.Page).WaitForLoadAsync();
        Assert.That(await form.IsDisplayedAsync(), Is.True, "Appointment form is shown");
    }

    [Then("the appointment form has the defaults:")]
    public async Task ThenTheAppointmentFormHasTheDefaults(DataTable table)
    {
        var form = _state.RequireAppointment();
        foreach (var (key, value) in AppointmentSteps.KeyValues(table))
        {
            var actual = key switch
            {
                "facility" => await form.SelectedFacilityAsync(),
                "readmission" => await form.IsReadmissionAppliedAsync() ? "Yes" : "No",
                "program" => await form.SelectedProgramAsync(),
                "comment" => await form.CommentAsync(),
                _ => throw new ArgumentException($"Unknown form field: {key}"),
            };
            Assert.That(actual, Is.EqualTo(value ?? ""), key);
        }
    }
}
