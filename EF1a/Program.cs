namespace EF1a
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new BookstoreContext();
            context.Database.EnsureCreated();
        }
    }
}
