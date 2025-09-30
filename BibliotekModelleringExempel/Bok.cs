// KLASS 1: Bok
class Bok
{
    public string Titel { get; set; }
    public string Författare { get; set; }
    public string ISBN { get; set; }
    public bool ÄrUtlånad { get; set; }

    public void VisaInfo()
    {
        string status = ÄrUtlånad ? "Utlånad" : "Tillgänglig";
        Console.WriteLine($"'{Titel}' av {Författare} - Status: {status}");
    }
}

