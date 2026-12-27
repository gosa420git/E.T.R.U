using System;
using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>
    /// Tries out shots against the real surfaces. The aim is first moved to the nearest place in the
    /// bowl, so the stream comes back there by itself after a bad start.
    /// </summary>
    public sealed class FirstShotFinder : IFirstShotFinder
    {
        private const int MaxTries = 200;
        private const float SearchStep = 2f;
        private const float MaxSearchTurn = 60f;
        // The shot also has to work this many degrees around, because the stream wobbles.
        private const float BowlMargin = 3f;
        private const float RimMargin = 1.2f;
        private const float TilesMargin = 2.5f;

        private readonly StreamAim _aim;
        private readonly StreamEmitter _emitter;
        private readonly FlowRules _rules;
        private readonly Func<float> _pressure;
        private readonly System.Random _random;

        public FirstShotFinder(
            StreamAim aim, StreamEmitter emitter, FlowRules rules, Func<float> pressure, System.Random random)
        {
            _aim = aim;
            _emitter = emitter;
            _rules = rules;
            _pressure = pressure;
            _random = random;
        }

        public FirstShot Find(StartGrade grade)
        {
            AimIntoBowl();
            return grade switch
            {
                StartGrade.Red => FindMiss(SurfaceKind.Tiles, TilesMargin),
                StartGrade.Orange => FindMiss(SurfaceKind.Rim, RimMargin),
                _ => FirstShot.Straight
            };
        }

        private void AimIntoBowl()
        {
            for (float distance = 0f; distance <= MaxSearchTurn; distance += SearchStep)
            {
                for (int side = -1; side <= 1; side++)
                {
                    var up = new Vector2(side * SearchStep * 2f, distance);
                    var down = new Vector2(up.x, -distance);
                    if (TryAimIntoBowl(down) || TryAimIntoBowl(up))
                    {
                        return;
                    }
                }
            }
        }

        private bool TryAimIntoBowl(Vector2 turn)
        {
            // Without the player's own turn, so that a sideways look does not stop the search.
            Vector2 centred = turn + _aim.ToCentre;
            foreach (Vector2 candidate in new[] { turn, centred })
            {
                if (_aim.CanTurn(candidate) && HitsAround(new FirstShot(candidate, 1f), SurfaceKind.Bowl, BowlMargin))
                {
                    _aim.Turn(candidate);
                    return true;
                }
            }

            return false;
        }

        /// <summary>A random shot that hits the surface. Falls back to a less certain one if there is no better.</summary>
        private FirstShot FindMiss(SurfaceKind target, float margin)
        {
            FirstShot fallback = FirstShot.Straight;
            for (int i = 0; i < MaxTries; i++)
            {
                float side = _random.Next(2) == 0 ? -1f : 1f;
                var turn = new Vector2(side * Between(_rules.burstYaw), Between(_rules.burstPitch));
                var shot = new FirstShot(turn, Between(_rules.burstPower));
                if (!Hits(shot, Vector2.zero, target))
                {
                    continue;
                }

                if (HitsAround(shot, target, margin))
                {
                    return shot;
                }

                fallback = shot;
            }

            return fallback;
        }

        private bool HitsAround(FirstShot shot, SurfaceKind target, float margin) =>
            Hits(shot, Vector2.zero, target)
            && Hits(shot, new Vector2(margin, 0f), target)
            && Hits(shot, new Vector2(-margin, 0f), target)
            && Hits(shot, new Vector2(0f, margin), target)
            && Hits(shot, new Vector2(0f, -margin), target);

        /// <summary>A seat that is down hides the rim, so it counts as one.</summary>
        private bool Hits(FirstShot shot, Vector2 offset, SurfaceKind target) =>
            _emitter.TryPredict(_aim.DirectionAt(shot.Turn + offset), _pressure() * shot.Power, out SurfaceKind kind)
            && (kind == target || (target == SurfaceKind.Rim && kind == SurfaceKind.Cover));

        private float Between(Vector2 range) => Mathf.Lerp(range.x, range.y, (float)_random.NextDouble());
    }
}
