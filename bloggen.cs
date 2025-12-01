using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Bloggen
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string[]> minBlogg = new List<string[]>();
            // Skapar en lista för att lagra alla blogginläg där varje inlägg blir en strängvektor
            bool kör = true; // Skapar en bool variabel som är från start true och kommer få loopen att fortsätta tills den blir false och i detta fallet avslutar mitt program efter korrekt inmatning av altenrativ av användaren. 

            while (kör)
            {
                Console.Clear(); // Rensar konsolen för bättre anävndare upplevelse samt skriver ut en meny för användaren att välja mellan olika alternativ
                Console.WriteLine($"\n\tVälkommen till bloggen! ");
                Console.Write($"\t-------------------------");
                Console.WriteLine($"\n\t[1] - Lägg till ett nytt inlägg");
                Console.WriteLine($"\t[2] - Visa alla inlägg");
                Console.WriteLine($"\t[3] - Sök efter inlägg");
                Console.WriteLine($"\t[4] - Redigera ett inlägg");
                Console.WriteLine($"\t[5] - Ta bort ett inlägg");
                Console.WriteLine($"\t[6] - Avsluta programmet");
                Console.WriteLine($"\t-------------------------");

                int menyVal = 0; // intierar menyVal med ett nollat värde 
                bool giltigtVal = false; // Så länge giltigtVal är false så kommer bool variablen se till så att loopen fortsätter och användaren möts av felmeddelandet. 

                while (giltigtVal == false) // Skapar en while loop som är till för vid felaktig inmatning från användare. 
                {
                    Console.WriteLine("\n\tVänligen välj ett av de följande alternativen 1 - 6 ");
                    Console.Write("\t>> ");
                    giltigtVal = int.TryParse((Console.ReadLine()), out menyVal); // Använder oss av TryParse för att undvika en crash under körtid vid felaktig inmatning. 

                }
                switch (menyVal) // Skapat en meny med olika metoder, en metod för varje funktion som anropas vid korrekt inmatning av användare. 
                {
                    case 1:
                        Console.Clear();
                        LäggTillInlägg(minBlogg);
                        break;
                    case 2:
                        Console.Clear();
                        VisaInlägg(minBlogg);
                        break;
                    case 3:
                        Console.Clear();
                        SökEfterInlägg(minBlogg);
                        break;
                    case 4:
                        Console.Clear();
                        RedigeraInlägg(minBlogg);
                        break;
                    case 5:
                        Console.Clear();
                        TaBortEttInlägg(minBlogg);
                        break;
                    case 6:
                        kör = false; // när kör loopen blir satt till false så avslutas loopen och programmet stängs ner 
                        Console.Clear();
                        Console.WriteLine("\tFarväl!, Hoppas vi ses nästa gång ;)");
                        Thread.Sleep(3000);
                        return;
                       

                    default: // Hanterar felaktiga inmatning och ger felmeddelande 
                        Console.WriteLine("\tOgiltig inmatning, vänligen försök igen!");
                        break;

                }




                
                Console.WriteLine("\tTryck ENTER för att återgå till förgående menyval");

                Console.ReadLine();




            }
        }
        static void LäggTillInlägg(List<string[]> minBlogg) // Här skapar jag en lista och en metod som är gjord för att ta inmatningen av användaren och skapa ett inlägg som sedan sparas i listan "minBlogg" 
        {

            string titel, innehåll;
            do  // använder mig utav en do-while loop för att köra första koden först och medan den körs så kommer while loopen kolla igenom inmatningen för att säkerställa ingen felaktig inmatning görs. 
            {
                Console.Write($"\n\tAnge titeln: ");
                 // lagt in denna write metoden för att skapa lite snyggare utseende vid använding av programmet 
                titel = Console.ReadLine();
            }
            while (string.IsNullOrWhiteSpace(titel)); // Använder mig av denna metod som Haidar har visat mig för att undvika felaktig inmatning vid t.ex. "mellanslag" eller "tom text" 

            do
            {
                Console.Write($"\tAnge innehåll: ");
                innehåll = Console.ReadLine();
            }
            while (string.IsNullOrWhiteSpace(innehåll));
            string datum = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"); // skapar en variabel som sparas i listan för att lagra datumet och klockslaget inlägget i \"minBlogg\" skapades // tog denna metod utifrån Bobs film 


            minBlogg.Add(new string[] { titel, innehåll, datum });
        }
        static void VisaInlägg(List<string[]> minBlogg)  // Här skapar jag en lista och en metod som är till för att visa upp alla sparade inlägg i "minBlogg". 
        {
            if (minBlogg.Count == 0) // kontrollerar listan "minBlogg" är tom
            {
                Console.WriteLine("\n\tHär var det tomt på inlägg!");  // om listan är tom, så skriver denna kod ut ett felmeddelande till användaren och du återvänder till menyn. 
                return;
            }

            foreach (var inlägg in minBlogg) // Är listan inte tom så går denna loopen genmom varje inlägg i listan och skriver ut det. 
            {
                
                Console.WriteLine($"\n\tTiteln: {inlägg[0]}");  // Skriver ut titeln och de som finns i första elemetet i listan 
                Console.WriteLine($"\tInnehåll: {inlägg[1]}"); // ^^^^ 2:a elemetet 
                Console.WriteLine($"\tDatum: {inlägg[2]}"); // ^^^^ 3:e elemetet 
                Console.WriteLine("\t-------------------------"); // Radbrytare för visuellt snyggare programm och användarvänligt. 
            }
        }
        static void SökEfterInlägg(List<string[]> minBlogg) // Skapar ytterligare en lista med en string vektor för att kunna använda metoden som en sök funktion i min blogg och användarens inmatningar. 
        {
            Console.Write($"\n\tAnge titel du söker efter: ");
            
            string sökning = Console.ReadLine().ToLower(); // Ser till så sökningarna är oberoende på Case-sensitivty så det ej spelar någon roll om användaren skriver med små eller stora bokstäver. 
            bool sökningHittad = false; // skapar en bool variabel som från start är satt till false från start för att se till så inlägg hittas annars fortsätta sökning

            foreach (var inlägg in minBlogg) // går igenom varje "inlägg" i "minBlogg" för att se om den hittar de den söker efter 
            {
                if (inlägg[0].ToLower() == sökning) // Jämför titlar 
                {                
                    Console.WriteLine($"\n\tTiteln: {inlägg[0]}");
                    Console.WriteLine($"\tInnehåll: {inlägg[1]}");
                    Console.WriteLine($"\tDatum: {inlägg[2]}");
                    Console.WriteLine("\t-------------------------");
                    sökningHittad = true; // ifall sökning är hittad så kommer det skrivas ut på skärmen och bool variablen sätts till true och loopen avbryts. 
                }
            }
            if (!sökningHittad) // ifall sökningen INTE hittas så ska användare få ett fel meddelande att de dem sökte efter fanns ej 
            {
                Console.WriteLine("\n\tDet du sökte efter hittades tyvärr inte! Vänligen försök igen och se till så att du verkligen stavat rätt!");
            }
        }
        static void RedigeraInlägg(List<string[]> minBlogg) // Skapar en ny lista och en metod för att kunna redigera blogg inläggen genom att ersätta de befintliga blogg inlägget. 
        {

            Console.Write($"\n\tAnge vilket inlägg du vill redigera med hjälp av titeln: ");
           

            string sökning = Console.ReadLine().ToLower(); // Gör samma sak här som ovan i tidigare metod. alltså att inmatningen blir oberoende av skriftläget
            bool sökningHittad = false; 


            for (int i = 0; i < minBlogg.Count; i++) // först så intierar vi i = 0; sedan så gör vi så att loopen fortsätter köras så länge i < minBlogg.Count; alltså så länge minBlogg.Count är större än i så körs loopen
                // när detta ändras och i blir större än minBlogg.Count så avslutas loopen. Sedan gör vi en inkremetering där i++ plusas med i + 1 varje varv loopen körs så loopen körs tils detta blir false.
            {
                if (minBlogg[i][0].ToLower() == sökning) // går igenom minBlogg för att hitta inlägget och ber sedan användaren ange en ny titel och ett nytt innehåll, samt så uppdateras datumet. 
                {                  
                    Console.Write($"\tAnge en ny titel för inlägg: ");
                    minBlogg[i][0] = Console.ReadLine();
                    Console.Write($"\tAnge ett nytt innehåll för inlägget: ");
                    minBlogg[i][1] = Console.ReadLine();
                    minBlogg[i][2] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"); // Ser till så vid redigering av inlägg så ersätts orginial datumet till tillfället inlägget redigerades. 
                    sökningHittad = true;
                    break;
                }
            }
            if (!sökningHittad) // ifall sökingen INTE hittas så ska felmeddelande skrivas ut och man får återgå till menyn
            {
                Console.WriteLine("\n\tDet du sökte efter hittades tyvärr inte! Vänligen försök igen och se till så att du verkligen stavat rätt!");
            }
        }
        static void TaBortEttInlägg(List<string[]> minBlogg)
        {
            Console.Write($"\n\tAnge titeln på inlägget som du vill ta bort: ");
            string sökning = Console.ReadLine().ToLower();
            bool sökningHittad = false;

            for (int i = 0; i < minBlogg.Count; i++) // samma sak gäller som tidigare användning av denna metod. 
            {
                if (minBlogg[i][0].ToLower() == sökning)
                {
                    minBlogg.RemoveAt(i); // tar bort elemetet vid indexen i 
                    sökningHittad = true;
                    Console.WriteLine("\tInlägget har nu tagits bort!");
                    break;
                }
            }
            if (!sökningHittad) // ifall sökingen INTE hittas så ska felmeddelande skrivas ut och man får återgå till menyn
            {
                Console.WriteLine("\n\tDet du sökte efter hittades tyvärr inte! Vänligen försök igen och se till så att du verkligen stavat rätt!");
            }



        }
    }
}
