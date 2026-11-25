namespace Wereldgroet.Models;

public class Gebruiker
{
    public string Gebruikersnaam { get; set; }
    public string Wachtwoord { get; set; }
    public string Rol { get; set; }

    public Gebruiker(string gebruikersnaam, string wachtwoord, string rol)
    {
        Gebruikersnaam = gebruikersnaam;
        Wachtwoord = wachtwoord;
        Rol = rol;
    }
}