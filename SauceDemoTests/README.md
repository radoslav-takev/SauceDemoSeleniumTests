# SauceDemo Login Automation Tests

## Project Description
This MSTest-based Selenium project automates testing of the SauceDemo login form.

### Test Cases
#### UC-1: Empty Credentials
1. Enter username and password.
2. Clear both of them.
3. Click "Login".
4. Validate error: "Username is required" 

#### UC-2: Missing Password
1. Enter username and password.
2. Clear password.
3. Click "Login".
4. Validate error: **"Password is required"**

#### UC-3: Valid Login
1. Enter valid credentials (`standard_user`, `secret_sauce`).
2. Validate title: **"Swag Labs"**

### Technologies
- Selenium WebDriver
- MSTest
- FluentAssertions
- NLog
- Parallel Execution
- Page Object Model (POM)
- Factory Method (DriverFactory)
- Data Provider Pattern (DataRow)

### Browsers
- Chrome
- Edge

### Important
- The default Clear method does not really clear the text from password and username fields.
- The page uses React, which stores field values in internal state.When Selenium calls .Clear(), 
  it clears the field in the DOM, but React’s virtual DOM still holds the old state.As soon as you
  interact with another element (like the Login button), React re-renders the input and restores 
  the old password from its internal memory