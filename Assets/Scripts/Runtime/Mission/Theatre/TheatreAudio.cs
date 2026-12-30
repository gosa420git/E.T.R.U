using System;
using Etru.Theatre;
using UnityEngine;

namespace Etru.Mission
{
    /// <summary>
    /// Plays the sounds of the theatre once there are clips for them (ElevenLabs, later). Every slot may stay empty:
    /// the game is driven by the simulated noise of <see cref="TheatreNoise"/>, not by these clips.
    /// The hall loop of each kind of noise follows the loudness of the hall.
    /// </summary>
    public sealed class TheatreAudio : MonoBehaviour
    {
        [Serializable]
        private struct HallClip
        {
            public HallSound sound;
            public AudioClip clip;
        }

        [SerializeField] private TheatreNoise noise;
        [Tooltip("Plays the loops of the hall behind the wall.")]
        [SerializeField] private AudioSource hall;
        [Tooltip("Plays Gordan's farts and the audience's \"Psssst!\".")]
        [SerializeField] private AudioSource near;
        [SerializeField] private HallClip[] hallClips = Array.Empty<HallClip>();
        [Tooltip("One of them plays with every fart, in turn.")]
        [SerializeField] private AudioClip[] farts = Array.Empty<AudioClip>();
        [SerializeField] private AudioClip[] psst = Array.Empty<AudioClip>();
        [Tooltip("Hall noise in decibels that plays at full volume.")]
        [SerializeField, Min(1f)] private float fullVolumeDecibels = 45f;

        private HallSound? _playing;
        private int _lastFart;

        private void OnEnable() => noise.Reacted += OnReacted;

        private void OnDisable() => noise.Reacted -= OnReacted;

        private void Update()
        {
            if (hall != null)
            {
                FollowHall();
            }

            if (near != null && noise.Gas.FartCount != _lastFart)
            {
                _lastFart = noise.Gas.FartCount;
                PlayNear(farts, _lastFart);
            }
        }

        private void FollowHall()
        {
            hall.volume = Mathf.Clamp01(noise.Hall.Decibels / fullVolumeDecibels);
            if (_playing == noise.Hall.Sound)
            {
                return;
            }

            _playing = noise.Hall.Sound;
            foreach (HallClip entry in hallClips)
            {
                if (entry.sound == noise.Hall.Sound && entry.clip != null)
                {
                    hall.clip = entry.clip;
                    hall.loop = true;
                    hall.Play();
                    return;
                }
            }

            hall.Stop();
        }

        private void OnReacted(AudienceReaction reaction)
        {
            if (reaction == AudienceReaction.Warning && near != null)
            {
                PlayNear(psst, noise.Audience.Warnings);
            }
        }

        private void PlayNear(AudioClip[] clips, int number)
        {
            if (clips.Length > 0 && clips[(number - 1 + clips.Length) % clips.Length] is { } clip && clip != null)
            {
                near.PlayOneShot(clip);
            }
        }
    }
}
