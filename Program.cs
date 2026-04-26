namespace do_while;

class Program
{
    static void Main(string[] args)
    {
       int number;
do
{
    Console.WriteLine("Entrez un nombre entre 1 et 10 :");
    number = Convert.ToInt32(Console.ReadLine());

} while (number < 1 || number > 10);

Console.WriteLine("Vous avez entré : " + number);
    }
}
