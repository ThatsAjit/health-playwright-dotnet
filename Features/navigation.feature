@navigation
Feature: Menu navigation and profile
  As a patient
  I want the side menu to take me around the site
  So that I can reach my history, my profile and the appointment form

  Scenario: A logged-in patient sees Home, History, Profile and Logout in the menu
    Given I am logged in with the demo account
    Then the menu lists exactly:
      | Home    |
      | History |
      | Profile |
      | Logout  |

  Scenario: A visitor sees only Home and Login in the menu
    Given I open CURA Healthcare
    Then the menu lists exactly:
      | Home  |
      | Login |
    And the menu does not offer "History"

  Scenario: The profile page is still under construction
    Given I am logged in with the demo account
    When I choose "Profile" from the menu
    Then I am on the profile page
    And the profile page says "Under construction."

  Scenario: Going Home from the menu keeps the session, so Make Appointment shows the form instead of the login
    Given I am logged in with the demo account
    When I choose "Home" from the menu
    And I click Make Appointment
    Then the appointment form is shown
    And the menu offers "Logout"

  Scenario: A fresh appointment form has the default values
    Given I am logged in with the demo account
    Then the appointment form has the defaults:
      | facility    | Tokyo CURA Healthcare Center |
      | readmission | No                           |
      | program     | Medicare                     |
      | comment     |                              |
