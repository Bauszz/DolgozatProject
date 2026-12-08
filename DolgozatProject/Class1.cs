using System.Runtime.InteropServices;

namespace DolgozatProject
{
    public class Dolgozat
    {
        internal List<int> pontok = new List<int>();
        public void Pontfelvesz(int x)
        {
            if (x < -1 || x > 100)
            {
                throw new ArgumentException("A pontszámnak -1 és 100 között kell lennie.");
            }
            else
            {
                pontok.Add(x);
            }
        }
        public void MindenkiMegirta()
        {
            if (pontok.Contains(-1))
            {
                throw new ArgumentException("Nem írta meg mindenki");
            }

        }
        public void üres()
        {
            if (pontok.Capacity == 0)
            {
                throw new ArgumentException("Nincsen elem a listában");
            }
            
        }
    }
}
/*Egységtesztelés C#-ban számonkérés
A feladat során dolgozatok pontszámaival kapcsolatos számításokat fogunk végrehajtani, és ezeket tesztelni.
Előkészítés
Hozz létre egy Class Library-t DolgozatProject néven.
A létrejött Class1 osztályt nevezd át Dolgozat-ra.
Hozz létre egy Tests könyvtárat, ahova a tesztek kerülnek majd.
A NuGet csomagkezelő segítségével telepítsd az alábbi csomagokat:
•	NUnit
•	NUnit3TestAdapter
•	Microsoft.NET.Test.Sdk
Feladat
Készíts el egy DolgozatTest osztályt, amiben a teszteseteket fogod definiálni. Minden részfeladathoz az alábbi megoldási sorrendet javasoljuk:
•	Készítsd el a függvény keretét (paraméterek, visszatérési érték). A függvénynek ne legyen megvalósítása. Adjon vissza ideiglenes értéket, vagy dobjon NotImplementedException kivételt.
•	Készítsd el a tesztesetet, teszteseteket!
o	Paraméteres függvények esetén legyen minimum egy érvényes, helyes, ill egy érvénytelen, helytelen bemenetet ellenőrző teszteset.
o	Paraméter nélküli függvények ill. getter-ek tesztelésénél 2 tesztesetet definiálj!
o	Jeles érdemjegyhez függvényenként min. 3 teszteset kell, amiben tesztelsz normál, hibás ill. határértékeket is!
•	Valósítsd meg a függvényt.



Készítsd el és teszteld az alábbi metódusokat!
*/