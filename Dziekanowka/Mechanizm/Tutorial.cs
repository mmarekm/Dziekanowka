namespace Dziekanowka.Mechanizm;
public static class Tutorial
{
    public static EkranGry EkranTutoriala(int etap) => Ekrany[etap];
    private static readonly EkranGry[] Ekrany = [ EkranGry.Gospodarstwo, EkranGry.LasKarczowisko, EkranGry.DomSalon, EkranGry.DomSciagawka, EkranGry.Kurnik, EkranGry.DomKuchnia, EkranGry.Gesiarnia, EkranGry.Kacznik, EkranGry.Obora, EkranGry.Pole1, EkranGry.Sad1, EkranGry.LasRodzinaRybakow, EkranGry.DomKuchnia, EkranGry.Stajenny, EkranGry.SianoPlus, EkranGry.Garaz, EkranGry.DomKuchnia, EkranGry.Miasto1, EkranGry.SzkolaReligia, EkranGry.Miasto1, EkranGry.BibliotekaPani, EkranGry.Apteka, EkranGry.ManufakturaPiorIFuter, EkranGry.InfoMisjaSny, EkranGry.OwceGorskie, EkranGry.HodowcaKawy, EkranGry.FanZdrowy, EkranGry.RatuszUrzadKury,
    EkranGry.DzieciCiekawe, EkranGry.KuchniaMorska ];
    public static readonly string[] Tresc = ["Witaj! Poznajesz mnie?\nCo za pytanie! Przecież każdego dnia, zanim tu pograsz, witam Cię swoim \"kukuryku\".\nMożesz już teraz zacząć grać po swojemu, ale ja...\nProponuję Ci podążać DOKŁADNIE za moimi radami, żebyś szybciej się rozwinął.\nNie martw się, kiedy się pogubisz, bo zawsze możesz zacząć rozgrywkę od nowa w salonie za szafką z grami. Oczywiście stracisz cały swój stan z wyjątkiem hasła i znów rozpoczniesz od pierwszego obrazka \"Srebrnego Krzesła\"...\n No ale my tu gadu-gadu, a tymczasem się rozejrzyj i czekam na Ciebie na polanie z rąbanym drewnem! Znajdziesz mnie?",
        "Więc udało Ci się mnie znaleźć? Dobrze.\nTo miejsce będziesz często odwiedzał, bo przecież będziesz używał siekiery. A siekiery używa się po to, by zdobyć drewno i tylko po to, prawda? Nie? Ech. W każdym razie moi następcy równie chętnie poprowadzą Cię przez ten przewodnik jakby co.\nA w nagrodę za dotarcie tutaj dostajesz właśnie 3 możliwości skorzystania z siekiery. Wykorzystaj je teraz. Można od razu lub na raty.\nZapewne w Twoich zasobach jest już 5 miodu. Tu dostaniesz też 1 siano. A my spotkamy się tam, gdzie można jeszcze coś dostać. Pamiętasz gdzie?",
        "Wspaniale! Właśnie teraz tu należało mnie szukać!\nW tym spokojnym miescu możesz spojrzeć na swoje szachownice, możesz spojrzeć bliżej na rybki, które są bardziej żywe od tych, które możesz uzyskać w innych okolicznościach, możesz też zajrzeć w kącik obok pianina, o czym zapewne wiesz doskonale. I w ogóle możesz się teraz rozjerzać gdzie tylko chcesz. Ja teraz zapraszam Ciebie na chwilę obok do ściągawki po cichu napełniając Twoją na razie jedyną pustą butelkę czyściutką wodą. Nie martw się, nie tą z akwarium.",
        ""];
    public static readonly string[] GuzikOk = [ "No jasne!", "Pamiętam i biorę 3 siekiery.", "Spójrzmy obok", "" ];
    public static readonly string[] GuzikNo = ["Ale...", "Jeszcze się rozglądam...", "Spójrzmy jeszcze na rybki.", "" ];
    public static bool WarunekOk(int etap, Gracz gracz) => etap switch {
            0 => true,
            1 => true,
            2 => gracz.JestPrzedmiot("pustaButelka"),
            3 => true,
            _ => false };
    public static void WykonajFunkcje(int etap, Gracz gracz)
    {
        switch (etap)
        {
            case 0:
                break;
            case 1:
                gracz.Przedmiot("siekiera").Ilosc += 3;
                break;
            case 2:
                gracz.Przedmiot("pustaButelka").Ilosc--;
                gracz.Przedmiot("pelnaButelka").Ilosc++;
                break;
            case 3:
                break;
        }
    }
}