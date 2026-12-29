using System;

namespace Etru.Food
{
    /// <summary>Decides whether Gordan gets the dish he asks for, and how full of gas it makes him.</summary>
    public static class StandRules
    {
        /// <param name="gas">How full of gas he is now (0-1).</param>
        /// <param name="fullGas">From this fill (0-1) he cannot eat another bite.</param>
        /// <param name="givesOnTab">The vendor gives the dish on tab when the money is short.</param>
        public static StandOrder Check(Dish dish, int dinars, float gas, float fullGas, bool givesOnTab)
        {
            if (gas >= fullGas)
            {
                return StandOrder.Full;
            }

            if (dish.price <= dinars)
            {
                return StandOrder.Paid;
            }

            return givesOnTab ? StandOrder.OnTab : StandOrder.NotEnoughMoney;
        }

        /// <summary>The gas after the whole dish, never above a full belly.</summary>
        public static float GasAfter(float gas, Dish dish) => Math.Clamp(gas + dish.gas, 0f, 1f);
    }
}
