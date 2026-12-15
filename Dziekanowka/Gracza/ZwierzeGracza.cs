namespace Dziekanowka.Gracza
{
    public class ZwierzeGracza(string nazwa, int ilosc = 0, int poziomBudynku = 0, bool moznaUpgBudynek = false, int nakarmione = 0, int gotowe = 0)
    {
        public string Nazwa { get; set; } = nazwa;
        public int Ilosc { get; set; } = ilosc;
        public int PoziomBudynku { get; set; } = poziomBudynku;
        public bool MoznaUpgBudynek { get; set; } = moznaUpgBudynek;
        public int Nakarmione { get; set; } = nakarmione;
        public int Gotowe { get; set; } = gotowe;
        public bool WszyscyObsluzeni => Ilosc == Gotowe;
        public int MaxLiczbaZwierzat => PoziomBudynku * (PoziomBudynku + 1) / 2;
        public int DajeProdukt => Ilosc == 0 ? 1 : Nazwa switch
        {
            "kura" or "krowa" => Ilosc == 1 ? 8 : Ilosc < 4 ? 7 * (Ilosc - 1) + 8 : Ilosc < 7 ? 6 * (Ilosc - 3) + 22 : 5 * (Ilosc - 6) + 40,
            "ges" => Ilosc == 1 ? 10 : 9 * (Ilosc - 1) + 10,
            "indyk" => Ilosc * 13,
            "kaczka" => Ilosc == 1 ? 9 : Ilosc < 4 ? 8 * (Ilosc - 1) + 9 : Ilosc < 7 ? 6 * (Ilosc - 3) + 25 : 5 * (Ilosc - 6) + 43,
            "krolik" => 15,
            "swinia" => 20,
            "owca" => Ilosc * 10,
            "alpaka" => Ilosc * 30,
            "koza" => Ilosc == 1 ? 11 : Ilosc < 4 ? 10 * (Ilosc - 1) + 11 : Ilosc < 7 ? 9 * (Ilosc - 3) + 31 : 8 * (Ilosc - 6) + 58,
            _ => 1
        };
        public int Cena => Nazwa switch
        {
            "kura" => Ilosc < 1 ? 60 : Ilosc * 25 + 90,
            "ges" => Ilosc < 1 ? 90 : Ilosc * 36 + 120,
            "indyk" => Ilosc < 1 ? 84 : Ilosc * 25 + 111,
            "kaczka" => Ilosc < 1 ? 69 : Ilosc * 33 + 90,
            "krolik" => 120,
            "swinia" => 150,
            "owca" => Ilosc < 1 ? 120 : Ilosc * 60 + 135,
            "alpaka" => Ilosc * 150 + 300,
            "koza" => Ilosc < 1 ? 105 : Ilosc * 45 + 150,
            "krowa" => Ilosc < 1 ? 165 : Ilosc * 120 + 180,
            _ => 0
        };
        public int MaxPoziomBudynku => Nazwa switch
            {
                "kura" => 4,
                "ges" => 4,
                "indyk" => 4,
                "kaczka" => 4,
                "krolik" => 3,
                "swinia" => 3,
                "owca" => 3,
                "alpaka" => 2,
                "koza" => 3,
                "krowa" => 2,
                _ => 0
            };
        public static List<ZwierzeGracza> StartoweZwierzaki() => [ new("kura", 1, 1), new("ges"), new("indyk"), new("kaczka"), new("krolik"), new("swinia"), new("owca"), new("alpaka"), new("koza"), new("krowa", 0, 1) ];
    }
}