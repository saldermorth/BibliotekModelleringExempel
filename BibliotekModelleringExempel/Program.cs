namespace BibliotekModelleringExempel
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Skapa ett bibliotek
            Bibliotek stadsbiblioteket = new Bibliotek("Stadsbiblioteket");

            // Skapa några böcker
            Bok bok1 = new Bok
            {
                Titel = "Harry Potter och De vises sten",
                Författare = "J.K. Rowling",
                ISBN = "978-91-29-65837-3",
                ÄrUtlånad = false
            };

            Bok bok2 = new Bok
            {
                Titel = "Pippi Långstrump",
                Författare = "Astrid Lindgren",
                ISBN = "978-91-0-012825-5",
                ÄrUtlånad = false
            };

            Bok bok3 = new Bok
            {
                Titel = "Sagan om ringen",
                Författare = "J.R.R. Tolkien",
                ISBN = "978-91-0-010245-3",
                ÄrUtlånad = false
            };

            // Lägg till böcker i biblioteket
            stadsbiblioteket.LäggTillBok(bok1);
            stadsbiblioteket.LäggTillBok(bok2);
            stadsbiblioteket.LäggTillBok(bok3);

            // Skapa låntagare
            Låntagare anna = new Låntagare("Anna Andersson", "L001");
            Låntagare erik = new Låntagare("Erik Eriksson", "L002");

            // Registrera låntagare
            stadsbiblioteket.RegistreraLåntagare(anna);
            stadsbiblioteket.RegistreraLåntagare(erik);

            // Visa alla böcker
            stadsbiblioteket.VisaAllaBöcker();

            Console.WriteLine("\n--- LÅNTAGNING BÖRJAR ---");

            // Anna lånar två böcker
            stadsbiblioteket.LånaUtBok("Harry Potter och De vises sten", anna);
            stadsbiblioteket.LånaUtBok("Pippi Långstrump", anna);

            // Erik försöker låna Harry Potter (redan utlånad)
            stadsbiblioteket.LånaUtBok("Harry Potter och De vises sten", erik);

            // Erik lånar Sagan om ringen istället
            stadsbiblioteket.LånaUtBok("Sagan om ringen", erik);

            // Visa vad varje låntagare har lånat
            anna.VisaMinaBöcker();
            erik.VisaMinaBöcker();

            // Visa status på alla böcker
            stadsbiblioteket.VisaAllaBöcker();

            Console.WriteLine("\n--- ÅTERLÄMNING ---");

            // Anna lämnar tillbaka en bok
            stadsbiblioteket.LämnaTillbakaBok("Harry Potter och De vises sten", anna);

            // Visa Annas böcker igen
            anna.VisaMinaBöcker();

            // Nu kan Erik låna Harry Potter
            stadsbiblioteket.LånaUtBok("Harry Potter och De vises sten", erik);

            // Visa slutstatus
            stadsbiblioteket.VisaAllaBöcker();
            erik.VisaMinaBöcker();
        }
    }
}
