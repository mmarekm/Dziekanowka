namespace Dziekanowka.Gracza
{
    public class ZbozeGracza(string nazwa, int poleX = 0) : IDar
    {
        public string Nazwa { get; set; } = nazwa;
        public int Ilosc { get; set; } = 0;
        public int PoleX { get; set; } = poleX;
        public int PoziomUprawy { get; set; } = 0;
        public int PoziomZakwasu { get; set; } = 2;
        public int OstatniDzienZakwaszenia { get; set; } = 0;
        public int OstatniMiesiacZakwaszenia { get; set; } = 0;
        public bool MoznaZakwasicDzisiaj => OstatniDzienZakwaszenia != DateTime.Now.Day || OstatniMiesiacZakwaszenia != DateTime.Now.Month;
        public static List<ZbozeGracza> StartoweZboza()
        {
            string[] nazwy = ["zyto", "jeczmien", "pszenica", "ryz", "owies", "gryka", "orkisz"];
            return nazwy.Select((nazwa, index) => new ZbozeGracza(nazwa, index)).ToList();
        }
    }
}