using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NLog;
using OpenQA.Selenium;
using SauceDemoTests.Config;
using SauceDemoTests.Drivers;
using SauceDemoTests.Pages;
using SauceDemoTests.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SauceDemoTests.Tests
{
    [TestClass]
    public class LoginTests
    {
        private IWebDriver driver;
        private LoginPage loginPage;
        private static readonly Logger logger = LogManager.GetCurrentClassLogger();

        [TestInitialize]
        public void Setup()
        {
            driver = DriverFactory.CreateDriver("edge");
            loginPage = new LoginPage(driver);
            loginPage.NavigateTo();
        }
        [TestCleanup]
        public void TearDown()
        {
            driver.Quit();
        }

        //Test Username field to show required field
        [TestMethod]
        public void UC1_LoginForm_EmptyCredentials_ShouldShowUsernameRequired()
        {
            logger.Info("Running UC-1: Empty Credentials Test");

            loginPage.Login("RadoUser", "RadoPass");
            loginPage.ClearFields();
            driver.FindElement(LoginPageLocators.LoginButton).Click();

            string error = loginPage.GetErrorMessage();
            error.Should().Contain("Username is required");
        }

        //Test Passowrd field to show required field
        [TestMethod]
        public void UC2_LoginForm_EmptyPassword_ShouldShowPasswordRequired()
        {
            logger.Info("Running UC-2: Missing Password Test");

            driver.FindElement(LoginPageLocators.Username).SendKeys("rado_user");
            driver.FindElement(LoginPageLocators.Password).SendKeys("testpass");
            driver.FindElement(LoginPageLocators.Password).ClearReactInput();
            driver.FindElement(LoginPageLocators.LoginButton).Click();

            string error = loginPage.GetErrorMessage();
            error.Should().Contain("Password is required");
        }

        [DataTestMethod]
        [DataRow(AppConfig.DefaultUsername)]
        [DataRow(AppConfig.ProblemUsername)]
        [DataRow(AppConfig.PerformanceGlUsername)]
        public void UC3_ValidLogin_ShouldNavigateToSwagLabs(string username)
        {
            logger.Info($"Running UC-3: Valid Login Test for user: {username}");

            loginPage.Login(username, "secret_sauce");
            string title = loginPage.GetPageTitle();

            title.Should().Be("Swag Labs");
        }
    }
}
