using AutomationFramework_CSharpDotNetCoreNUnitBDD.Pages;
using AutomationFramework_CSharpDotNetCoreNUnitBDD.Utilities;
using AutomationFramework_CSharpDotNetCoreNUnitBDD.Context;
using Reqnroll;


namespace AutomationFramework_CSharpDotNetCoreNUnitBDD.StepDefinitions
{
    [Binding]
    public class FrameworkValidationSteps
    {

        private readonly ApplicationPage applicationPage = new ApplicationPage();
        private readonly FrameworkContext frameworkContext;

        public FrameworkValidationSteps(ScenarioContext scenarioContext)
        {
            frameworkContext = new FrameworkContext(scenarioContext);
        }

        [Given("application is launched")]
        public void GivenApplicationIsLaunched()
        {
            applicationPage.LaunchApplication();
            string title = applicationPage.GetPageTitle();
            frameworkContext.ScenarioContextManager.Set(ContextKeys.PageTitle,title);
        }

        [Then("application title should be displayed")]
        public void ThenApplicationTitleShouldBeDisplayed()
        {
            string title = frameworkContext.ScenarioContextManager.Get<string>(ContextKeys.PageTitle);
            Assert.That(title, Is.Not.Empty);
            ReportTestManager.GetTest().Info("Title: " + title);
        }
    }
}
