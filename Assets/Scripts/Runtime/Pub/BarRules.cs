using System.Collections.Generic;

namespace Etru.Pub
{
    /// <summary>Decides whether Gordan gets the beer he asks for.</summary>
    public static class BarRules
    {
        /// <param name="bladderFill">How full the bladder is now (0-1).</param>
        /// <param name="fullFill">From this fill (0-1) he cannot drink another drop.</param>
        public static OrderResult Check(Beer beer, int dinars, float bladderFill, float fullFill)
        {
            if (bladderFill >= fullFill)
            {
                return OrderResult.BladderFull;
            }

            return beer.price <= dinars ? OrderResult.Served : OrderResult.NotEnoughMoney;
        }

        /// <summary>He can still buy at least one of the beers.</summary>
        public static bool CanAffordAny(IReadOnlyList<Beer> beers, int dinars)
        {
            foreach (Beer beer in beers)
            {
                if (beer.price <= dinars)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
