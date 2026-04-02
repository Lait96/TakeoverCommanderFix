using TaleWorlds.MountAndBlade;

namespace TakeoverCommanderFix
{
    public class SubModule : MBSubModuleBase
    {
        public override void OnMissionBehaviorInitialize(Mission mission)
        {
            base.OnMissionBehaviorInitialize(mission);

            if (mission == null)
                return;

            mission.AddMissionBehavior(new TakeoverCommanderBehavior());
        }
    }
}