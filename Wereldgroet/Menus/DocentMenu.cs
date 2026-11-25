namespace Wereldgroet.Menus;

public class DocentMenu
{
    public void Tonen()
    {
        Console.Clear();

        Console.WriteLine("==============================");
        Console.WriteLine("         DOCENTMENU");
        Console.WriteLine("==============================");
        Console.WriteLine();
        Console.WriteLine("Welkom bij de docentomgeving!");
        Console.WriteLine();
        Console.WriteLine("[1] Leerlingen beheren");
        Console.WriteLine("[2] Landen beheren");
        Console.WriteLine("[3] Opdrachten beheren");
        Console.WriteLine("[4] Uitloggen");
        Console.WriteLine();
        Console.Write("Maak je keuze: ");

        string keuze = Console.ReadLine();

        switch (keuze)
        {
            case "1":
                Console.WriteLine("Leerlingen beheren komt later.");
                break;
            case "2":
                Console.WriteLine("Landen beheren komt later.");
                break;
            case "3":
                Console.WriteLine("Opdrachten beheren komt later.");
                break;
            case "4":
                return;
            default:
                Console.WriteLine("Ongeldige keuze.");
                break;
        }

        Console.WriteLine();
        Console.WriteLine("Druk op Enter om verder te gaan.");
        Console.ReadLine();
    }
}