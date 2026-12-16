using CuraTests.Pages;
using CuraTests.Support;
using NUnit.Framework;
using Reqnroll;

namespace CuraTests.Steps;

[Binding]
public sealed class LoginSteps
{
    private readonly ScenarioState _state;

    public LoginSteps(ScenarioState state)
    {
        _state = state;
    }

    [Given("I open CURA Healthcare")]
    public async Task GivenIOpenCuraHealthcare()
    {
        _state.Home = await new HomePage(_state.Page).OpenAsync();
    }

    /// <summary>Logged out: lands on the login page. Logged in: opens the appointment form straight away.</summary>
    [Given("I click Make Appointment")]
    [When("I click Make Appointment")]
    public async Task WhenIClickMakeAppointment()
    {
        await _state.RequireHome().ClickMakeAppointmentAsync();
        var login = new LoginPage(_state.Page);
        var appointment = new AppointmentPage(_state.Page);
        await Task.WhenAny(login.Username.WaitForAsync(), appointment.Facility.WaitForAsync());
        if (await login.IsDisplayedAsync())
        {
            _state.Login = login;
        }
        else
        {
            _state.Appointment = appointment;
        }
    }

    [When("I log in with the demo account")]
    public async Task WhenILogInWithTheDemoAccount()
    {
        _state.Appointment = await _state.RequireLogin().LoginExpectingSuccessAsync(TestConfig.DemoUsername, TestConfig.DemoPassword);
    }

    [When("I log in as {string} with password {string}")]
    public Task WhenILogInAsWithPassword(string username, string password) =>
        _state.RequireLogin().LoginAsync(username, password);

    [Given("I am logged in with the demo account")]
    public async Task GivenIAmLoggedInWithTheDemoAccount()
    {
        await GivenIOpenCuraHealthcare();
        await _state.RequireHome().ClickMakeAppointmentAsync();
        _state.Login = await new LoginPage(_state.Page).WaitForLoadAsync();
        await WhenILogInWithTheDemoAccount();
    }

    [Given("I choose {string} from the menu")]
    [When("I choose {string} from the menu")]
    public async Task WhenIChooseFromTheMenu(string link)
    {
        await (await new SideMenu(_state.Page).OpenAsync()).ChooseAsync(link);
        switch (link)
        {
            case "History":
                _state.History = await new HistoryPage(_state.Page).WaitForLoadAsync();
                break;
            case "Logout":
            case "Home":
                _state.Home = await new HomePage(_state.Page).WaitForLoadAsync();
                break;
            case "Login":
                _state.Login = await new LoginPage(_state.Page).WaitForLoadAsync();
                break;
            case "Profile":
                await new ProfilePage(_state.Page).WaitForLoadAsync();
                break;
            default:
                throw new ArgumentException($"Unknown menu link: {link}");
        }
    }

    [Then("I am on the login page")]
    public async Task ThenIAmOnTheLoginPage()
    {
        var login = await new LoginPage(_state.Page).WaitForLoadAsync();
        Assert.That(await login.IsDisplayedAsync(), Is.True, "Login form is shown");
        Assert.That(_state.Page.Url, Does.Contain("profile.php#login"));
    }

    [Then("I see the login hint {string}")]
    public async Task ThenISeeTheLoginHint(string hint)
    {
        Assert.That(await _state.RequireLogin().HintAsync(), Is.EqualTo(hint), "Login hint");
    }

    [Then("I see the login error {string}")]
    public async Task ThenISeeTheLoginError(string error)
    {
        Assert.That(await _state.RequireLogin().ErrorMessageAsync(), Is.EqualTo(error), "Login error");
    }

    [Then("I am on the appointment form")]
    public async Task ThenIAmOnTheAppointmentForm()
    {
        Assert.That(await _state.RequireAppointment().IsDisplayedAsync(), Is.True, "Appointment form is shown");
        Assert.That(_state.Page.Url, Does.EndWith("#appointment"));
    }

    [Then("I am on the home page")]
    public async Task ThenIAmOnTheHomePage()
    {
        var home = await new HomePage(_state.Page).WaitForLoadAsync();
        Assert.That(await home.IsDisplayedAsync(), Is.True, "Make Appointment button is shown");
    }

    [Then("the menu offers {string}")]
    public async Task ThenTheMenuOffers(string link)
    {
        Assert.That(await (await new SideMenu(_state.Page).OpenAsync()).LinksAsync(), Does.Contain(link));
    }
}
