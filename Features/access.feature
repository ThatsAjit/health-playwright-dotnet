@access
Feature: Access control and page furniture
  As the clinic
  I want patient pages closed to visitors and the menu and footer to work everywhere
  So that records stay private and the site is easy to move around

  Scenario Outline: A visitor who opens a patient page directly is sent to the home page
    Given I open CURA Healthcare
    When I open the page "<page>" directly
    Then I am on the home page

    Examples:
      | page            |
      | history.php     |
      | appointment.php |

  Scenario: After logging out the history page is closed again
    Given I am logged in with the demo account
    When I choose "Logout" from the menu
    And I open the page "history.php" directly
    Then I am on the home page

  Scenario: The menu opens with the toggle and closes with its close button
    Given I open CURA Healthcare
    When I open the side menu
    Then the side menu is open
    When I close the side menu
    Then the side menu is closed

  Scenario: The footer shows three social icons
    Given I open CURA Healthcare
    Then the footer social icons are:
      | facebook |
      | twitter  |
      | dribbble |

  Scenario: The footer copyright names the clinic and a year
    Given I open CURA Healthcare
    Then the footer copyright is "Copyright © CURA Healthcare Service" followed by a year

  Scenario Outline: Each healthcare program is carried to the confirmation
    Given I am logged in with the demo account
    When I book an appointment with:
      | program    | <program>  |
      | visit date | 15/03/2027 |
    Then I see the appointment confirmation
    And the confirmation shows:
      | program    | <program>  |
      | visit date | 15/03/2027 |

    Examples:
      | program  |
      | Medicare |
      | Medicaid |
      | None     |

  Scenario: Hospital readmission that is ticked and then unticked is not applied
    Given I am logged in with the demo account
    When I tick hospital readmission and untick it again
    And I book an appointment with:
      | visit date | 16/03/2027 |
    Then I see the appointment confirmation
    And the confirmation shows:
      | readmission | No |
