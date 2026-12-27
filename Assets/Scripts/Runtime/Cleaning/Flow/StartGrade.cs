namespace Etru.Cleaning
{
    /// <summary>Colour of the starting circle. It decides where the first shot goes.</summary>
    public enum StartGrade
    {
        /// <summary>The first shot lands on the tiles.</summary>
        Red = 0,

        /// <summary>The first shot lands on the rim.</summary>
        Orange = 1,

        /// <summary>The first shot lands in the bowl.</summary>
        Green = 2
    }
}
