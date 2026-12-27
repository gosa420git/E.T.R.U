namespace Etru.Cleaning
{
    /// <summary>Finds a first shot that hits what the colour of the starting circle promised.</summary>
    public interface IFirstShotFinder
    {
        FirstShot Find(StartGrade grade);
    }
}
