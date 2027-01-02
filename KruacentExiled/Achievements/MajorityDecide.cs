using KE.Utils.API.Interfaces;
using KruacentExiled.Misc.Events.EventsArgs.VoteStartEventArgs;
using KruacentExiled.Misc.Features.VoteStart;
using ServerAchievementFramework.API.Feature;

namespace KruacentExiled.Achievements
{
    public class MajorityDecide  : Achievement, IUsingEvents
    {
        public override string Name => "Majority decide";
        public override string Description => "Be the first to vote in the lobby before a game start";
        public override bool IsHidden => true;

        public void SubscribeEvents()
        {
            VoteStart.VoteEndedEvent += OnVoteEnded;
        }

        public void UnsubscribeEvents()
        {
            VoteStart.VoteEndedEvent -= OnVoteEnded;
        }

        private void OnVoteEnded(VoteEndedEventArgs ev)
        {
            if (!ev.MinimumReached) return;
            if (ev.Voters.Count == 0) return;

            GiveAchievement(ev.Voters[0]);
        }
    }
}
