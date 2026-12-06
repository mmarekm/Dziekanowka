namespace Dziekanowka.Gracza
{
    public class WarzywoGracza(string nazwa, int ilosc = 0, int poleId = 0, int poleX = 0, int poleY = 0) : IDar
    {
        public string Nazwa { get; set; } = nazwa;
        public int Ilosc { get; set; } = ilosc;
        public int PoleId { get; set; } = poleId;
        public int PoleX { get; set; } = poleX;
        public int PoleY { get; set; } = poleY;
        public int PoziomPola { get; set; } = -1;
        public static List<WarzywoGracza> StartoweWarzywa()
        {
            string[] pole1 = [ "kukurydza", "groch", "jarmuż", "pasternak", "pietruszka", "burak", "brukselka", "sorgo", "rzepaPastewna", "koniczyna",
                "sałata", "marchew", "ziemniak", "cebula", "szczypiorek", "pomidor", "papryka", "ogórek", "czosnek", "rzodkiewka" ];
            string[] pole2 = [ "szpinak", "rukola", "batat", "szczaw", "seler", "boćwina", "por", "fasola", "bób", "ciecierzyca",
                "bakłażan", "cukinia", "dynia", "brokuł", "kalafior", "kapustaWłoska", "kapustaPekińska", "szparagi", "selerNaciowy", "soczewica" ];
            var wynik = new List<WarzywoGracza>();
            DodajWarzywaPola(wynik, 1, pole1);
            DodajWarzywaPola(wynik, 2, pole2);
            return wynik;
        }
        private static void DodajWarzywaPola(List<WarzywoGracza> lista, int poleId, string[] nazwy)
        {
            int i = 0;
            for (int x = 1; x <= 5; x++)
                for (int y = 1; y <= 4; y++)
                    lista.Add(new WarzywoGracza(nazwy[i++], 0, poleId, x, y));
        }
    }
}