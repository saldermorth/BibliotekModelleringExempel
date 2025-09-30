
// KLASS 2: Låntagare
class Låntagare
{
    public string Namn { get; set; }
    public string Medlemsnummer { get; set; }
    public List<Bok> LånadeBöcker { get; set; }

    public Låntagare(string namn, string medlemsnummer)
    {
        Namn = namn;
        Medlemsnummer = medlemsnummer;
        LånadeBöcker = new List<Bok>();  // Tom lista från början
    }

    public void VisaMinaBöcker()
    {
        Console.WriteLine($"\n{Namn}s lånade böcker:");
        if (LånadeBöcker.Count == 0)
        {
            Console.WriteLine("  Inga böcker utlånade");
        }
        else
        {
            foreach (Bok bok in LånadeBöcker)
            {
                Console.WriteLine($"  - {bok.Titel}");
            }
        }
    }
}