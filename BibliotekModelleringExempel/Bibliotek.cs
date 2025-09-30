// KLASS 3: Bibliotek (samordnar allt)
class Bibliotek
{
    public string Namn { get; set; }
    public List<Bok> AllaBöcker { get; set; }
    public List<Låntagare> AllaLåntagare { get; set; }

    public Bibliotek(string namn)
    {
        Namn = namn;
        AllaBöcker = new List<Bok>();
        AllaLåntagare = new List<Låntagare>();
    }

    // Lägg till en bok i biblioteket
    public void LäggTillBok(Bok bok)
    {
        AllaBöcker.Add(bok);
        Console.WriteLine($"Boken '{bok.Titel}' har lagts till i biblioteket");
    }

    // Registrera en ny låntagare
    public void RegistreraLåntagare(Låntagare låntagare)
    {
        AllaLåntagare.Add(låntagare);
        Console.WriteLine($"{låntagare.Namn} är nu registrerad som låntagare");
    }

    // Låna ut en bok till en låntagare
    public bool LånaUtBok(string bokTitel, Låntagare låntagare)
    {
        // Hitta boken
        Bok bok = null;
        foreach (Bok b in AllaBöcker)
        {
            if (b.Titel == bokTitel)
            {
                bok = b;
                break;
            }
        }

        // Kontrollera om boken finns
        if (bok == null)
        {
            Console.WriteLine($"Boken '{bokTitel}' finns inte i biblioteket");
            return false;
        }

        // Kontrollera om boken redan är utlånad
        if (bok.ÄrUtlånad)
        {
            Console.WriteLine($"Boken '{bokTitel}' är redan utlånad");
            return false;
        }

        // Låna ut boken
        bok.ÄrUtlånad = true;
        låntagare.LånadeBöcker.Add(bok);
        Console.WriteLine($"{låntagare.Namn} har lånat '{bok.Titel}'");
        return true;
    }

    // Lämna tillbaka en bok
    public bool LämnaTillbakaBok(string bokTitel, Låntagare låntagare)
    {
        // Hitta boken i låntagarens lista
        Bok bok = null;
        foreach (Bok b in låntagare.LånadeBöcker)
        {
            if (b.Titel == bokTitel)
            {
                bok = b;
                break;
            }
        }

        // Kontrollera om låntagaren har boken
        if (bok == null)
        {
            Console.WriteLine($"{låntagare.Namn} har inte lånat '{bokTitel}'");
            return false;
        }

        // Lämna tillbaka boken
        bok.ÄrUtlånad = false;
        låntagare.LånadeBöcker.Remove(bok);
        Console.WriteLine($"{låntagare.Namn} har lämnat tillbaka '{bok.Titel}'");
        return true;
    }

    // Visa alla böcker i biblioteket
    public void VisaAllaBöcker()
    {
        Console.WriteLine($"\n=== Böcker på {Namn} ===");
        foreach (Bok bok in AllaBöcker)
        {
            bok.VisaInfo();
        }
    }
}