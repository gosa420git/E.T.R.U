using Etru.Cleaning;
using NUnit.Framework;
using UnityEngine;

namespace Etru.Tests
{
    public sealed class DirtGridTests
    {
        private const int Size = 6;
        private const float Threshold = 0.3f;

        /// <summary>A square grid with one metre between the points. '#' is full dirt, '.' is none.</summary>
        private static DirtGrid Create(params string[] rows)
        {
            var points = new Vector3[Size * Size];
            var dirt = new float[Size * Size];
            for (int i = 0; i < points.Length; i++)
            {
                points[i] = new Vector3(i % Size, 0f, i / Size);
                dirt[i] = rows[i / Size][i % Size] == '#' ? 1f : 0f;
            }

            return new DirtGrid(points, dirt, Size, Threshold);
        }

        private static DirtGrid CreateFull() =>
            Create("######", "######", "######", "######", "######", "######");

        [Test]
        public void Clean_RemovesOnlyDirtInsideRadius()
        {
            DirtGrid grid = CreateFull();

            Assert.That(grid.Clean(Vector3.zero, 0.5f, 0.4f), Is.True);
            Assert.That(grid[0], Is.EqualTo(0.6f).Within(0.0001f));
            Assert.That(grid[1], Is.EqualTo(1f));
        }

        [Test]
        public void Area_ShrinksOnlyWhenDirtIsNoLongerVisible()
        {
            DirtGrid grid = CreateFull();

            grid.Clean(Vector3.zero, 0.5f, 0.5f);
            Assert.That(grid.RemainingArea, Is.EqualTo(grid.InitialArea));

            grid.Clean(Vector3.zero, 0.5f, 0.25f);
            Assert.That(grid.RemainingArea, Is.EqualTo(grid.InitialArea - 1));
        }

        [Test]
        public void WashedDirt_LeavesNoFaintTrace()
        {
            DirtGrid grid = CreateFull();

            grid.Clean(Vector3.zero, 0.5f, 0.75f);

            Assert.That(grid[0], Is.Zero);
        }

        [Test]
        public void Crumbs_AreNotPartOfTheJob()
        {
            DirtGrid grid = Create("###...", "###...", "###..#", "......", "......", "#.....");

            Assert.That(grid.InitialArea, Is.EqualTo(9));
        }

        [Test]
        public void Crumb_GoesAwayWithTheDirtAroundIt()
        {
            DirtGrid grid = Create("......", ".##...", ".##...", "......", "......", "......");

            grid.Clean(new Vector3(1f, 0f, 1f), 0.5f, 1f);

            Assert.That(grid.RemainingArea, Is.Zero);
        }

        [Test]
        public void Patch_ThatWasNotWashed_Stays()
        {
            DirtGrid grid = Create("##....", "##....", "......", "......", "....##", "....##");

            grid.Clean(new Vector3(0.5f, 0f, 0.5f), 1f, 2f);

            Assert.That(grid.RemainingArea, Is.EqualTo(4));
            Assert.That(grid[Size * Size - 1], Is.EqualTo(1f));
        }

        [Test]
        public void Clear_RemovesEverything()
        {
            DirtGrid grid = CreateFull();

            grid.Clear();

            Assert.That(grid.RemainingArea, Is.Zero);
            Assert.That(grid[0], Is.Zero);
        }

        [Test]
        public void Clean_FarAway_ChangesNothing()
        {
            DirtGrid grid = CreateFull();

            Assert.That(grid.Clean(Vector3.up * 10f, 0.5f, 1f), Is.False);
            Assert.That(grid.RemainingArea, Is.EqualTo(grid.InitialArea));
        }
    }
}
