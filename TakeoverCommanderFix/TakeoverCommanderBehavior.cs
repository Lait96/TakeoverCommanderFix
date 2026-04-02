using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace TakeoverCommanderFix
{
    public class TakeoverCommanderBehavior : MissionBehavior
    {
        public override MissionBehaviorType BehaviorType => MissionBehaviorType.Other;

        private bool _playerWasDown;

        public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent, AgentState agentState, KillingBlow blow)
        {
            base.OnAgentRemoved(affectedAgent, affectorAgent, agentState, blow);

            if (Mission == null || affectedAgent == null)
                return;

            if (affectedAgent == Mission.MainAgent)
            {
                _playerWasDown = true;
                InformationManager.DisplayMessage(new InformationMessage("Main agent removed"));
            }
        }

        public override void OnAgentControllerSetToPlayer(Agent agent)
        {
            base.OnAgentControllerSetToPlayer(agent);

            InformationManager.DisplayMessage(
                new InformationMessage($"OnAgentControllerSetToPlayer: {agent?.Name}")
            );

            if (!_playerWasDown)
                return;

            TryAssignCommandToAgent(agent);
        }

        protected override void OnAgentControllerChanged(Agent agent, AgentControllerType oldController)
        {
            base.OnAgentControllerChanged(agent, oldController);

            if (!_playerWasDown || agent == null)
                return;

            if (agent.Controller != AgentControllerType.Player)
                return;

            if (oldController == AgentControllerType.Player)
                return;

            TryAssignCommandToAgent(agent);
        }

        private void TryAssignCommandToAgent(Agent agent)
        {
            if (Mission == null || agent == null)
                return;

            Team playerTeam = Mission.PlayerTeam;
            if (playerTeam == null || !playerTeam.IsValid)
                return;

            if (agent.Team != playerTeam)
                return;

            OrderController playerOrderController = playerTeam.PlayerOrderController;
            if (playerOrderController == null)
                return;

            playerOrderController.Owner = agent;

            foreach (Formation formation in playerTeam.FormationsIncludingEmpty)
            {
                if (formation == null || formation.CountOfUnits <= 0)
                    continue;

                formation.PlayerOwner = agent;
                formation.SetControlledByAI(false, false);
            }

            playerOrderController.SelectAllFormations(false);

            InformationManager.DisplayMessage(
                new InformationMessage($"Commander assigned to: {agent.Name}")
            );
        }
    }
}