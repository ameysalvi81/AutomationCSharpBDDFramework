using Reqnroll;

namespace AutomationFramework_CSharpDotNetCoreNUnitBDD.Context;

public class FrameworkContext
{
    public ScenarioContextManager ScenarioContextManager { get; }

    public FrameworkContext(ScenarioContext scenarioContext)
    {
        ScenarioContextManager = new ScenarioContextManager(scenarioContext);
    }
}