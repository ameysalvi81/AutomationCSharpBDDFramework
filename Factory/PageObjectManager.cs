using AutomationFramework_CSharpDotNetCoreNUnitBDD.Pages;

namespace AutomationFramework_CSharpDotNetCoreNUnitBDD.Factory;

public class PageObjectManager
{
    private ApplicationPage applicationPage;

    public ApplicationPage GetApplicationPage()
    {
        if (applicationPage == null)
        {
            applicationPage = new ApplicationPage();
        }

        return applicationPage;
    }
}