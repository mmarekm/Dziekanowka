namespace Dziekanowka.Mechanizm.Geografia
{
    public record Punkt(string Nazwa, double X, double Y, List<string> Sasiedzi);
    public static class GeografiaStacje
    {
        public static readonly List<Punkt> Punkty =
        [
            new("Warszawa Zachodnia", 20.964510, 52.220456, ["Warszawa Wschodnia", "Warszawa Główna", "Warszawa Włochy", "Warszawa Aleje Jerozolimskie", "Warszawa Powązki"]),
            new("Warszawa Wschodnia", 21.051434, 52.251694, ["Warszawa Zachodnia"]),
            new("Warszawa Główna", 20.984217, 52.225030, ["Warszawa Zachodnia"]),
            new("Warszawa Włochy", 20.915078, 52.206493, ["Warszawa Zachodnia"]),
            new("Warszawa Aleje Jerozolimskie", 20.942057, 52.205376, ["Warszawa Zachodnia"]),
            new("Warszawa Powązki", 20.972125, 52.256042, ["Warszawa Zachodnia"])
        ];
    }
}