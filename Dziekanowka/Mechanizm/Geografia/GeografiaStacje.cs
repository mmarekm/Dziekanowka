namespace Dziekanowka.Mechanizm.Geografia
{
    public record Punkt(string Nazwa, double X, double Y, List<string> Sasiedzi);
    public static class GeografiaStacje
    {
        public static readonly List<Punkt> Punkty =
        [
            new("Białogard", 15.9776486, 54.0097964, ["Koszalin", "Lepino Trójkąt", "Lubiechowo", "Świelino"]), //
            new("Bieniów", 15.1786528, 51.7160389, ["Jasień", "Zielona Góra", "Żagań", "Żary"]),
            new("Bobolice", 16.5925194, 53.9564972, ["Polanów", "Świelino"]),
            new("Boguszów-Gorce", 16.2215481, 50.7478597, ["Sędzisław", "Wałbrzych", "Meziměstí-Czechy"]),
            new("Budowo", 17.395128, 54.323953, ["Słupsk"]),
            new("Bytów", 17.491, 54.170, ["Korzybie", "Lębork", "Lipusz", "Miastko"]),
            new("Casekow-Niemcy", 14.208187, 53.213614, ["Szczecin"]),
            new("Cecenowo", 17.544035, 54.642655, ["Kępno Słupskie"]),
            new("Choczewo", 17.926476, 54.770320, ["Garczegorze", "Wejherowo"]),
            new("Chojnice", 17.5762269, 53.6878142, ["Lipusz"]), //
            new("Chwarstnica", 14.606778, 53.217639, ["Gryfino"]), //
            new("Cybinka", 14.7947, 52.1948, ["Kunowice"]),
            new("Czarnogłowy", 14.904277, 53.768831, ["Rokita"]),
            new("Czerwieńsk", 15.4121008, 52.0152294, ["Krosno Odrzańskie", "Rzepin"]), //
            new("Czerwona Woda", 15.219417, 51.252167, ["Węgliniec"]),
            new("Darłowo", 16.4043661, 54.4170589, ["Sławno"]),
            new("Ducherow-Niemcy", 13.79778, 53.76222, ["Świnoujście"]),
            new("Forst-Niemcy", 14.3815, 51.4422, ["Tuplice"]),
            new("Frankfurt-Oder-Niemcy", 14.5500, 52.3470, ["Kunowice"]),
            new("Frýdlant-Czechy", 15.072635, 50.919011, ["Mirsk", "Trzciniec Zgorzelecki", "Wilka"]),
            new("Garczegorze", 17.7030992, 54.58941, ["Choczewo", "Lębork", "Łeba"]),
            new("Gdynia", 18.5392, 54.5197, ["Reda"]), //
            new("Głuchołazy", 17.3945089, 50.3303264, ["Nowy Świętów", "Mikulovice-Czechy", "Třemešná ve Slezsku-Czechy"]),
            new("Godków", 14.4587608, 52.9004353,["Gryfino", "Kostrzyn", "Pyrzyce", "Wriezen-Niemcy"]),
            new("Golczewo", 14.9815556, 53.8284444, ["Łoźnica", "Płoty", "Popiele", "Śniatowo", "Wysoka Kamieńska"]),
            new("Goleniów", 14.8396789, 53.5594669, ["Łoźnica", "Maszewo", "Nowogard", "Szczecin"]),
            new("Gołogóra", 16.742299, 54.005433, ["Polanów"]),
            new("Gorzów Wielkopolski", 15.2293314, 52.7272817, ["Kostrzyn"]), //
            new("Gościno", 15.655690, 54.048271, ["Kołobrzeg", "Lepino Trójkąt", "Lubiechowo", "Resko"]),
            new("Gozdnica", 15.095333, 51.442333, ["Ruszów"]),
            new("Görlitz-Niemcy", 14.97917, 51.14722, ["Zgorzelec"]),
            new("Grodków Śląski", 17.3765483, 50.6968397, ["Nysa"]), //
            new("Gryfice", 15.1917886, 53.9150081, ["Płoty", "Popiele", "Trzebiatów"]),
            new("Gryfino", 14.4929517, 53.2545219, ["Chwarstnica", "Godków", "Szczecin"]),
            new("Gryfów Śląski", 15.4289011, 51.0339981, ["Jelenia Góra", "Lubań Śląski", "Lwówek Śląski", "Mirsk"]),
            new("Guben-Niemcy", 14.706810, 51.958623, ["Gubin"]),
            new("Gubin", 14.7209047, 51.9784358, ["Krosno Odrzańskie", "Lubsko", "Guben-Niemcy"]),
            new("Hagenwerder-Niemcy", 14.96027, 51.07019, ["Ręczyn"]),
            new("Hel", 18.800989, 54.611140, ["Władysławowo"]),
            new("Horka-Niemcy", 14.90209, 51.30390, ["Jankowa Żagańska", "Węgliniec"]),
            new("Jacinki", 16.625499, 54.131333, ["Manowo", "Polanów", "Sławno"]),
            new("Jankowa Żagańska", 15.1808644, 51.5670406, ["Ruszów", "Żagań", "Żary", "Horka-Niemcy"]),
            new("Jasień", 15.027583, 51.753056, ["Bieniów", "Lubsko", "Sieniawa Żarska"]),
            new("Jaworzyna Śląska", 16.4284667, 50.9125, ["Wałbrzych"]), //
            new("Jedlina-Zdrój", 16.3431894, 50.7115408, ["Jugowice", "Ścinawka Średnia", "Wałbrzych"]),
            new("Jelenia Góra", 15.7558683, 50.9026319, ["Gryfów Śląski", "Lwówek Śląski", "Marciszów", "Mysłakowice", "Tanvald-Czechy"]),
            new("Jerzmanice-Zdrój", 15.890194, 51.112861, ["Marciszów"]), //
            new("Jugowice", 16.405375, 50.7321131, ["Jedlina-Zdrój", "Walim"]), //
            new("Kamieniec Ząbkowicki", 16.8975158, 50.5360158, ["Kłodzko", "Nysa", "Strzelin", "Złoty Stok", "Ząbkowice Śląskie"]),
            new("Kamienna Góra", 16.0232169, 50.7854583, ["Mysłakowice", "Okrzeszyn", "Sędzisław", "Královec-Czechy"]),
            new("Karnice", 15.054261, 54.030191, ["Popiele", "Trzebiatów", "Wysoka Kamieńska"]),
            new("Karpacz", 15.7616219, 50.7828672, ["Mysłakowice"]),
            new("Kartuzy", 18.2066486, 54.3349106, ["Lębork"]), //
            new("Kępno Słupskie", 17.096417, 54.572500, ["Cecenowo", "Komnino", "Słupsk"]),
            new("Kłodzko", 16.6566417, 50.4513642, ["Kamieniec Ząbkowicki", "Krosnowice Kłodzkie", "Ścinawka Średnia", "Náchod-Czechy"]),
            new("Kobylnica Słupska", 16.9860681, 54.4423914, ["Korzybie", "Sławno", "Słupsk"]),
            new("Kołobrzeg", 15.5703, 54.1822856, ["Gościno", "Mścice", "Trzebiatów"]),
            new("Komnino", 17.123063, 54.609278, ["Kępno Słupskie", "Smołdzino", "Ustka"]),
            new("Korzybie", 16.8737911, 54.2964442, ["Bytów", "Kobylnica Słupska", "Miastko", "Polanów", "Sławno"]),
            new("Kostrzyn", 14.6470008, 52.5913225, ["Godków", "Gorzów Wielkopolski", "Myślibórz", "Rudnica", "Rzepin", "Küstrin-Kietz-Niemcy"]),
            new("Koszalin", 16.1697225, 54.1907156, ["Białogard", "Manowo", "Mścice", "Sławno"]),
            new("Kościerzyna", 17.9940269, 54.1211531, ["Lipusz"]), //
            new("Královec-Czechy", 15.9671642, 50.6703467, ["Kamienna Góra"]),
            new("Krokowa", 18.163474, 54.779797, ["Swarzewo"]),
            new("Krosno Odrzańskie", 15.0938631, 52.0318903, ["Czerwieńsk", "Gubin", "Lubsko"]),
            new("Krosnowice Kłodzkie", 16.6369008, 50.392415, ["Kłodzko", "Stronie Śląskie", "Lichkov-Czechy"]),
            new("Kunowice", 14.6374881, 52.3417256, ["Cybinka", "Rzepin", "Frankfurt-Oder-Niemcy"]),
            new("Küstrin-Kietz-Niemcy", 14.607909, 52.568481, ["Kostrzyn"]),
            new("Lepino Trójkąt", 15.723417, 53.924306, ["Białogard", "Gościno", "Sławoborze"]),
            new("Leśna", 15.262694, 51.027611, ["Lubań Śląski"]),
            new("Lębork", 17.7505833, 54.5336953, ["Bytów", "Garczegorze", "Kartuzy", "Słupsk", "Wejherowo"]),
            new("Lichkov-Czechy", 16.65896, 50.09731, ["Krosnowice Kłodzkie"]),
            new("Lipusz", 17.7803692, 54.0968103, ["Bytów", "Chojnice", "Kościerzyna"]),
            new("Löcknitz-Niemcy", 14.21583, 53.45583, ["Stobno Szczecińskie"]),
            new("Lubań Śląski", 15.2933956, 51.1114178, ["Gryfów Śląski", "Leśna", "Mikułowa", "Węgliniec"]),
            new("Lubiechowo", 15.838684, 54.065292, ["Białogard", "Gościno", "Włościbórz"]),
            new("Lubsko", 14.963694, 51.784278, ["Gubin", "Jasień", "Krosno Odrzańskie", "Tuplice"]),
            new("Lwówek Śląski", 15.593629, 51.109704, ["Gryfów Śląski", "Jelenia Góra"]), //
            new("Łeba", 17.5526997, 54.7566867, ["Garczegorze"]),
            new("Łobez", 15.6277783, 53.63661, ["Worowo"]), //
            new("Łoźnica", 14.8660089, 53.6898, ["Golczewo", "Goleniów", "Rokita", "Stepnica"]),
            new("Manowo", 16.300098, 54.126262, ["Jacinki", "Koszalin", "Świelino"]),
            new("Marciszów", 16.0077589, 50.85129, ["Jelenia Góra", "Jerzmanice-Zdrój", "Sędzisław", "Strzegom"]),
            new("Maszewo", 15.0568889, 53.5023333, ["Goleniów"]),
            new("Miastko", 16.9653469, 53.9983808, ["Bytów", "Korzybie", "Szczecinek"]),
            new("Meziměstí-Czechy", 16.242511, 50.626532, ["Boguszów-Gorce", "Ścinawka Średnia"]),
            new("Mielno", 16.0540975, 54.2542172, ["Mścice"]),
            new("Mieszewo", 15.384662, 53.598415, ["Resko"]), //
            new("Międzyrzecz", 15.592925, 52.4453136, ["Sulęcin"]), //
            new("Mikulovice-Czechy", 17.319806, 50.302192, ["Głuchołazy"]),
            new("Mikułowa", 15.1084483, 51.0950908, ["Lubań Śląski", "Wilka", "Zgorzelec"]),
            new("Mirsk", 15.3803169, 50.9730889, ["Gryfów Śląski", "Świeradów-Zdrój", "Frýdlant-Czechy"]),
            new("Modła", 15.8133478, 51.3757517, ["Żagań"]), //
            new("Mrzeżyno", 15.290272, 54.144032, ["Trzebiatów"]),
            new("Mścice", 16.0736719, 54.2142331, ["Kołobrzeg", "Koszalin", "Mielno"]),
            new("Mysłakowice", 15.7880011, 50.8352222, ["Jelenia Góra", "Kamienna Góra", "Karpacz"]),
            new("Myślibórz", 14.861361, 52.918639, ["Kostrzyn"]), //
            new("Náchod-Czechy", 16.16289, 50.4167, ["Kłodzko"]),
            new("Nowogard", 15.1211797, 53.6661078, ["Goleniów"]), //
            new("Nowe Warpno", 14.288139, 53.724500, ["Stobno Szczecińskie"]),
            new("Nowy Świętów", 17.3691339, 50.3778842, ["Głuchołazy", "Nysa", "Prudnik", "Sławniowice Nyskie"]),
            new("Nysa", 17.341895, 50.4778364, ["Grodków Śląski", "Kamieniec Ząbkowicki", "Nowy Świętów", "Szydłów", "Ścinawa Mała", "Velká Kraš-Czechy"]),
            new("Okrzeszyn", 16.027417, 50.619667, ["Kamienna Góra"]),
            new("Płoty", 15.2612872, 53.8081569, ["Golczewo", "Gryfice"]), //
            new("Polanów", 16.679816, 54.116026, ["Bobolice", "Gołogóra", "Jacinki", "Korzybie"]),
            new("Popiele", 15.1411389, 53.9061111, ["Golczewo", "Gryfice", "Karnice"]),
            new("Prudnik", 17.5777606, 50.3292833, ["Nowy Świętów"]), //
            new("Pyrzyce", 14.885694, 53.148028, ["Godków"]), //
            new("Radków", 16.402934, 50.502252, ["Ścinawka Średnia"]),
            new("Reda", 18.3532075, 54.5950133, ["Gdynia", "Swarzewo", "Wejherowo"]),
            new("Resko", 15.405836, 53.773052, ["Gościno", "Mieszewo", "Worowo", "Wyszogóra"]),
            new("Ręczyn", 15.0340, 51.0458, ["Trzciniec Zgorzelecki", "Wilka", "Hagenwerder-Niemcy"]),
            new("Rokita", 14.8555, 53.7655303, ["Czarnogłowy", "Łoźnica", "Wysoka Kamieńska"]),
            new("Rudnica", 15.177278, 52.613278, ["Kostrzyn", "Sulęcin"]), //
            new("Ruszów", 15.1765767, 51.4009478, ["Gozdnica","Jankowa Żagańska", "Węgliniec"]),
            new("Rzepin", 14.8152897, 52.3499083, ["Czerwieńsk", "Kostrzyn", "Kunowice", "Sulęcin", "Toporów"]),
            new("Sędzisław", 16.0700119, 50.8134183, ["Boguszów-Gorce", "Kamienna Góra", "Marciszów"]),
            new("Sieniawa Żarska", 15.0613983, 51.6365353, ["Jasień", "Tuplice", "Żary"]),
            new("Sławniowice Nyskie", 17.266861, 50.335639, ["Nowy Świętów"]),
            new("Sławno", 16.6712097, 54.3557897, ["Darłowo", "Jacinki", "Kobylnica Słupska", "Korzybie", "Koszalin", "Ustka"]),
            new("Sławoborze", 15.706368, 53.889273, ["Lepino Trójkąt"]),
            new("Słupsk", 17.0165414, 54.4672944, ["Budowo", "Kępno Słupskie", "Kobylnica Słupska", "Lębork", "Ustka"]),
            new("Smołdzino", 17.220436, 54.660529, ["Komnino"]),
            new("Sobieradz", 14.650778, 53.217694, ["Szczecin"]), //
            new("Srebrna Góra", 16.658369, 50.575470, ["Ścinawka Średnia"]), //
            new("Stepnica", 14.626167, 53.6495, ["Łoźnica"]),
            new("Stobno Szczecińskie", 14.4364275, 53.4088503, ["Nowe Warpno", "Szczecin", "Löcknitz-Niemcy"]),
            new("Stronie Śląskie", 16.875625, 50.3030325, ["Krosnowice Kłodzkie"]),
            new("Strzelin", 17.0602844, 50.7847681, ["Kamieniec Ząbkowicki"]), //
            new("Strzegom", 16.3588986, 50.9745325, ["Marciszów"]), //
            new("Stypułów", 15.612444, 51.747083, ["Żagań"]), //
            new("Sulęcin", 15.1139, 52.4437, ["Międzyrzecz", "Rudnica", "Rzepin"]),
            new("Swarzewo", 18.3823706, 54.7525603, ["Krokowa", "Reda", "Władysławowo"]),
            new("Szczecin", 14.548217, 53.432191, ["Goleniów", "Gryfino", "Sobieradz", "Stobno Szczecińskie", "Trzebież Szczeciński", "Casekow-Niemcy", "Tantow-Niemcy"]),
            new("Szczecinek", 16.7049019, 53.6935083, ["Miastko"]), //
            new("Szprotawa", 15.543611, 51.570000, ["Żagań"]), //
            new("Szydłów", 17.7050933, 50.6060083, ["Nysa"]), //
            new("Ścinawa Mała", 17.533, 50.417, ["Nysa"]),
            new("Ścinawka Średnia", 16.5046447, 50.5263594, ["Jedlina-Zdrój", "Kłodzko", "Radków", "Srebrna Góra", "Meziměstí-Czechy"]),
            new("Śniatowo", 14.8758889, 53.8805278, ["Golczewo"]),
            new("Świdwin", 15.7727336, 53.7811531, ["Worowo"]), //
            new("Świeradów-Zdrój", 15.3434253, 50.9115411, ["Mirsk"]),
            new("Świelino", 16.374409, 54.001492, ["Białogard", "Bobolice", "Manowo"]),
            new("Świnoujście", 14.2667269, 53.9047825, ["Wysoka Kamieńska", "Ducherow-Niemcy", "Zinnowitz-Niemcy"]),
            new("Tantow-Niemcy", 14.34965, 53.27060, ["Szczecin"]),
            new("Tanvald-Czechy", 15.311444, 50.743394, ["Jelenia Góra"]),
            new("Toporów", 15.2615669, 52.2602283, ["Rzepin"]), //
            new("Trzciniec Zgorzelecki", 14.89451, 50.95006, ["Ręczyn", "Frýdlant-Czechy", "Zittau-Niemcy"]),
            new("Trzebiatów", 15.2775481, 54.0604614, ["Gryfice", "Karnice", "Kołobrzeg", "Mrzeżyno"]),
            new("Trzebież Szczeciński", 14.501389, 53.653667, ["Szczecin"]),
            new("Třemešná ve Slezsku-Czechy", 17.5737932, 50.1999094, ["Głuchołazy"]),
            new("Tuplice", 14.8387136, 51.6713994, ["Lubsko", "Sieniawa Żarska", "Forst-Niemcy", "Weißwasser-Niemcy"]),
            new("Ustka", 16.8622103, 54.5782536, ["Komnino", "Sławno", "Słupsk"]),
            new("Velká Kraš-Czechy", 17.14638, 50.36308, ["Nysa"]),
            new("Walim", 16.438827, 50.699634, ["Jugowice"]),
            new("Wałbrzych", 16.284444, 50.765833, ["Boguszów-Gorce", "Jaworzyna Śląska", "Jedlina-Zdrój"]),
            new("Weißwasser-Niemcy", 14.63818, 51.50562, ["Tuplice"]),
            new("Wejherowo", 18.2292289, 54.6058203, ["Choczewo", "Lębork", "Reda"]),
            new("Węgliniec", 15.2227031, 51.2899753, ["Czerwona Woda", "Lubań Śląski", "Ruszów", "Horka-Niemcy", "Zebrzydowa", "Zgorzelec"]),
            new("Wilka", 15.1128, 51.0719, ["Mikułowa", "Ręczyn", "Frýdlant-Czechy"]),
            new("Władysławowo", 18.401898, 54.793688, ["Hel", "Swarzewo"]),
            new("Włościbórz", 15.744414, 54.087267, ["Lubiechowo"]),
            new("Worowo", 15.6349686, 53.6888861, ["Łobez", "Resko", "Świdwin"]),
            new("Wriezen-Niemcy", 14.14013, 52.71566, ["Godków"]),
            new("Wysoka Kamieńska", 14.8321614, 53.8253306, ["Golczewo", "Karnice", "Rokita", "Świnoujście"]),
            new("Wyszogóra", 15.223073, 53.748385, ["Resko"]), //
            new("Ząbkowice Śląskie", 16.8127547, 50.597388, ["Kamieniec Ząbkowicki"]), //
            new("Zebrzydowa", 15.3905633, 51.2547081, ["Węgliniec", "Żagań"]), //
            new("Zgorzelec", 15.0041803, 51.1402292, ["Mikułowa", "Węgliniec", "Görlitz-Niemcy"]),
            new("Zielona Góra", 15.5141647, 51.9474708, ["Bieniów"]), //
            new("Zinnowitz-Niemcy", 13.90287, 54.07584, ["Świnoujście"]),
            new("Zittau-Niemcy", 14.80548, 50.90436, ["Trzciniec Zgorzelecki"]),
            new("Złoty Stok", 16.875502, 50.444528, ["Kamieniec Ząbkowicki"]),
            new("Żagań", 15.3150156, 51.6042572, ["Bieniów", "Jankowa Żagańska", "Modła", "Stypułów", "Szprotawa", "Zebrzydowa", "Żary"]),
            new("Żary", 15.1377142, 51.6343906, ["Bieniów", "Jankowa Żagańska", "Sieniawa Żarska", "Żagań"])
        ];
    }
}