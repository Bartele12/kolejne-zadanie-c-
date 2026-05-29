
namespace ConsoleApp6
{
    class Produkt
    {
        string nazwa;
        int ilosc;
        double cenaJednostkowa;

        public Produkt(string nazwa, int ilosc, double cenaJednostkowa)
        {
            this.nazwa = nazwa;
            this.ilosc = ilosc;
            this.cenaJednostkowa = cenaJednostkowa;
        }

        public void dodajProdukty(int ilosc)
        {
            this.ilosc += ilosc;
        }

        public void usunProdukty(int ilosc)
        {
            if (this.ilosc >= ilosc)
            {
                this.ilosc -= ilosc;
            }
            else
            {
                Console.WriteLine("Brak wystarczającej ilości produktów w magazynie.");
            }
        }

        public double wartoscMagazynowa()
        {
            return ilosc * cenaJednostkowa;
        }

        public void wyswietl()
        {
            Console.WriteLine($"Produkt: {nazwa}");
            Console.WriteLine($"Ilość: {ilosc}");
            Console.WriteLine($"Cena: {cenaJednostkowa} zl");
            Console.WriteLine($"Wartość magazynowa: {wartoscMagazynowa()} zl");

        }
        internal class Program
        {
            static void Main(string[] args)
            {
                Produkt p = new Produkt("Japko",6,7);

                p.dodajProdukty(3);
                p.usunProdukty(1);
                p.wartoscMagazynowa();
                p.wyswietl();
            }
        }
    }
}
