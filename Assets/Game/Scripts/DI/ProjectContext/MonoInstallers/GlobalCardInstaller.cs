using Game.Scripts.CardContext.Registry;
using Zenject;

namespace Game.Scripts.DI.ProjectContext.MonoInstallers
{
    public class GlobalCardInstaller : MonoInstaller
    {
        public override void InstallBindings()
        {
            Container
                .Bind<ITrajectoryRegistry>()
                .To<TrajectoryRegistry>()
                .AsSingle();
        }
    }
}