using System;
using UnityEngine;

namespace Etru.Cleaning
{
    /// <summary>
    /// Dirt values (0-1) at the points of a grid that lies on a surface. The area is the number of
    /// points with dirt a player can see. Traces too faint or too small to see never stay behind,
    /// and everything else disappears only where it was washed.
    /// </summary>
    public sealed class DirtGrid
    {
        // The corner of a solid patch has three dirty neighbours. With fewer it is a loose crumb.
        private const int MinDirtyNeighbours = 3;

        private readonly Vector3[] _points;
        private readonly float[] _dirt;
        private readonly int _columns;
        private readonly int _rows;
        private readonly float _visibleThreshold;

        /// <param name="columns">Length of one row. The points are stored row by row.</param>
        public DirtGrid(Vector3[] points, float[] dirt, int columns, float visibleThreshold)
        {
            if (points.Length != dirt.Length)
            {
                throw new ArgumentException("Every point needs exactly one dirt value.");
            }

            if (columns < 1 || points.Length % columns != 0)
            {
                throw new ArgumentException("The points have to fill whole rows.");
            }

            _points = points;
            _dirt = dirt;
            _columns = columns;
            _rows = points.Length / columns;
            _visibleThreshold = visibleThreshold;

            RemoveCrumbs();
            InitialArea = CountVisible();
            RemainingArea = InitialArea;
        }

        public int InitialArea { get; }
        public int RemainingArea { get; private set; }
        public int Count => _dirt.Length;
        public float this[int index] => _dirt[index];

        /// <summary>Removes dirt around a point, strongest in the middle. Returns true if anything changed.</summary>
        public bool Clean(Vector3 centre, float radius, float amount)
        {
            float sqrRadius = radius * radius;
            bool changed = false;
            bool uncovered = false;

            for (int i = 0; i < _dirt.Length; i++)
            {
                if (_dirt[i] <= 0f)
                {
                    continue;
                }

                float sqrDistance = (_points[i] - centre).sqrMagnitude;
                if (sqrDistance >= sqrRadius)
                {
                    continue;
                }

                float dirt = _dirt[i] - amount * (1f - sqrDistance / sqrRadius);
                bool isVisible = dirt > _visibleThreshold;
                _dirt[i] = isVisible ? dirt : 0f;
                changed = true;
                uncovered |= !isVisible;
            }

            if (uncovered)
            {
                RemoveCrumbs();
                RemainingArea = CountVisible();
            }

            return changed;
        }

        public void Clear()
        {
            Array.Clear(_dirt, 0, _dirt.Length);
            RemainingArea = 0;
        }

        /// <summary>Removing one crumb can leave another one alone, so it repeats until nothing changes.</summary>
        private void RemoveCrumbs()
        {
            bool removed;
            do
            {
                removed = false;
                for (int i = 0; i < _dirt.Length; i++)
                {
                    if (IsVisible(i) && CountDirtyNeighbours(i) < MinDirtyNeighbours)
                    {
                        _dirt[i] = 0f;
                        removed = true;
                    }
                }
            }
            while (removed);
        }

        private int CountDirtyNeighbours(int index)
        {
            int row = index / _columns;
            int column = index % _columns;
            int count = 0;

            for (int r = Math.Max(0, row - 1); r <= Math.Min(_rows - 1, row + 1); r++)
            {
                for (int c = Math.Max(0, column - 1); c <= Math.Min(_columns - 1, column + 1); c++)
                {
                    int neighbour = r * _columns + c;
                    if (neighbour != index && IsVisible(neighbour))
                    {
                        count++;
                    }
                }
            }

            return count;
        }

        private int CountVisible()
        {
            int count = 0;
            for (int i = 0; i < _dirt.Length; i++)
            {
                count += IsVisible(i) ? 1 : 0;
            }

            return count;
        }

        private bool IsVisible(int index) => _dirt[index] > _visibleThreshold;
    }
}
