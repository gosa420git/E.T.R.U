using System;

namespace Etru.Money
{
    /// <summary>Gordan's money in dinars. He earns it by cleaning and spends it on beer, food, fines and bribes.</summary>
    public sealed class Wallet
    {
        public Wallet(int dinars = 0)
        {
            if (dinars < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(dinars));
            }

            Dinars = dinars;
        }

        public int Dinars { get; private set; }

        public bool CanAfford(int price) => price <= Dinars;

        public void Earn(int dinars)
        {
            if (dinars < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(dinars));
            }

            Dinars += dinars;
        }

        /// <summary>Pays the price if there is enough money. Nothing is taken otherwise.</summary>
        public bool TrySpend(int price)
        {
            if (price < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(price));
            }

            if (!CanAfford(price))
            {
                return false;
            }

            Dinars -= price;
            return true;
        }
    }
}
