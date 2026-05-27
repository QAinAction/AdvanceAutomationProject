using AdvanceAutomationProject.Pages;
using AdvanceAutomationProject.Utilities;
using NUnit.Framework;
using OpenQA.Selenium;



namespace AdvanceAutomationProject.StepDefinition
{
    [Binding]
    public class ProfileStepDefinitions
    {
        private readonly IWebDriver driver;
        private readonly BaseClass baseClass;
        private readonly LoginPage loginPage;
        private readonly EducationPage educationPage;

        private readonly Helpers helpers;

        public ProfileStepDefinitions(IWebDriver driver)
        {
            this.driver = driver;

            // Initialize Selenium page object
            this.baseClass = new BaseClass(driver);
           loginPage = new LoginPage(driver);
           educationPage = new EducationPage(driver);
            // Initialize helper  object
            helpers = new Helpers(driver);
        }
        public string testData(string key)
        {
            return helpers.GetJsonValue(key);
        }

        [Given("the Mars Project url is opened")]
        public void GivenTheMarsProjectUrlIsOpened()
        {
            driver.Navigate().GoToUrl("http://localhost:5003/Home");
        }

        [When("the user logs in with valid credentials {string} and {string}")]
        public void WhenTheUserLogsInWithValidCredentialsAnd(string emailAddress, string password)
        {
            loginPage.Login(helpers.GetJsonValue("loginCredentials." + emailAddress), helpers.GetJsonValue("loginCredentials." + password));
        }

        [Then("the user should be redirected to the Profile page")]
        public void ThenTheUserShouldBeRedirectedToTheProfilePage()
        {
            Thread.Sleep(3000);
            string currentUrl = driver.Url;
            Assert.That(currentUrl, Is.EqualTo("http://localhost:5003/Account/Profile"));
        }

        [Then("the text {string} should be displayed.")]
        public void ThenTheTextShouldBeDisplayed(string ExpectedprofileName)
        {
            helpers.WaitForElement(educationPage.ProfileName);
            string profilenametext = educationPage.ProfileNameText();
            Assert.That(profilenametext, Is.EqualTo(testData("loginCredentials." + ExpectedprofileName)));
        }

        [When("the user logs in with invalid credentials {string} and {string}")]
        public void WhenTheUserLogsInWithInvalidCredentialsAnd(string username, string password)
        {
            loginPage.Login(testData("loginCredentials."+username), testData("loginCredentials."+password));
        }

        [Then("the user should not be redirected to the Profile Page")]
        public void ThenTheUserShouldNotBeRedirectedToTheProfilePage()
        {
            string currentUrl = driver.Url;
            Assert.That(currentUrl, Is.EqualTo("http://localhost:5003/Home"));
        }

       
     
    }
}
