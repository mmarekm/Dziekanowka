namespace Dziekanowka.Gracza
{
    public class OwocGracza(string nazwa, int ilosc = 0, int sadId = 0, int sadX = 0, int sadY = 0) : IDar
    {
        public string Nazwa { get; set; } = nazwa;
        public int Ilosc { get; set; } = ilosc;
        public int SadId { get; set; } = sadId;
        public int SadX { get; set; } = sadX;
        public int SadY { get; set; } = sadY;
        public int PoziomDrzewa { get; set; } = -1;
        public static List<OwocGracza> StartoweOwoce()
        {
            string[] sad1 = [ "brzoskwinia", "nektarynka", "morela", "śliwka", "wiśnia", "czereśnia", "jabłko", "gruszka", "pomarańcza",
                "mandarynka", "cytryna", "grejpfrut", "mango", "papaja", "awokado", "kokos" ];
            string[] sad2 = [ "truskawka", "malina", "jeżyna", "borówka", "porzeczkaCzerwona", "porzeczkaCzarna", "żurawina", "banan", "ananas",
                "marakuja", "arbuz", "melon", "winogronoJasne", "winogronoRóżowe", "winogronoCiemne", "kiwi" ];

            var wynik = new List<OwocGracza>();
            DodajOwoceSadu(wynik, 1, sad1);
            DodajOwoceSadu(wynik, 2, sad2);
            return wynik;
        }
        private static void DodajOwoceSadu(List<OwocGracza> lista, int sadId, string[] nazwy)
        {
            int i = 0;
            for (int x = 1; x <= 4; x++)
                for (int y = 1; y <= 4; y++)
                    lista.Add(new OwocGracza(nazwy[i++], 0, sadId, x, y));
        }
    }
}