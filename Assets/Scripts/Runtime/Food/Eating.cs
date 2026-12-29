using System;

namespace Etru.Food
{
    /// <summary>One dish on its way into the belly. The gas rises evenly while Gordan eats.</summary>
    public sealed class Eating
    {
        private readonly float _startGas;
        private readonly float _endGas;

        /// <param name="gas">How full of gas he is when he takes the first bite (0-1).</param>
        public Eating(Dish dish, float gas)
        {
            if (dish.eatSeconds <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(dish));
            }

            Dish = dish;
            _startGas = Math.Clamp(gas, 0f, 1f);
            _endGas = StandRules.GasAfter(_startGas, dish);
        }

        public Dish Dish { get; }
        public float Elapsed { get; private set; }
        public float Progress => Math.Clamp(Elapsed / Dish.eatSeconds, 0f, 1f);
        public bool IsDone => Elapsed >= Dish.eatSeconds;

        /// <summary>The gas in the belly right now (0-1).</summary>
        public float Gas => _startGas + (_endGas - _startGas) * Progress;

        /// <summary>Returns the gas (0-1) after this step.</summary>
        public float Tick(float deltaTime)
        {
            Elapsed += Math.Max(0f, deltaTime);
            return Gas;
        }
    }
}
