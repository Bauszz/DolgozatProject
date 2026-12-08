using NUnit.Framework;
namespace DolgozatProject
{
    [TestFixture]
    internal class DolgozatTest
    {
        private Dolgozat pontok = null!;

        [SetUp]
        public void Setup()
        {
            pontok = new Dolgozat();
        }

        [Test]
        [TestCase(75)]
        [TestCase(85)]
        public void PontFelveszsiker(int x)
        {
            Assert.That(() => pontok.Pontfelvesz(x), Throws.Nothing);
        }
        [Test]
        [TestCase(-2)]
        [TestCase(101)]
        public void PontFelveszsikertelen(int x)
        {
            Assert.That(() => pontok.Pontfelvesz(x), Throws.ArgumentException);
        }
        [Test]
        [TestCase(-1)]
        [TestCase(-1)]
        public void PontFelveszPadló(int x)
        {
            Assert.That(() => pontok.Pontfelvesz(x), Throws.Nothing);
        }
        [Test]
        [TestCase(100)]
        [TestCase(100)]
        [TestCase(100)]
        public void PontFelveszPlafon(int x)
        {
            Assert.That(() => pontok.Pontfelvesz(x), Throws.Nothing);
        }
        [Test]
        [TestCase(-1)]
        public void MindenkiMegirtaSikertelen(int x)
        {
            pontok.Pontfelvesz(x);
            Assert.That(() => pontok.MindenkiMegirta(), Throws.ArgumentException);
        }
        [Test]
        [TestCase(100)]
        [TestCase(100)]
        [TestCase(100)]
        public void MindenkiMegirtaSiker(int x)
        {
            pontok.Pontfelvesz(x);
            Assert.That(() => pontok.MindenkiMegirta(), Throws.Nothing);
        }
        [Test]
        public void Üres()
        {

            Assert.That(() => pontok.üres(), Throws.ArgumentException);
        }
        [Test]
        [TestCase(100)]
        [TestCase(100)]
        public void NemÜres(int x)
        {
            pontok.Pontfelvesz(x);
            Assert.That(() => pontok.üres(), Throws.Nothing);
        }

    }
}
/*Készíts el egy DolgozatTest osztályt, amiben a teszteseteket fogod definiálni. Minden részfeladathoz az alábbi megoldási sorrendet javasoljuk:
•	Készítsd el a függvény keretét (paraméterek, visszatérési érték). A függvénynek ne legyen megvalósítása. Adjon vissza ideiglenes értéket, vagy dobjon NotImplementedException kivételt.
•	Készítsd el a tesztesetet, teszteseteket!
o	Paraméteres függvények esetén legyen minimum egy érvényes, helyes, ill egy érvénytelen, helytelen bemenetet ellenőrző teszteset.
o	Paraméter nélküli függvények ill. getter-ek tesztelésénél 2 tesztesetet definiálj!
o	Jeles érdemjegyhez függvényenként min. 3 teszteset kell, amiben tesztelsz normál, hibás ill. határértékeket is!
•	Valósítsd meg a függvényt.



Készítsd el és teszteld az alábbi metódusokat!
1.	void PontFelvesz(int x) – Hozzáad egy pontszámot a listához. Érvénytelen paraméter esetén (x < -1 vagy x > 100) ez a függvény dobjon ArgumentException-t.
a.	A későbbi tesztesetekhez használd ezt a függvényt!
b.	A függvény teszteléséhez célszerű lehet a lista láthatóságát internal-ra módosítani!
2.	bool MindenkiMegirta() – Volt-e olyan diák, aki nem írt dolgozatot.
a.	Mit adjon vissza a függvény, ha nincs tanuló egyáltalán? Döntsd el, és készíts rá tesztesetet!
3.	int Bukas – Adja vissza hányan értek el 50 pontnál kevesebbet! C# gettert használj! A getter figyeljen oda, hogy csak azokat a tanulókat számolja, akik megírták a dolgozatot.
4.	int Elegseges – Adja vissza hányan értek el [50,60] pont közötti értéket. A szélsőértékeket is számolja bele! C# gettert használj!
5.	int Kozepes – Adja vissza hányan értek el [61,70] pont közötti értéket. A szélsőértékeket is számolja bele! C# gettert használj!
6.	int Jo – Adja vissza hányan értek el [71,80] pont közötti értéket. A szélsőértékeket is számolja bele! C# gettert használj!
7.	int Jeles – Adja vissza hányan értek el 81 pontnál többet. C# gettert használj.
8.	bool Gyanus(int kivalok) – Adja vissza, hogy a kivalo tanulok számánál lett-e több jeles osztályzat (db). (Pl.: kivalok=5 esetén 6 db jeles osztályzat született, akkor a visszatérési érték IGAZ lesz! Lehetséges, hogy valamelyik tanuló extra segítséget használt a dolgozat írása közben). A kivalok számát 0-tól kezdődően várja a függvény. Érvénytelen paraméter esetén ez a függvény is dobjon ArgumentException-t.
9.	bool Ervenytelen – Adja vissza, hogy a dolgozat érvénytelen-e, és újra kell írni. A dolgozat akkor lesz érvénytelen, ha a tanulók legalább fele nem írt dolgozatot. C# gettert használj.
*/