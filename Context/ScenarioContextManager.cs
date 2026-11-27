using Reqnroll;

namespace AutomationFramework_CSharpDotNetCoreNUnitBDD.Context;

public class ScenarioContextManager
{
    private readonly ScenarioContext scenarioContext;

    public ScenarioContextManager(ScenarioContext scenarioContext)
    {
        this.scenarioContext = scenarioContext;
    }

    public void Set<T>(string key, T value)
    {
        scenarioContext[key] = value!;
    }

    public T Get<T>(string key)
    {
        return scenarioContext.Get<T>(key);
    }
}