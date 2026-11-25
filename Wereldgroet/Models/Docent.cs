namespace Wereldgroet.Models;

public class Docent : Gebruiker
{
    public Docent(string gebruikersnaam, string wachtwoord) // Gebruikersnaam: test, wachtwoord: test123
        : base(gebruikersnaam, wachtwoord, "Docent")
    {
    }
}