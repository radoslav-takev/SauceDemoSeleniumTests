using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SauceDemoTests.Config;
using SauceDemoTests.Utils;

//Implements the Page Object Model

namespace SauceDemoTests.Pages
{
    public class LoginPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        public LoginPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, AppConfig.DefaultWait);
        }

        //Xpath locators
        private IWebElement Username => driver.FindElement(LoginPageLocators.Username);
        private IWebElement Password => driver.FindElement(LoginPageLocators.Password);
        private IWebElement LoginButton => driver.FindElement(LoginPageLocators.LoginButton);
        private IWebElement ErrorMessage => driver.FindElement(LoginPageLocators.ErrorMessage);


        //Actions
        public void NavigateTo()
        {
            driver.Navigate().GoToUrl(AppConfig.BaseUrl);
        }

        public void Login(string username,string password)
        {
            Username.Clear(); // Simple Clear() method may cause error if there is a default value
            Username.SendKeys(username);
            Password.Clear(); // Simple Clear() method may cause error if there is a default value
            Password.SendKeys(password);
            LoginButton.Click();
        }

        public void ClearFields()
        {
            Username.ClearReactInput();
            Password.ClearReactInput();
        }

        public string GetErrorMessage()
        {
            return ErrorMessage.Text;
        }
        public string GetPageTitle()
        {
            return driver.Title;
        }
    }
}
