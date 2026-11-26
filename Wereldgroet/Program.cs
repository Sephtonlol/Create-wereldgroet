
using Wereldgroet.Services;
using Wereldgroet.Menus;
using Wereldgroet.Database;
class Program
{
    static void Main(string[] args)
    {
        DatabaseTest.TestConnection();
        LoginService loginService = new LoginService();
        DocentMenu docentMenu = new DocentMenu();

        bool actief = true;

        while (actief)
        {
            Console.Clear();

            Console.WriteLine("==============================");
            Console.WriteLine("       WELKOM BIJ WERELDGROET");
            Console.WriteLine("==============================");
            Console.WriteLine();
            Console.WriteLine("[1] Leerling");
            Console.WriteLine("[2] Docent");
            Console.WriteLine("[3] Afsluiten");
            Console.WriteLine();
            Console.Write("Maak je keuze: ");

            string keuze = Console.ReadLine();

            switch (keuze)
            {
                case "1":
                    Console.WriteLine("Leerling inloggen komt later.");
                    Console.ReadLine();
                    break;

                case "2":
                    Console.Clear();
                    Console.WriteLine("=== DOCENT INLOGGEN ===");
                    Console.Write("Gebruikersnaam: ");
                    string gebruikersnaam = Console.ReadLine();

                    Console.Write("Wachtwoord: ");
                    string wachtwoord = Console.ReadLine();

                    var gebruiker = loginService.Inloggen(
                        gebruikersnaam, wachtwoord);

                    if (gebruiker != null)
                    {
                        docentMenu.Tonen();
                    }
                    else
                    {
                        Console.WriteLine("Onjuiste inloggegevens.");
                        Console.ReadLine();
                    }
                    break;

                case "3":
                    actief = false;
                    Console.WriteLine("Wereldgroet wordt afgesloten.");
                    break;

                default:
                    Console.WriteLine("Ongeldige keuze.");
                    Console.ReadLine();
                    break;
            }
        }
    }
}
