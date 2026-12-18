@content
Feature: Site content and form behaviour
  As a visitor or patient
  I want the pages to show the clinic's details and the forms to behave predictably
  So that I can trust the site before and after I log in

  Scenario: The home page shows the clinic's name and tagline
    Given I open CURA Healthcare
    Then the page title is "CURA Healthcare Service"
    And the hero shows the heading "CURA Healthcare Service" and the tagline "We Care About Your Health"

  Scenario: The footer shows the clinic's contact details
    Given I open CURA Healthcare
    Then the footer shows:
      | name    | CURA Healthcare Service                               |
      | address | Atlanta 550 Pharr Road NE Suite 525 Atlanta, GA 30305 |
      | phone   | (678) 813-1KMS                                        |
      | email   | info@katalon.com                                      |
    And the footer email links to "mailto:info@katalon.com"

  Scenario: The login page shows the demo account in read-only fields
    Given I open CURA Healthcare
    When I click Make Appointment
    Then the demo account shown is "John Doe" with password "ThisIsNotAPassword"
    And the demo account fields are read-only

  Scenario: Logging in with blank credentials shows the error
    Given I open CURA Healthcare
    And I click Make Appointment
    When I log in as "" with password ""
    Then I see the login error "Login failed! Please ensure the username and password are valid."
    And I am on the login page

  Scenario: A failed submit keeps the chosen facility, program and comment
    Given I am logged in with the demo account
    When I book an appointment with:
      | facility    | Seoul CURA Healthcare Center |
      | readmission | Yes                          |
      | program     | None                         |
      | comment     | Date left blank              |
    Then I stay on the appointment form
    And the appointment form still shows:
      | facility    | Seoul CURA Healthcare Center |
      | readmission | Yes                          |
      | program     | None                         |
      | comment     | Date left blank              |

  Scenario: Focusing the visit date opens a date picker
    Given I am logged in with the demo account
    When I focus the visit date field
    Then a date picker is shown

  Scenario: The confirmation explains that the appointment has been booked
    Given I am logged in with the demo account
    When I book an appointment with:
      | visit date | 10/03/2027 |
    Then I see the appointment confirmation
    And the confirmation notice is "Please be informed that your appointment has been booked as following:"
