namespace Wereldgroet.Models;

public class Leerling : Gebruiker
{
    public Leerling(string gebruikersnaam, string wachtwoord)
        : base(gebruikersnaam, wachtwoord, "Leerling")
    {
    }
}