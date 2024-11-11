public class RandomNameGenerator
{
    public static void Main(string[] args)
    {
        //Declares the random method, can be called upon by using the rnd variable now
        Random rnd = new();
        string[] firstNames = ["Joe", "Janette", "Chris", "Stacy", "Frank", "Jennifer", "Robert", "Sophie", "Peter", "Laura"];
        string[] lastNames = ["Smith", "Bloggs", "Robertson", "Ericsson", "McGhee", "Allister", "Stevenson", "Hunter", "Walker", "White"];

        //Generates randonm number based on lenght of array
        //Number generated is an index of the array
        int fIndex = rnd.Next(firstNames.Length);
        int lIndex = rnd.Next(lastNames.Length);

        //Returns generated array index
        Console.WriteLine("{0} {1}", firstNames[fIndex], lastNames[lIndex]);
    }
}
