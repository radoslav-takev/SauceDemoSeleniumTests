using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SauceDemoTests.Utils
{
    public static class WebDriverExtensions
    {
        public static void ClearReactInput(this IWebElement element)
        {
            element.SendKeys(Keys.Control + "a");
            element.SendKeys(Keys.Backspace);
            // Optional: trigger React onChange event
            element.SendKeys(" ");
            element.SendKeys(Keys.Backspace);
        }
    }
}
