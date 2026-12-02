namespace Dziekanowka.Gracza
{
    public class PrzedmiotGracza(string nazwa, int ilosc = 0, int poziom = 0) : IDar
    {
        public string Nazwa { get; set; } = nazwa;
        public int Ilosc { get; set; } = ilosc;
        public int Poziom { get; set; } = poziom;
        public static List<PrzedmiotGracza> StartowePrzedmioty() => [ new("pustaButelka", 4), new("pelnaButelka", 3), new("drewno", 12), new("siano", 20, 1), new("siekiera"),
        new("biletAutobus", 1), new("biletPociag", 1), new("walutaGlina", 1), new("walutaTrzcina", 1)];
    }
}