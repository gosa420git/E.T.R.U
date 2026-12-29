namespace Etru.Food
{
    /// <summary>What happens when Gordan asks for a dish.</summary>
    public enum StandOrder
    {
        /// <summary>He pays and gets it.</summary>
        Paid = 0,

        /// <summary>He has too little money, so the vendor writes it down and gives it to him anyway.</summary>
        OnTab = 1,

        /// <summary>He has too little money and the vendor gives nothing on tab.</summary>
        NotEnoughMoney = 2,

        /// <summary>His belly is already full of gas.</summary>
        Full = 3
    }
}
