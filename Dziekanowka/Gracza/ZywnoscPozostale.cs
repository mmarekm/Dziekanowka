namespace Dziekanowka.Gracza
{
    public class ZywnoscPozostale(string nazwa, int ilosc = 0) : IDar
    {
        public string Nazwa { get; set; } = nazwa;
        public int Ilosc { get; set; } = ilosc;
        public static List<ZywnoscPozostale> StartowaZywnosc() => [ new("oliwki"), new("olej"), new("sol"), new("czarnyPieprz"), new("majeranek"), new("oregano"), new("bazylia"), new("proszekDoPieczenia"), new("cynamon"), new("ziarnaKawy"), new("kawa") ];
    }
}