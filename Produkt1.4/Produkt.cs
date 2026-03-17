using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



    internal class Produkt
    {
        public string Nazwa;
        public double Cena;
        public int Ilosc_na_stronie;
        public string Opis;
        public string Kategoria;
        public string Producent;
        public Produkt(string nazwa, double cena, int ilosc, string opis, string kategoria, string producent)
        {
            this.Nazwa = nazwa;
            this.Cena = cena;
            this.Ilosc_na_stronie = ilosc;
            this.Opis = opis;
            this.Kategoria = kategoria;
            this.Producent = producent;
        }
        public void WypiszInformacje()
        {
            Console.WriteLine($"nazwa: {this.Nazwa}\nCena:{this.Cena}\nIlosc: {this.Ilosc_na_stronie}\nOpis: {this.Opis}\nKategoria: {this.Kategoria}\nProducent: {this.Producent}");
        }
        public void DodajDoKoszyka(int liczba)
        {
 
            {
           
                Console.WriteLine($"Dodano: {liczba} sztuk produktu {Nazwa} do koszyka");
            }

        }


    public void Kup(int liczba)
        {
  
            {
            Ilosc_na_stronie -= liczba;
                Console.WriteLine($"Kupiono {liczba} sztuk produktu {Nazwa}, Koszt: {liczba * Cena} zl.");
            }

        }
        public void WypiszInformacje2()
        {
            Console.WriteLine($"zakupiono produkt: nazwa: {this.Nazwa}\nCena:{this.Cena}\nIlosc: {this.Ilosc_na_stronie}\nOpis: {this.Opis}\nKategoria: {this.Kategoria}\nProducent: {this.Producent}");
        }
        public void UsunZKoszyka(int liczba)
        {
        Ilosc_na_stronie += liczba;
            Console.WriteLine($"Usunales {liczba} sztuk produktu {Nazwa} z koszyka :c");
        }
    public void WypiszInformacje3()
    {
        Console.WriteLine($"Usunieto produkt z koszyka: ");
    }
    public void ZmienOpis(string Opiss)
        {
            Opis = Opiss;
            Console.WriteLine("Zmieniono oppis produktu");
        }
    public void WypiszInformacje5()
    {
        Console.WriteLine($"Opis: {this.Opis}");
    }
}

