using Exiled.Events.EventArgs.Player;
using KruacentExiled.Audio;
using System.Collections.Generic;
using UnityEngine;

namespace KruacentExiled.Map.Others.LobbyRoom
{
    internal static class LobbyMusic
    {
        private const string LobbySong = "ajoura";
        private const float MaxDistance = 30f;
        private const float Volume = 10f;

        private static readonly List<Vector3> _speakers = new List<Vector3>();
        private static readonly List<AudioClipPlayback> _clips = new List<AudioClipPlayback>();
        private static bool _paused;

        public static void AddSpeaker(Vector3 position)
        {
            _speakers.Add(position);
        }

        public static void Start()
        {
            _paused = true;
            Exiled.Events.Handlers.Player.Verified += OnVerified;
        }

        public static void Stop()
        {
            Exiled.Events.Handlers.Player.Verified -= OnVerified;

            foreach (AudioClipPlayback clip in _clips)
            {
                clip.Loop = false;
                clip.IsPaused = false;
                clip.ReadPosition = clip.Samples.Length;
            }

            _clips.Clear();
            _speakers.Clear();
        }

        public static void Pause()
        {
            _paused = !_paused;

            foreach (AudioClipPlayback clip in _clips)
            {
                clip.IsPaused = _paused;
            }
        }

        private static void OnVerified(VerifiedEventArgs ev)
        {
            foreach (Vector3 position in _speakers)
            {
                AudioClipPlayback clip = AudioHandler.Instance.Play(ev.Player, SoundType.Music, LobbySong, position, MaxDistance);
                _clips.Add(clip);

                clip.Loop = true;
                clip.ReadPosition = _clips[0].ReadPosition;
                clip.IsPaused = _paused;
            }
        }
    }
}
