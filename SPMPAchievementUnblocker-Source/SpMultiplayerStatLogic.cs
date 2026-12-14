using System.Collections.Generic;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace SPMPAchievementUnblocker
{
    /// <summary>
    /// Single player port of TaleWorlds.MountAndBlade.MultiplayerAchievementComponent.
    /// The game only creates that component in multiplayer missions, so in a campaign these
    /// stats are never counted. The conditions below are copied from its IL, with the numeric
    /// values replaced by the enum names from TaleWorlds.Core.dll (v1.4.8).
    /// A new instance is created per mission, so the "single round" counters reset per battle.
    /// </summary>
    public class SpMultiplayerStatLogic : MissionLogic
    {
        private const float BoulderWindowSeconds = 4f;        // OnMissionTick purge threshold in the game's code
        private const float ChainAttackWindowSeconds = 0.75f; // Agent.IsReleasingChainAttackInMultiplayer
        private const int ActionChannel = 1;                  // channel the game reads the action stage from

        // Per-mission state
        private readonly Queue<float> _boulderKillTimes = new Queue<float>();
        private float _lastQuickReadyTime = -100f;
        private bool _hasStolenMount;
        private int _killsWithStolenHorse;

        // "Jack of all trades": one of each kill type in a single round (here: a single mission)
        private int _roundMeleeOnFoot, _roundMeleeMounted, _roundRangedOnFoot, _roundRangedMounted, _roundCouchedLance;

        public override void OnMissionTick(float dt)
        {
            float now = Mission.CurrentTime;

            while (_boulderKillTimes.Count > 0 && now - _boulderKillTimes.Peek() >= BoulderWindowSeconds)
                _boulderKillTimes.Dequeue();

            // Replacement for Agent._lastMultiplayerQuickReadyDetectedTime, which the game only
            // updates when GameNetwork.IsMultiplayer is true.
            var main = Agent.Main;
            if (main != null && main.IsActive()
                && main.GetCurrentActionStage(ActionChannel) == Agent.ActionStage.AttackQuickReady)
            {
                _lastQuickReadyTime = now;
            }
        }

        private bool IsReleasingChainAttack(Agent agent) =>
            Mission.CurrentTime - _lastQuickReadyTime < ChainAttackWindowSeconds
            && agent.GetCurrentActionStage(ActionChannel) == Agent.ActionStage.AttackRelease;

        public override void OnAgentMount(Agent agent)
        {
            if (agent.IsMine && agent.SpawnEquipment.Horse.IsEmpty)
            {
                _hasStolenMount = true;
                _killsWithStolenHorse = 0;
            }
        }

        public override void OnAgentDismount(Agent agent)
        {
            if (agent.IsMine) ResetStolenHorse();
        }

        public override void OnAgentBuild(Agent agent, Banner banner)
        {
            if (agent.IsMine) ResetStolenHorse();
        }

        private void ResetStolenHorse()
        {
            _hasStolenMount = false;
            _killsWithStolenHorse = 0;
        }

        public override void OnAgentRemoved(Agent affectedAgent, Agent affectorAgent,
            AgentState agentState, KillingBlow blow)
        {
            if (affectedAgent == null || affectedAgent.IsMount) return;

            // In the campaign a blunt hit (a charge, a mace, a fist) usually leaves the victim
            // Unconscious (knocked out) instead of Killed. Multiplayer has no such state, so the
            // game's own rule only looks for Killed. Here a knock-out counts as a kill.
            bool isDefeat = agentState == AgentState.Killed || agentState == AgentState.Unconscious;

            if (affectorAgent != null && affectorAgent.IsMine)
                Log.Write($"[removal] state={agentState} weaponClass={(WeaponClass)blow.WeaponClass} " +
                          $"attack={(AgentAttackType)blow.AttackType} missile={blow.IsMissile} " +
                          $"mounted={affectorAgent.HasMount} counted={isDefeat}");

            if (isDefeat
                && affectorAgent != null
                && affectorAgent != affectedAgent
                && !affectedAgent.IsFriendOf(affectorAgent))
            {
                if (affectorAgent.IsMine)
                    HandlePlayerKill(affectorAgent, blow);

                // "Butcher of Calradia": the game's multiplayer Captain rule counts kills by the
                // player and by the bots the player owns. Single player equivalent: your character
                // and the troops of your own party (not allied parties, not the rest of your army).
                if (IsPlayerOrPlayerPartyTroop(affectorAgent))
                    StatSink.Add("KillCountCaptain", 1, quiet: true);
            }

            if (affectedAgent.IsMine) ResetStolenHorse();
        }

        private static bool IsPlayerOrPlayerPartyTroop(Agent agent)
        {
            if (agent.IsMine) return true;

            // Every campaign agent origin returns the troop's own PartyBase as its battle combatant.
            var mainParty = PartyBase.MainParty;
            return mainParty != null && ReferenceEquals(agent.Origin?.BattleCombatant, mainParty);
        }

        private void HandlePlayerKill(Agent player, KillingBlow blow)
        {
            var weaponClass = (WeaponClass)blow.WeaponClass;
            bool isMelee = weaponClass >= WeaponClass.Dagger && weaponClass <= WeaponClass.LowGripPolearm;
            bool isMissile = blow.IsMissile;

            // Siege boulders (mangonel and ballista shots): count kills, and kills within a 4 second window
            if (weaponClass == WeaponClass.Boulder || weaponClass == WeaponClass.BallistaBoulder)
            {
                _boulderKillTimes.Enqueue(Mission.CurrentTime);
                if (_boulderKillTimes.Count > 1)
                    StatSink.Max("MaxMultiKillsWithSingleMangonelShot", _boulderKillTimes.Count);
                StatSink.Add("KillsWithBoulder", 1);
            }

            // A kick that ends in a fall
            if ((AgentAttackType)blow.AttackType == AgentAttackType.Kick
                && (Agent.KillInfo)blow.OverrideKillInfo == Agent.KillInfo.Gravity)
            {
                StatSink.Max("PushedSomeoneOffLedge", 1);
            }

            if (isMissile && blow.IsHeadShot())
                StatSink.Add("KillsWithRangedHeadshots", 1);

            if (IsReleasingChainAttack(player))
                StatSink.Add("KillsWithChainAttack", 1);

            if (player.HasMount)
            {
                if (player.IsDoingPassiveAttack)
                {
                    _roundCouchedLance++;
                    StatSink.Add("KillsWithCouchedLance", 1);
                }

                if (isMissile)
                {
                    _roundRangedMounted++;
                    StatSink.Add("KillsWithRangedMounted", 1);
                }

                if (isMelee) _roundMeleeMounted++;

                // The game's rule: a mounted kill that is neither a melee weapon class nor a missile
                if (!isMelee && !isMissile)
                    StatSink.Add("KillsWithHorseCharge", 1);

                if (_hasStolenMount)
                {
                    _killsWithStolenHorse++;
                    StatSink.Max("KillsWithStolenHorse", _killsWithStolenHorse);
                }
            }
            else
            {
                if (isMissile) _roundRangedOnFoot++;
                if (isMelee) _roundMeleeOnFoot++;
            }

            // The game only checks this in Skirmish mode; here every mission counts as one round.
            if (_roundMeleeOnFoot > 0 && _roundMeleeMounted > 0 && _roundRangedOnFoot > 0
                && _roundRangedMounted > 0 && _roundCouchedLance > 0)
            {
                StatSink.Max("SatisfiedJackOfAllTrades", 1);
            }
        }
    }
}
