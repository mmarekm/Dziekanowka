using Dziekanowka.Gracza;
using Windows.Security.Cryptography.Core;

namespace Dziekanowka.Mechanizm;
public static class Tutorial
{
    public static EkranGry EkranTutoriala(int etap) => Ekrany[etap];
    private static readonly EkranGry[] Ekrany = [ EkranGry.Gospodarstwo, EkranGry.LasKarczowisko, EkranGry.DomSalon, EkranGry.DomSciagawka, EkranGry.Kurnik, EkranGry.DomKuchnia, EkranGry.Gesiarnia, EkranGry.Kacznik, EkranGry.Obora, EkranGry.Pole1, EkranGry.Sad1, EkranGry.LasRodzinaRybakow, EkranGry.DomKuchnia, EkranGry.Stajenny, EkranGry.SianoPlus, EkranGry.Garaz, EkranGry.DomKuchnia,
        EkranGry.Miasto1, EkranGry.SzkolaReligia, EkranGry.Miasto1, EkranGry.BibliotekaPani, EkranGry.Apteka, EkranGry.ManufakturaPiorIFuter, EkranGry.InfoMisjaSny, EkranGry.OwceGorskie, EkranGry.HodowcaKawy, EkranGry.FanZdrowy, EkranGry.RatuszUrzadKury, EkranGry.DzieciCiekawe, EkranGry.KuchniaMorska, EkranGry.DomKuchnia, EkranGry.RzezbiarzDrewno, EkranGry.TargowiskoMiesny, EkranGry.Cisza ];
    public static readonly string[] Tresc = ["Witaj! Poznajesz mnie?\nCo za pytanie! Przecież każdego dnia, zanim tu pograsz, witam Cię swoim \"kukuryku\".\nMożesz już teraz zacząć grać po swojemu, ale ja...\nProponuję Ci podążać DOKŁADNIE za moimi radami, żebyś szybciej się rozwinął.\nNie martw się, kiedy się pogubisz, bo zawsze możesz zacząć rozgrywkę od nowa w salonie za szafką z grami. Oczywiście stracisz cały swój stan z wyjątkiem hasła i znów rozpoczniesz od pierwszego obrazka \"Srebrnego Krzesła\"...\n No ale my tu gadu-gadu, a tymczasem się rozejrzyj i czekam na Ciebie na polanie z rąbanym drewnem! Znajdziesz mnie?",
        "Więc udało Ci się mnie znaleźć? Dobrze.\nTo miejsce będziesz często odwiedzał, bo przecież będziesz używał siekiery. A siekiery używa się po to, by zdobyć drewno i tylko po to, prawda? Nie? Ech. W każdym razie moi następcy równie chętnie poprowadzą Cię przez ten przewodnik jakby co.\nA w nagrodę za dotarcie tutaj dostajesz właśnie 3 możliwości skorzystania z siekiery. Wykorzystaj je teraz. Można od razu lub na raty.\nZapewne w Twoich zasobach jest już 5 miodu. Tu dostaniesz też 1 siano. A my spotkamy się tam, gdzie można jeszcze coś dostać. Pamiętasz gdzie?",
        "Wspaniale! Właśnie teraz tu należało mnie szukać!\nW tym spokojnym miejscu możesz spojrzeć na swoje szachownice, możesz spojrzeć bliżej na rybki, które są bardziej żywe od tych, które możesz uzyskać w innych okolicznościach, możesz też zajrzeć w kącik obok pianina, o czym zapewne wiesz doskonale. I w ogóle możesz się teraz rozjerzać gdzie tylko chcesz. Ja teraz zapraszam Ciebie na chwilę obok do ściągawki po cichu napełniając Twoją na razie jedyną pustą butelkę czyściutką wodą. Nie martw się, nie tą z akwarium.",
        "Tak. Zerkając na ściągawkę, to zamiast samemu ganiać po całym świecie, znacznie szybciej przekonasz się, kto obecnie jest Ci pomocny w uzyskaniu kolejnej ilustracji znanych Ci wspaniałych i ciekawych przygód. Tutaj też znajdziesz echo wydarzeń z miasta, w którym postanowili mieszkać ludzie zajmujący się rzeczami niepotrzebnymi do szczęśliwego i pięknego życia. Bo po co komu giełda, banki, albo niemądrzy urzędnicy? Tu w końcu możesz zrestartować swoją grę... A teraz za to zapraszam Cię w najpiękniejsze miejsce na tym gospodarstwie. Tam gdzie żyją najpiękniejsze istoty!",
        "Och, teraz nie mogę Ci poświęcić czasu... Proszę, weź to mleko i zacznij robić kawę... Acha, żebym nie zapomniał: sprzedaj też 4 miody w lesie... Zostaw sobie jeden!",
        "Tak szybko tu jesteś, nie zdążyłem się nacieszyć moją Kurką... Poradziłeś sobie już z kawą? Nie żałuj składników, dam Ci jeszcze teraz ekstra 3 drewna za tę kawę. Przed nami jeszcze długa droga, ale to miejsce, gdzie jesteśmy, warto zapamiętać. To tutaj będą powstawać najsmaczniejsze potrawy i napoje. Owszem, spotkamy różnych ludzi związanych z przygotowywaniem żywności, ale nie ma to jak własna kuchnia... A na razie chodź, pokażę Ci Twoje gąski!",
        "Ojej, ale tu nie ma żadnej gęsi! Tu nie ma nawet miejsca, gdzie godnie mogły by mieszkać gęsi! Ojej, ojej, ojej... Wiesz co, to zróbmy tak: Dorzucę Ci teraz 10 drewien, 10 siana i po 2 gliny i trzciny, a Ty popracuj, bo następny krok nie będzie zaliczony bez zbudowanej gęsiarni. No kto to słyszał? Gospodarstwo bez gąsek? Słucham? Ach ci beznadziejni urzędnicy... Weź ten papier, który znalazłem kiedyś w wyrzuconych niepotrzebnych śmieciach i buduj. Buduj, buduj, a my spotkamy się na spokojnie u kaczek!",
        "No co to wszystko ma znaczyć? Jak można być tak nieprzygotowanym do prowadzenia tak wielkiego gospodarstwa? Słucham? Zaczynasz? No dobrze. I bardzo mądrym posunięciem było zaproszenie mnie do pomocy. Tak... Dobrze, jeszcze ten raz tu Ci pomogę i po zbudowaniu gęsiarni, możesz zbudować jeszcze choć elementarne pomieszczenie dla jednej kaczuszki. Tak, dam Ci i ten świstek. Trzcinę i glinę już masz. Jeszcze zatem chwytaj te kilka siana i buduj, buduj! Ja polecę oglądać fundamenty pod oborę... Co? Teraz już ani słowa więcej, buduj, buduj, a ja lecę!",
        "I tu jestem miło zaskoczony! Piękna obora już gotowa stoi! Na pewno w przyszłości będzie tu miło mieszkać krówce. Tak, masz więc już kurnik, gęsiarnię, kacznik i oborę, a w przyszłości postarasz się zapewne też o inne istotne budynki dla zwierząt. Bo powtarzam raz jeszcze: zwierzęta to podstawa dla dobrze utrzymanego gospodarstwa. No skąd masz mieć jajka czy mleko... Za długo mówię? Chyba czasem mi się to zdarza. Dobrze, no tak. Ale nie samymi zwierzętami człowiek żyje, myślę, że czas najwyższy obejrzeć Twoje pola! Wy, Ludzie, lubicie chyba jeść cebulę? Wlej te kropelkę paliwa do traktoru i w drogę!",
        "Po drodze mijaliśmy sympatycznego pana, który chętnie odstąpi Ci kropelkę na drogę powrotną. Jeśli go nie mijaliśmy, to znaczy, że masz swoje paliwo, o kupienie którego nie prosiłem wcześniej, a to oznacza, że nasze spotkania musimy zacząć od nowa... Ale ale. Nie myśl, że jestem zawsze taki surowy. Zobacz, specjalnie dla Ciebie przygotuję to miejsce pod uprawę cebuli. A nawet więcej! Po każdym naszym spotkaniu dostaniesz ode mnie motykę i oczyścisz sobie wybrane przez siebie pole! Mam nadzieję, że Cię już udobruchałem. Chodźmy obejrzeć więc Twoją jabłonkę!",
        "Spójrz, ile drzewek czeka tu na uporządkowanie!\nJa dla Ciebie teraz przygotuję tę jabłonkę i słuchaj uważnie: Od teraz po KAŻDYM naszym skutecznym spotkaniu (zielona opcja), otrzymasz ode mnie sekator i motykę, by upiększać swoje pole. Pamiętaj o tym, aby skorzystać możliwie maksymalnie z tych możliwości. A od następnego spotkania będziesz też miał stan 2 paliwa, by starczyło na traktor tam i z powrotem. To tyle ze spraw organizacyjnych.\nA wracając do naszej opowieści: Niedaleko Twego gospodarstwa żyje pewna sympatyczna rybacka rodzina. Dlaczego by nie zajrzeć do nich teraz?",
        "Ci mili państwo mieszkają w bardzo ciekawym miejscu. Spójrz! Niedaleko jest wysepka na której rośnie tyle trzciny, ile tylko zapragniesz. Trzeba jedynie rozwiązać pewien prosty teścik...\nCi dobrzy ludzie często pod chmurką przy stole spożywają swe posiłki. A to mi przypomniało o Twojej wspaniałej kuchi i pewnym biednym chłopcu leżącym na sianie w stajni. Dlaczego by nie przygotować mu słodkiej bułeczki? Chwytaj składniki i czekam w kuchni! Ostatni też raz przypominam, że w międzyczasie możesz oczyścić pole i drzewo.",
        "Jesteś na miejscu, świetnie! Zabierzemy się teraz razem za bardziej zaawansowane działanie kuchenne. Tu można naprawdę sporo różnych różności przygotować! A my zrobimy chłopcu niespodziankę: Zaniesiemy mu słodką, pyszną bułeczkę z wisienkami. Wybierz odpowiednie opcje i podążaj za mną (po odwiedzeniu pola, ale już o tym miałem nie przypominać) do stajni, gdzie za drzwiczkami siedzi sobie ten biedaczyna.",
        "O, jesteś! Umiesz grać w karty? Przyłączysz się do nas? Zagraj lepiej z kimś prawdziwym z Twojej Rodziny.\n No dobrze, pochwalę Cię: Bułka była przepyszna. Też się poczęstowałem. Rozejrzyj się, ile tu jest siana! To mi coś przypomina... Tak! Koniecznie udaj się za mną w pewne miejsce! Jest pewien tajemniczy w zbożu! Tak! Chodź, spodoba Ci się! Dam Ci to teraz i wrzucimy to tam! Śmiało!",
        "",
        ""];
    public static readonly string[] GuzikOk = [ "No jasne!", "Pamiętam i biorę 3 siekiery.", "Spójrzmy obok.", "Biegnę!", "Oczywiście, lecę!", "Proszę, napij się więc też kawy.", "Czas na budowę gęsiarni!", "Dobrze, buduję, ale...", "Zobaczmy cebulę!", "Oczyszcze pole i idę.", "Pracuję na polu i lecę do rybaków!", "Do dzieła!", "Dajmy mu bułkę!", "Super! Nie mogę się doczekać!", "Wrzucone!"];
    public static readonly string[] GuzikNo = ["Ale...", "Jeszcze się rozglądam...", "Spójrzmy jeszcze na rybki.", "Chwileczkę.", "Słucham??", "Kawa jeszcze niegotowa...", "Muszę pomyśleć...", "Ale...", "Odpocznijmy jeszcze...", "Ojej, ale jak to?", "Pomieszało mi się, daj mi chwilę...", "Czekaj, czekaj, zaraz...", "Ojej, ile tu różnych możliwości...", "Ile tu siana...", "Chwilę zaczekam..." ];
    public static bool WarunekOk(int etap, Gracz gracz) => etap switch {
            0 => true, 1 => true,
            2 => gracz.JestPrzedmiot("pustaButelka"),
            3 => true, 4 => true,
            5 => gracz.JestZywnoscP("kawa"),
            6 => true,
            7 => gracz.Zwierzeta.First(z => z.Nazwa == "ges").PoziomBudynku > 0,
            8 => gracz.Zwierzeta.First(z => z.Nazwa == "kaczka").PoziomBudynku > 0,
            9 => gracz.Paliwo.IloscPaliwa == 0,
            10 => true, 11 => true,
            12 => gracz.JestProduktP("wiśniaBuleczka"),
            13 => true,
            14 => true, //ze ma poziom na 40
        _ => false };
    public static void WykonajFunkcje(int etap, Gracz gracz)
    {
        switch (etap)
        {
            case 0: break;
            case 1: gracz.Przedmiot("siekiera").Ilosc += 3; break;
            case 2:
                gracz.Przedmiot("pustaButelka").Ilosc--;
                gracz.Przedmiot("pelnaButelka").Ilosc++;
                break;
            case 3: break;
            case 4: gracz.ProduktZ("krowaMleko").Ilosc++; break;
            case 5:
                gracz.Przedmiot("drewno").Ilosc += 3;
                gracz.ZywnoscP("kawa").Ilosc--;
                break;
            case 6:
                gracz.Przedmiot("siano").Ilosc += 10;
                gracz.Przedmiot("drewno").Ilosc += 10;
                gracz.Przedmiot("walutaGlina").Ilosc += 2;
                gracz.Przedmiot("walutaTrzcina").Ilosc += 2;
                gracz.Zwierzeta.First(z => z.Nazwa == "ges").MoznaUpgBudynek = true;
                break;
            case 7:
                gracz.Przedmiot("siano").Ilosc += 7;
                gracz.Przedmiot("drewno").Ilosc += 2;
                gracz.Zwierzeta.First(z => z.Nazwa == "kaczka").MoznaUpgBudynek = true;
                break;
            case 8: gracz.Paliwo.IloscPaliwa++; break;
            case 9:
                gracz.Warzywa.First(w => w.Nazwa == "cebula").PoziomPola = 0;
                DajNarzedzie(gracz, "motyka");
                break;
            case 10:
                gracz.Owoce.First(w => w.Nazwa == "jabłko").PoziomDrzewa = 0;
                DajNarzedzie(gracz, "motyka");
                DajNarzedzie(gracz, "sekator");
                break;
            case 11: 
                DajNarzedziaIPaliwo(gracz);
                gracz.Owoc("wiśnia").Ilosc++;
                gracz.Zboza.First(z => z.Nazwa == "zyto").PoziomZakwasu++;
                gracz.ProduktP("zytoMaka").Ilosc++;
                gracz.Przedmiot("pustaButelka").Ilosc--;
                gracz.Przedmiot("pelnaButelka").Ilosc++;
                gracz.Przedmiot("drewno").Ilosc += 3;
                gracz.ProduktZ("gesSmalec").Ilosc++;
                gracz.ProduktZ("kuraJajo").Ilosc++;
                gracz.ZywnoscP("sol").Ilosc++;
                break;
            case 12:
                DajNarzedziaIPaliwo(gracz);
                gracz.ProduktP("wiśniaBuleczka").Ilosc--;
                break;
            case 13: 
                DajNarzedziaIPaliwo(gracz);
                gracz.Monety = 20;
                gracz.Przedmiot("siano").Ilosc = 20;
                gracz.Przedmiot("drewno").Ilosc = 20;
                break;
            case 14:
                DajNarzedziaIPaliwo(gracz);
                gracz.Monety = 40;
                gracz.Przedmiot("siano").Ilosc = 40;
                gracz.Przedmiot("drewno").Ilosc = 40;
                break;
        }
    }
    private static void DajNarzedziaIPaliwo(Gracz g)
    {
        DajNarzedzie(g, "motyka");
        DajNarzedzie(g, "sekator");
        g.Paliwo.IloscPaliwa = 2;
    }
    private static void DajNarzedzie(Gracz g, string narzedzie)
    {
        if (!g.JestPrzedmiot(narzedzie))
            g.Przedmioty.Add(new PrzedmiotGracza(narzedzie, 1));
    }
}