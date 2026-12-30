namespace Dziekanowka.Mechanizm.Geografia
{
    public record Punkt(string Nazwa, double X, double Y, List<string> Sasiedzi);
    public static class GeografiaStacje
    {
        public static readonly List<Punkt> Punkty =
        [
            new("Białogard", 15.9776486, 54.0097964, ["Karlino", "Koszalin", "Lepino Trójkąt", "Świelino"]), //
            new("Bobolice", 16.5925194, 53.9564972, ["Polanów", "Świelino"]),
            new("Budowo", 17.395128, 54.323953, ["Słupsk"]),
            new("Bytów", 17.491, 54.170, ["Korzybie", "Lębork", "Lipusz", "Miastko"]),
            new("Cecenowo", 17.544035, 54.642655, ["Kępno Słupskie"]),
            new("Choczewo", 17.926476, 54.770320, ["Garczegorze", "Wejherowo"]),
            new("Chojnice", 17.5762269, 53.6878142, ["Lipusz"]), //
            new("Czarnogłowy", 14.904277, 53.768831, ["Rokita"]),
            new("Darłowo", 16.4043661, 54.4170589, ["Sławno"]),
            new("Ducherow-Niemcy", 13.79778, 53.76222, ["Świnoujście"]),
            new("Garczegorze", 17.7030992, 54.58941, ["Choczewo", "Lębork", "Łeba"]),
            new("Gdynia Chylonia", 18.4624442, 54.54616, ["Gdynia Główna", "Gdynia Port Oksywie", "Rumia"]),
            new("Gdynia Główna", 18.5293044, 54.5208617, ["Gdynia Chylonia"]), //
            new("Gdynia Port Oksywie", 18.5432222, 54.5425833, ["Gdynia Chylonia", "Rumia"]),
            new("Golczewo", 14.9815556, 53.8284444, ["Łoźnica", "Płoty", "Popiele", "Śniatowo", "Wysoka Kamieńska"]),
            new("Goleniów", 14.8396789, 53.5594669, ["Łoźnica"]), //
            new("Gołogóra", 16.742299, 54.005433, ["Polanów"]),
            new("Gościno", 15.655690, 54.048271, ["Kołobrzeg", "Lepino Trójkąt", "Lubiechowo", "Resko"]),
            new("Gryfice", 15.1917886, 53.9150081, ["Płoty", "Popiele", "Trzebiatów"]),
            new("Hel", 18.800989, 54.611140, ["Władysławowo"]),
            new("Jacinki", 16.625499, 54.131333, ["Manowo", "Polanów", "Sławno"]),
            new("Karlino", 15.8832608, 54.0452461, ["Białogard", "Kołobrzeg", "Lubiechowo"]),
            new("Karnice", 15.054261, 54.030191, ["Popiele", "Trzebiatów", "Wysoka Kamieńska"]),
            new("Kartuzy", 18.2066486, 54.3349106, ["Lębork"]), //
            new("Kępno Słupskie", 17.096417, 54.572500, ["Cecenowo", "Komnino", "Słupsk"]),
            new("Kobylnica Słupska", 16.9860681, 54.4423914, ["Korzybie", "Sławno", "Słupsk"]),
            new("Kołobrzeg", 15.5703, 54.1822856, ["Gościno", "Karlino", "Mścice", "Trzebiatów"]),
            new("Komnino", 17.123063, 54.609278, ["Kępno Słupskie", "Smołdzino", "Ustka"]),
            new("Korzybie", 16.8737911, 54.2964442, ["Bytów", "Kobylnica Słupska", "Miastko", "Polanów", "Sławno"]),
            new("Koszalin", 16.1697225, 54.1907156, ["Białogard", "Manowo", "Mścice", "Sławno"]),
            new("Kościerzyna", 17.9940269, 54.1211531, ["Lipusz"]), //
            new("Krokowa", 18.163474, 54.779797, ["Swarzewo"]),
            new("Lębork", 17.7505833, 54.5336953, ["Bytów", "Garczegorze", "Kartuzy", "Słupsk", "Wejherowo"]),
            new("Lepino Trójkąt", 15.723417, 53.924306, ["Białogard", "Gościno", "Sławoborze"]),
            new("Lipusz", 17.7803692, 54.0968103, ["Bytów", "Chojnice", "Kościerzyna"]),
            new("Lubiechowo", 15.838684, 54.065292, ["Gościno", "Karlino", "Włościbórz"]),
            new("Łeba", 17.5526997, 54.7566867, ["Garczegorze"]),
            new("Łobez", 15.6277783, 53.63661, ["Worowo"]), //
            new("Łoźnica", 14.8660089, 53.6898, ["Golczewo", "Goleniów", "Rokita", "Stepnica"]),
            new("Manowo", 16.300098, 54.126262, ["Jacinki", "Koszalin", "Świelino"]),
            new("Miastko", 16.9653469, 53.9983808, ["Bytów", "Korzybie", "Szczecinek"]),
            new("Mielno", 16.0540975, 54.2542172, ["Mścice"]),
            new("Mieszewo", 15.384662, 53.598415, ["Resko"]), //
            new("Mrzeżyno", 15.290272, 54.144032, ["Trzebiatów"]),
            new("Mścice", 16.0736719, 54.2142331, ["Kołobrzeg", "Koszalin", "Mielno"]),
            new("Płoty", 15.2612872, 53.8081569, ["Golczewo", "Gryfice"]), //
            new("Polanów", 16.679816, 54.116026, ["Bobolice", "Gołogóra", "Jacinki", "Korzybie"]),
            new("Popiele", 15.1411389, 53.9061111, ["Golczewo", "Gryfice", "Karnice"]),
            new("Reda", 18.3532075, 54.5950133, ["Rumia", "Swarzewo", "Wejherowo"]),
            new("Resko", 15.405836, 53.773052, ["Gościno", "Mieszewo", "Worowo", "Wyszogóra"]),
            new("Rokita", 14.8555, 53.7655303, ["Czarnogłowy", "Łoźnica", "Wysoka Kamieńska"]),
            new("Rumia", 18.3866003, 54.5690953, ["Gdynia Chylonia", "Gdynia Port Oksywie", "Reda"]),
            new("Sławno", 16.6712097, 54.3557897, ["Darłowo", "Jacinki", "Kobylnica Słupska", "Korzybie", "Koszalin", "Ustka"]),
            new("Sławoborze", 15.706368, 53.889273, ["Lepino Trójkąt"]),
            new("Słupsk", 17.0165414, 54.4672944, ["Budowo", "Kępno Słupskie", "Kobylnica Słupska", "Lębork", "Ustka"]),
            new("Smołdzino", 17.220436, 54.660529, ["Komnino"]),
            new("Stepnica", 14.626167, 53.6495, ["Łoźnica"]),
            new("Swarzewo", 18.3823706, 54.7525603, ["Krokowa", "Reda", "Władysławowo"]),
            new("Szczecinek", 16.7049019, 53.6935083, ["Miastko"]), //
            new("Śniatowo", 14.8758889, 53.8805278, ["Golczewo"]),
            new("Świdwin", 15.7727336, 53.7811531, ["Worowo"]), //
            new("Świelino", 16.374409, 54.001492, ["Białogard", "Bobolice", "Manowo"]),
            new("Świnoujście", 14.2667269, 53.9047825, ["Wysoka Kamieńska", "Ducherow-Niemcy", "Zinnowitz-Niemcy"]),
            new("Trzebiatów", 15.2775481, 54.0604614, ["Gryfice", "Karnice", "Kołobrzeg", "Mrzeżyno"]),
            new("Ustka", 16.8622103, 54.5782536, ["Komnino", "Sławno", "Słupsk"]),
            new("Warszawa Aleje Jerozolimskie", 20.942057, 52.205376, ["Warszawa Zachodnia"]), //
            new("Warszawa Główna", 20.984217, 52.225030, ["Warszawa Zachodnia"]),
            new("Warszawa Powązki", 20.972125, 52.256042, ["Warszawa Zachodnia"]), //
            new("Warszawa Włochy", 20.915078, 52.206493, ["Warszawa Zachodnia"]), //
            new("Warszawa Wschodnia", 21.051434, 52.251694, ["Warszawa Zachodnia"]), //
            new("Warszawa Zachodnia", 20.964510, 52.220456, ["Warszawa Aleje Jerozolimskie", "Warszawa Główna", "Warszawa Powązki", "Warszawa Włochy", "Warszawa Wschodnia"]),
            new("Wejherowo", 18.2292289, 54.6058203, ["Choczewo", "Lębork", "Reda"]),
            new("Władysławowo", 18.401898, 54.793688, ["Hel", "Swarzewo"]),
            new("Włościbórz", 15.744414, 54.087267, ["Lubiechowo"]),
            new("Worowo", 15.6349686, 53.6888861, ["Łobez", "Resko", "Świdwin"]),
            new("Wysoka Kamieńska", 14.8321614, 53.8253306, ["Golczewo", "Karnice", "Rokita", "Świnoujście"]),
            new("Wyszogóra", 15.223073, 53.748385, ["Resko"]), //
            new("Zinnowitz-Niemcy", 13.90287, 54.07584, ["Świnoujście"])
        ];
    }
}