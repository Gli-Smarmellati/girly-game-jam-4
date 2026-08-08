using System.Collections.Generic;
using FMOD.Studio;
using FMODUnity;
using Izinspector.Runtime.Types;
using JetBrains.Annotations;
using UnityEngine;

namespace Runtime.Audio
{
    [PublicAPI]
    public enum MusicState
    {
        Loading,
        Menu,
        Gameplay
    }
    
    [System.Serializable]
    public class MusicTrack
    {
        [field: SerializeField] public EventReference EventReference { get; private set; }
        [field: SerializeField] public MusicState MusicStatement { get; private set; }

        [System.NonSerialized] public EventInstance MusicInstance;
    }

    public class MusicManager : SingletonBehaviour<MusicManager>
    {
        #region Public Variables
        [Header("Music Tracks")]
        [SerializeField] private List<MusicTrack> m_MusicTracks;
        #endregion

        #region Public Methods
        public void ManageAudio(MusicState musicState) => CheckAudio(musicState);
        #endregion

        #region Private Methods
        private void CheckAudio(MusicState musicState)
        {
            foreach (var music in m_MusicTracks)
            {
                if (music.MusicStatement == musicState)
                {
                    PlayAudio(ref music.MusicInstance, music.EventReference);
                    continue;
                }

                StopAudio(ref music.MusicInstance);
            }
        }

        private static bool IsPlaying(ref EventInstance instance)
        {
            instance.getPlaybackState(out var state);
            return state != PLAYBACK_STATE.STOPPED;
        }
        
        private static void PlayAudio(ref EventInstance audioToPlay, EventReference path)
        {
            if (audioToPlay.isValid() && IsPlaying(ref audioToPlay))
                return;

            audioToPlay = RuntimeManager.CreateInstance(path);
            audioToPlay.start();
            audioToPlay.release();
        }

        private static void StopAudio(ref EventInstance instance)
        {
            if (!instance.isValid() && !IsPlaying(ref instance))
                return;

            instance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        }
        #endregion
    }
}