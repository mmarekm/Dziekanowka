namespace Dziekanowka.Mechanizm.Geografia
{
    public record Punkt(string Nazwa, double X, double Y, List<string> Sasiedzi);
    public static class GeografiaStacje
    {
        public static readonly List<Punkt> Punkty =
        [
            new("Białogard", 15.9776486, 54.0097964, ["Koszalin"]), //
            new("Bobolice", 16.5925194, 53.9564972, ["Manowo", "Polanów"]),
            new("Choczewo", 17.926476, 54.770320, ["Garczegorze", "Wejherowo"]),
            new("Darłowo", 16.4043661, 54.4170589, ["Sławno"]),
            new("Garczegorze", 17.7030992, 54.58941, ["Choczewo", "Lębork", "Łeba"]),
            new("Gdynia Główna", 18.5293044, 54.5208617, ["Reda"]), //
            new("Gołogóra", 16.742299, 54.005433, ["Polanów"]),
            new("Hel", 18.800989, 54.611140, ["Władysławowo"]),
            new("Kartuzy", 18.2066486, 54.3349106, ["Lębork"]), //
            new("Kobylnica Słupska", 16.9860681, 54.4423914, ["Korzybie", "Sławno", "Słupsk"]),
            new("Korzybie", 16.8737911, 54.2964442, ["Kobylnica Słupska"]), //
            new("Koszalin", 16.1697225, 54.1907156, ["Białogard", "Manowo", "Mścice", "Sławno"]),
            new("Lębork", 17.7505833, 54.5336953, ["Garczegorze", "Kartuzy", "Maszewo Lęborskie", "Słupsk", "Wejherowo"]),
            new("Łeba", 17.5526997, 54.7566867, ["Garczegorze"]),
            new("Manowo", 16.300098, 54.126262, ["Koszalin", "Bobolice", "Polanów"]), //
            new("Maszewo Lęborskie", 17.736836, 54.470343, ["Lębork"]),
            new("Mścice", 16.0736719, 54.2142331, ["Koszalin"]), //
            new("Polanów", 16.679816, 54.116026, ["Bobolice", "Gołogóra", "Manowo", "Sławno"]), //
            new("Reda", 18.3532075, 54.5950133, ["Gdynia Główna", "Wejherowo", "Władysławowo"]),
            new("Sławno", 16.6712097, 54.3557897, ["Darłowo", "Kobylnica Słupska", "Koszalin", "Polanów", "Ustka"]),
            new("Słupsk", 17.0165414, 54.4672944, ["Kobylnica Słupska", "Lębork", "Ustka"]),
            new("Ustka", 16.8622103, 54.5782536, ["Sławno", "Słupsk"]),
            new("Warszawa Aleje Jerozolimskie", 20.942057, 52.205376, ["Warszawa Zachodnia"]), //
            new("Warszawa Główna", 20.984217, 52.225030, ["Warszawa Zachodnia"]),
            new("Warszawa Powązki", 20.972125, 52.256042, ["Warszawa Zachodnia"]), //
            new("Warszawa Włochy", 20.915078, 52.206493, ["Warszawa Zachodnia"]), //
            new("Warszawa Wschodnia", 21.051434, 52.251694, ["Warszawa Zachodnia"]), //
            new("Warszawa Zachodnia", 20.964510, 52.220456, ["Warszawa Aleje Jerozolimskie", "Warszawa Główna", "Warszawa Powązki", "Warszawa Włochy", "Warszawa Wschodnia"]),
            new("Wejherowo", 18.2292289, 54.6058203, ["Choczewo", "Lębork", "Reda"]),
            new("Władysławowo", 18.401898, 54.793688, ["Hel", "Reda"])
        ];
    }
}