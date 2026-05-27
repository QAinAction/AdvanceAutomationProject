using AdvanceAutomationProject.Utilities;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using Reqnroll.BoDi;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Assert = NUnit.Framework.Assert;
using Is = NUnit.Framework.Is;

namespace AdvanceAutomationProject.Pages
{
    public class EducationPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;
        private readonly Helpers helpers;
       
        public readonly By ProfileName = By.XPath("//*[@id=\"account-profile-section\"]/div/div[1]/div[2]/div/span");
      
        public IWebDriver Driver => _driver;






        // Initializes a new instance of the LanguagePage class with a WebDriver instance.
        // Sets up a 10-second wait ti
        public EducationPage(IWebDriver driver) // Inject IWebDriver directly
        {
            _driver = driver;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(30)); // Increased to 30-second timeout
            helpers = new Helpers(driver);
        }


        public string ProfileNameText()
        {
            return _driver.FindElement(ProfileName).Text;
        }

       
      
      
    }
}