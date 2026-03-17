class Program
{
    static void Main(string[] args)
    {
        Produkt produkt1 = new Produkt("Nomad knife damascus steel", 900, 1, "Kosa do cs2", "skórka do gry", "Valve");
        produkt1.WypiszInformacje();
        produkt1.DodajDoKoszyka(1);

        produkt1.Kup(1);
        produkt1.WypiszInformacje2();
        produkt1.UsunZKoszyka(1);
        produkt1.WypiszInformacje3();
        produkt1.ZmienOpis("Idealna kosa o której marzą wszyscy :)");
        produkt1.WypiszInformacje5();

    }
}