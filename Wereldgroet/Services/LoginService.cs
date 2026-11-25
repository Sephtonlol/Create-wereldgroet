using Wereldgroet.Models;

namespace Wereldgroet.Services;

public class LoginService
{
    private List<Gebruiker> gebruikers = new List<Gebruiker>();

    public LoginService()
    {
        // Standaard testdocent aanmaken
        gebruikers.Add(new Docent("test", "test123"));
    }

    public Gebruiker? Inloggen(string gebruikersnaam, string wachtwoord)
    {
        return gebruikers.FirstOrDefault(g =>
            g.Gebruikersnaam == gebruikersnaam &&
            g.Wachtwoord == wachtwoord);
    }
}