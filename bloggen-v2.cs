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
            List<string[]> minBlogg = new List<string[]>(); //Skapar en stränglista med strängvektor inuti. Min blogg kommer bestå av stringvärden, därav "string".

            bool kör = true; //Sätter min while-loop bool till true, som blir min grund-whileloops körkommando.

            while (kör)
            {
                Console.Clear(); //Rensar consolen efter varje varv i loopen och redovisar sedan menyvalen.
                Console.WriteLine($"\t[1] - För att skriva ett nytt blogginlägg");
                Console.WriteLine($"\t[2] - För att visa dina inlägg");
                Console.WriteLine($"\t[3] - För att söka bland inlägg");
                Console.WriteLine($"\t[4] - För att avsluta programmet.");

                int menyVal = 0;
                bool giltigtVal = false; //Tar del av Leo's kommentar, att sätta giltigtVal till false direkt för att prova input utan ett extra steg.

                /*Här testar jag användarens inmatning med en TryParse för att undvika annat än heltal.
                 * Om användaren matar in en bokstav så får de försöka igen tills det blir ett heltal.
                 * Om användaren skriver in ett heltal som är utanför min switch-meny så faller de ner i
                 * default, som på nytt förklarar att de måste välja ett heltal inom ramen för min meny. */
                while (giltigtVal == false)
                {
                    Console.WriteLine("\n\tAnge heltal mellan 1-4!");
                    giltigtVal = int.TryParse((Console.ReadLine()), out menyVal);
                }

                switch (menyVal)
                {
                    /* I case 1 får användaren mata in indexvärden i de tre sträng-vektorelementen jag satt.
                     * När elementen 0, 1 och 2 har fått indexvärden i vektorn så skapas ett nytt element i min stränglista som håller värdena.
                     * Första varvet så kommer det bli [0][1], [0][2] och [0][3]. Sedan fortsätter nästa varv med [1][1] osv.
                     * Därefter får användaren reda på att inlägget har sparats, och återvänder sedan till menyn efter valfritt knapptryck.
                     */
                    case 1:

                        Console.Clear();
                        Console.WriteLine($"Dags för ett nytt blogginlägg! Vänligen följ anvisningarna nedan.");
                        Console.WriteLine("________________________________________________________________________");

                        string[] bloggInlägg = new string[3]; //Här tilldelar jag min vektor blogginlägg 3 element.
                        Console.WriteLine("\n\tVänligen skriv din titel:");
                        Console.WriteLine("\n\t(OBS. Välj något du enkelt kommer ihåg. Detta kommer vara ditt sökord för inlägget i framtiden.)");
                        Console.Write($"\n - ");
                        bloggInlägg[0] = Console.ReadLine(); // Första elementet [0] får bli platsen för bloggens titlar.
                        Console.WriteLine("_______________________________________________ ");
                        Console.WriteLine("\n\tVänligen skriv ditt blogginlägg:");
                        Console.Write($"\n - ");
                        bloggInlägg[1] = Console.ReadLine(); // Andra elementet [1] får bli platsen för bloggens inläggen.
                        Console.WriteLine("_______________________________________________ ");
                        Console.WriteLine("\n\tVänligen skriv datum, exempel 2024-xx-xx:");
                        Console.Write($"\n - ");
                        bloggInlägg[2] = Console.ReadLine(); // Tredje elementet [2] får bli platsen för datum på inläggen.

                        minBlogg.Add(bloggInlägg); //Här sparar jag vektor-indexvärdena på respektive vektorelement i ett nytt listelement.

                        Console.WriteLine("\t\nDitt blogginlägg är nu sparat!");
                        Console.WriteLine("\t\nKlicka på valfri knapp för att återvända till menyn..");
                        break;

                    case 2:
                        Console.Clear(); //Rensar console för att göra det mer städat.
                        for (int i = 0; i < minBlogg.Count; i++) //Här presenterar jag all data på alla listelement. Det itereras tills att hela listan är presenterad.
                        {
                            Console.WriteLine("-----------------------------------");
                            Console.WriteLine("Blogginlägg nummer: " + (i + 1)); //[i] är listelementet. +1 för att första elementet i en vektor är 0. 0+1 = 1 (första inlägg)
                            Console.WriteLine($"Titel: {minBlogg[i][0]}"); //[0] = strängvektorn som håller titlarna.
                            Console.WriteLine($"Inlägg: {minBlogg[i][1]}"); //[1] = strängvektorn som håller inläggen.
                            Console.WriteLine($"Inläggets datum: {minBlogg[i][2]}"); //[2] = strängvektorn som håller datumen.
                        }
                        break;

                    case 3:
                        Console.Clear();
                        Console.WriteLine("Vänligen ange titeln på blogginlägget du vill söka på."); //Förklarar att det är titelsökning som gäller.
                        Console.Write("SÖK TITEL: "); //Här förtydligar jag än en gång att användaren på denna rad ska ange titel.

                        string sökning = Console.ReadLine(); //Här matar användaren in sin sökning (Förhoppningsvis en giltig titel)
                        bool bloggSök = false; //Skapar boolen bloggSök och sätter den till false för nedanstående loops.

                        Console.Clear(); //Rensar console igen för att det ska bli renare inför resultatet.

                        for (int i = 0; i < minBlogg.Count; i++) //Räknar listelement och itererar med 1 tills att i inte är mindre än antalet listelement.
                        {
                            if (sökning.ToUpper() == minBlogg[i][0].ToUpper()) //Jag vill att användaren ska söka efter titel. [i] kommer alltid vara listelement här.
                            {                                                  //[0] kommer alltid peka på första elementet i min vektor. I mitt fall, titeln.
                                Console.WriteLine("\nDin sökning hittades! Här finner du inlägget."); //Om sökningen hittades så listas alla vektorer ur den liststrängen.
                                Console.WriteLine("_______________________________________________ ");
                                Console.WriteLine($"\nTitel: {minBlogg[i][0]}");
                                Console.WriteLine($"\nInlägg: {minBlogg[i][1]}");
                                Console.WriteLine($"\nInläggets datum: {minBlogg[i][2]}");
                                Console.WriteLine("_______________________________________________ ");
                                bloggSök = true; //false slås om till true eftersom att sökningen lyckades och inte ska hoppa vidare till nästa if-sats (==false)
                                break;
                            }
                        }
                        //Om sökningen inte hittats så är påståendet false, och då körs denna istället.
                        if (bloggSök == false)
                        {
                            Console.WriteLine("Tyvärr hittades inget blogginlägg med den titeln.");
                            break;
                        }
                        Console.WriteLine("\nVänligen tryck på valfri knapp för att komma tillbaka till menyn.");
                        break;

                    case 4:
                        Console.Clear(); //Rensar console för att få det mer städat.
                        Console.WriteLine("\n\tVad tråkigt att du ska lämna oss för denna gång..");
                        Console.WriteLine("\n\tVälkommen åter när du vill fortsätta blogga!"); //Välkomnar användaren tillbaka igen vid behov.
                        Thread.Sleep(1500); //Programmet dröjer 1,5 sekunder innan de kan avsluta programmet.
                        Console.WriteLine("\n\tKlicka på valfri knapp för att avsluta.");
                        kör = false; //Sätter kör = false för att avsluta programmet. While loopen kommer således inte köras igen.
                        break;

                    default: //Hit kommer användaren om den skriver in ett heltal som inte är mellan 1-4, så får denne prova igen.
                        Console.WriteLine("Ogiltig inmatning! Skriv in ett heltal mellan 1-4.");
                        break;
                }
                Console.ReadLine();

            }


        }
    }
}
