using AutomationFramework_CSharpDotNetCoreNUnitBDD.Context;
using AutomationFramework_CSharpDotNetCoreNUnitBDD.Factory;
using AutomationFramework_CSharpDotNetCoreNUnitBDD.Pages;
using AutomationFramework_CSharpDotNetCoreNUnitBDD.Utilities;
using Reqnroll;


namespace AutomationFramework_CSharpDotNetCoreNUnitBDD.StepDefinitions
{
    [Binding]
    public class FrameworkValidationSteps
    {

        private readonly ApplicationPage applicationPage;
        private readonly FrameworkContext frameworkContext;
        private readonly PageObjectManager pageObjectManager;

public FrameworkValidationSteps(ScenarioContext scenarioContext)
{
    frameworkContext = new FrameworkContext(scenarioContext);

    pageObjectManager = new PageObjectManager();
    applicationPage = pageObjectManager.GetApplicationPage();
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
