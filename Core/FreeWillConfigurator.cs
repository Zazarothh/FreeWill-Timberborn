using Bindito.Core;
using FreeWill.Services;

namespace FreeWill.Core
{
    [Context("Game")]
    public class FreeWillGameConfigurator : IConfigurator
    {
        public void Configure(IContainerDefinition containerDefinition)
        {
            containerDefinition.Bind<FreeWillSettings>().AsSingleton();
            containerDefinition.Bind<FreeWillDecisionService>().AsSingleton();
        }
    }

    [Context("MainMenu")]
    public class FreeWillMainMenuConfigurator : IConfigurator
    {
        public void Configure(IContainerDefinition containerDefinition)
        {
            containerDefinition.Bind<FreeWillSettings>().AsSingleton();
        }
    }
}
