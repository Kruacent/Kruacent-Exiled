using DisplayKit.Elements;
using DisplayKit.Enums;
using Exiled.API.Features;
using Exiled.API.Features.Pools;
using Exiled.Events.EventArgs.Player;
using Exiled.Events.Features;
using KE.Utils.API.Displays.DisplayMeow;
using KE.Utils.API.Displays.DisplayMeow.Placements;
using KruacentExiled.CustomRoles.API.HintPositions;
using KruacentExiled.Misc.Events.EventsArgs.VoteStartEventArgs;
using LabApi.Features.Extensions.DisplayKit;
using MEC;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UIElements;

namespace KruacentExiled.Misc.Features.VoteStart
{
    internal class VoteStart : MiscFeature
    {
        public const string CancelVoteTranslation = "CancelVote";
        //public static Dictionary<string, Dictionary<string, string>> LangToKeyToTranslation { get; } = new()
        //{
        //    ["en"] =
        //    {
        //        [CancelVoteTranslation] = "<size=14>.rv in the console to cancel your vote</size>."
        //    },
        //    ["fr"] =
        //    {
        //        [CancelVoteTranslation] = "<size=14>.rv dans la console client pour annuler le vote</size>."
        //    }
        //};

        public static HintPosition HintPosition = new VotePosition();

        private readonly List<int> Voted;
        private bool voteCasted = false;

        private StringBuilder sb;

        public int MinimumVote { get; set; } = MainPlugin.Configs.MinPlayerVote;

        private DisplayVoteElement display = new DisplayVoteElement();

        internal VoteStart() : base()
        {
            Voted = ListPool<int>.Pool.Get();
            sb = StringBuilderPool.Pool.Get();
        }

        ~VoteStart()
        {
            ListPool<int>.Pool.Return(Voted);
            StringBuilderPool.Pool.Return(sb);
        }

        #region Events
        public static Event<VotedEventArgs> VoteEvent { get; set; } = new Event<VotedEventArgs>();
        public static void OnVoted(VotedEventArgs ev)
        {
            VoteEvent?.InvokeSafely(ev);
        }

        public static Event<RemoveVoteEventArgs> RemoveVoteEvent { get; set; } = new Event<RemoveVoteEventArgs>();
        public static void OnRemoveVote(RemoveVoteEventArgs ev)
        {
            RemoveVoteEvent?.InvokeSafely(ev);
        }

        public static Event<VoteEndedEventArgs> VoteEndedEvent { get; set; } = new Event<VoteEndedEventArgs>();
        public static void OnVoteEnded(VoteEndedEventArgs ev)
        {
            VoteEndedEvent?.InvokeSafely(ev);
        }

        #endregion


        public bool EveryoneVoted => voteCasted;
        public int NumberVote => Voted.Count;

        public override void SubscribeEvents()
        {
            Exiled.Events.Handlers.Server.WaitingForPlayers += OnWaitingForPlayers;
            Exiled.Events.Handlers.Player.VoiceChatting += OnVoiceChatting;
            Exiled.Events.Handlers.Server.RoundStarted += OnRoundStarted;
            Exiled.Events.Handlers.Player.Left += OnLeft;
            Exiled.Events.Handlers.Player.Verified += OnVerified;
            base.SubscribeEvents();
        }


        public override void UnsubscribeEvents()
        {
            Exiled.Events.Handlers.Server.WaitingForPlayers -= OnWaitingForPlayers;
            Exiled.Events.Handlers.Player.VoiceChatting -= OnVoiceChatting;
            Exiled.Events.Handlers.Player.Verified -= OnVerified;
            Exiled.Events.Handlers.Server.RoundStarted -= OnRoundStarted;
            Exiled.Events.Handlers.Player.Left -= OnLeft;
            base.UnsubscribeEvents();
        }


        private void OnLeft(LeftEventArgs ev)
        {
            Player player = ev.Player;
            int playerId = ev.Player.Id;
            if (DidVote(playerId))
            {
                CancelVote(playerId);
            }
            display.RemoveCanvas(player);
        }


        public void RemoveAllVote()
        {
            Voted.Clear();
            Round.IsLobbyLocked = true;
            voteCasted = false;
        }

        /// <summary>
        /// Check if the minimum number of player voted
        /// </summary>
        /// <returns></returns>
        public bool CheckVote()
        {
            return Voted.Count >= MinimumVote;
        }

        public bool DidVote(int playerId)
        {
            return Voted.Contains(playerId);
        }

        public void CancelVote(int playerId)
        {
            if (!Voted.Contains(playerId))
            {
                throw new ArgumentOutOfRangeException($"Player ({playerId}) didn't vote");
            }


            int placement = Voted.IndexOf(playerId) + 1;
            Voted.Remove(playerId);
            OnRemoveVote(new RemoveVoteEventArgs(Player.Get(playerId), placement));
            display.Update();

            if (!CheckVote())
            {
                Round.IsLobbyLocked = true;
                voteCasted = false;
            }
            
        }


        public void AddVote(int playerId)
        {
            if (Voted.Contains(playerId))
            {
                throw new ArgumentException($"Player ({playerId}) already voted");
            }

            Voted.Add(playerId);
            if (CheckVote())
            {
                Round.IsLobbyLocked = false;
                voteCasted = true;
            }

            OnVoted(new VotedEventArgs(Player.Get(playerId), Voted.Count));
            display.Update();
        }



        private void OnVoiceChatting(VoiceChattingEventArgs ev)
        {
            if (EveryoneVoted) return;
            if (!Round.IsLobby) return;
            if (ev.Player is null)
            {
                return;
            }

            if (string.IsNullOrEmpty(ev.Player.AuthenticationToken))
            {
                return;
            }
            int playerId = ev.Player.Id;

            if (DidVote(playerId))
            {
                return;
            }

            AddVote(playerId);



        }
        private void OnWaitingForPlayers()
        {
            Init();
            Round.IsLobbyLocked = true;
        }

        private void Init()
        {
            Voted.Clear();
            voteCasted = false;
        }

        private void OnVerified(VerifiedEventArgs ev)
        {
            Player player = ev.Player;

            if(player == null)
            {
                return;
            }

            if (Round.IsLobby)
            {
                display.CreateCanvas(player);
            }
        }

        public string GetPlayers(Player player)
        {
            if (!Round.IsLobby) return " ";
            if (Voted == null) return " ";
            if (player == null) return " ";

            sb.Clear();

            sb.Append("Votes (");

            sb.Append(Voted.Count);
            sb.Append("/");
            sb.Append(MainPlugin.Configs.MinPlayerVote);

            sb.AppendLine(") : ");
            int playerId = player.Id;
            foreach (int otherId in Voted)
            {

                Player other = Player.Get(otherId);

                bool flag1 = other == player;


                if (flag1)
                {
                    sb.Append("<b>");
                }
                sb.Append(other.Nickname);
                if (flag1)
                {
                    sb.Append("</b>");
                }
                sb.Append(" ");
            }
            if (DidVote(playerId))
            {
                sb.AppendLine();

                sb.Append("<size=14>.rv dans la console client pour annuler le vote</size>.");
                //sb.Append(MainPlugin.GetTranslation(player,CancelVoteTranslation));
            }


            return sb.ToString();

        }
        private void OnRoundStarted()
        {
            List<Player> voters = new List<Player>();
            foreach (int playerId in Voted)
            {
                Player voter = Player.Get(playerId);
                if (voter != null)
                {
                    voters.Add(voter);
                }
            }

            OnVoteEnded(new VoteEndedEventArgs(voters, voteCasted));

            display.Dispose();
        }
    }
}
