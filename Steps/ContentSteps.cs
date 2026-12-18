using CuraTests.Pages;
using CuraTests.Support;
using NUnit.Framework;
using Reqnroll;

namespace CuraTests.Steps;

/// <summary>Static page content (hero, footer, demo account) and form behaviour around the visit date.</summary>
[Binding]
public sealed class ContentSteps
{
    private readonly ScenarioState _state;

    public ContentSteps(ScenarioState state)
    {
        _state = state;
    }

    [When("I focus the visit date field")]
    public Task WhenIFocusTheVisitDateField() => _state.RequireAppointment().OpenDatePickerAsync();

    [Then("the page title is {string}")]
    public async Task ThenThePageTitleIs(string title) => Assert.That(await _state.RequireHome().TitleAsync(), Is.EqualTo(title), "Page title");

    [Then("the hero shows the heading {string} and the tagline {string}")]
    public async Task ThenTheHeroShowsTheHeadingAndTheTagline(string heading, string tagline)
    {
        var home = _state.RequireHome();
        Assert.That(await home.HeroHeadingAsync(), Is.EqualTo(heading), "Hero heading");
        Assert.That(await home.HeroTaglineAsync(), Is.EqualTo(tagline), "Hero tagline");
    }

    /// <summary>Keys: name, address, phone, email.</summary>
    [Then("the footer shows:")]
    public async Task ThenTheFooterShows(DataTable table)
    {
        var footer = new Footer(_state.Page);
        foreach (var (key, value) in AppointmentSteps.KeyValues(table))
        {
            var actual = key switch
            {
                "name" => await footer.NameAsync(),
                "address" => await footer.AddressAsync(),
                "phone" => await footer.PhoneAsync(),
                "email" => await footer.EmailAsync(),
                _ => throw new ArgumentException($"Unknown footer field: {key}"),
            };
            Assert.That(actual, Is.EqualTo(value), $"Footer {key}");
        }
    }

    [Then("the footer email links to {string}")]
    public async Task ThenTheFooterEmailLinksTo(string href) =>
        Assert.That(await new Footer(_state.Page).EmailLinkAsync(), Is.EqualTo(href), "Footer e-mail link");

    [Then("the demo account shown is {string} with password {string}")]
    public async Task ThenTheDemoAccountShownIsWithPassword(string username, string password)
    {
        var login = _state.RequireLogin();
        Assert.That(await login.DemoUsernameAsync(), Is.EqualTo(username), "Demo username");
        Assert.That(await login.DemoPasswordAsync(), Is.EqualTo(password), "Demo password");
    }

    [Then("the demo account fields are read-only")]
    public async Task ThenTheDemoAccountFieldsAreReadOnly() =>
        Assert.That(await _state.RequireLogin().AreDemoFieldsReadOnlyAsync(), Is.True, "Demo account fields read-only");

    /// <summary>Same keys as the defaults table: facility, readmission, program, comment.</summary>
    [Then("the appointment form still shows:")]
    public async Task ThenTheAppointmentFormStillShows(DataTable table)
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

    [Then("a date picker is shown")]
    public async Task ThenADatePickerIsShown() => Assert.That(await _state.RequireAppointment().IsDatePickerShownAsync(), Is.True, "Date picker is shown");

    [Then("the confirmation notice is {string}")]
    public async Task ThenTheConfirmationNoticeIs(string notice) =>
        Assert.That(await new ConfirmationPage(_state.Page).NoticeAsync(), Is.EqualTo(notice), "Confirmation notice");
}
