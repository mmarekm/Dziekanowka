using Dziekanowka.Gracza;
using Windows.Security.Cryptography.Core;

namespace Dziekanowka.Mechanizm;
public static class Tutorial
{
    public static EkranGry EkranTutoriala(int etap) => Ekrany[etap];
    private static readonly EkranGry[] Ekrany = [ EkranGry.Gospodarstwo, EkranGry.LasKarczowisko, EkranGry.DomSalon, EkranGry.DomSciagawka, EkranGry.Kurnik, EkranGry.DomKuchnia, EkranGry.Gesiarnia, EkranGry.Kacznik, EkranGry.Obora, EkranGry.Pole1, EkranGry.Sad1, EkranGry.LasRodzinaRybakow, EkranGry.DomKuchnia, EkranGry.Stajenny, EkranGry.SianoPlus, EkranGry.Garaz, EkranGry.DomKuchnia,
        EkranGry.Miasto1, EkranGry.SzkolaReligia, EkranGry.Miasto1, EkranGry.BibliotekaPani, EkranGry.Apteka, EkranGry.ManufakturaPiorIFuter, EkranGry.InfoMisjaSny, EkranGry.OwceGorskie, EkranGry.HodowcaKawy, EkranGry.FanZdrowy, EkranGry.RatuszUrzadKury, EkranGry.DzieciCiekawe, EkranGry.KuchniaMorska, EkranGry.DomKuchnia, EkranGry.RzezbiarzDrewno, EkranGry.TargowiskoMiesny, EkranGry.Cisza ];
    public static readonly string[] Tresc = ["Witaj! Poznajesz mnie?\nCo za pytanie! Przecież każdego dnia, zanim tu pograsz, witam Cię swoim \"kukuryku\".\nMożesz już teraz zacząć grać po swojemu, ale ja...\nProponuję Ci podążać DOKŁADNIE za moimi radami, żebyś szybciej się rozwinął.\nNie martw się, jeśli się pogubisz, bo zawsze możesz zacząć rozgrywkę od nowa w salonie za szafką z grami. Oczywiście stracisz cały swój stan z wyjątkiem hasła i znów rozpoczniesz od pierwszego obrazka \"Srebrnego Krzesła\"...\nNo ale my tu gadu-gadu, a tymczasem się rozejrzyj i czekam na Ciebie na polanie z rąbanym drewnem! Znajdziesz mnie?",
        "Więc udało Ci się mnie znaleźć? Dobrze.\nTo miejsce będziesz często odwiedzał, bo przecież będziesz używał siekiery. A siekiery używa się po to, by zdobyć drewno i tylko po to, prawda? Nie? Ech. W każdym razie moi następcy równie chętnie poprowadzą Cię przez ten przewodnik, jakby co.\nA w nagrodę za dotarcie tutaj dostajesz właśnie 3 możliwości skorzystania z siekiery. Wykorzystaj je teraz. Można od razu lub na raty.\nZapewne w Twoich zasobach jest już 5 miodu. Tu dostaniesz też 1 siano. A my spotkamy się tam, gdzie można jeszcze coś dostać. Pamiętasz gdzie?",
        "Wspaniale! Właśnie teraz tu należało mnie szukać!\nW tym spokojnym miejscu możesz spojrzeć na swoje szachownice, możesz spojrzeć bliżej na rybki, które są bardziej żywe od tych, które możesz uzyskać w innych okolicznościach, możesz też zajrzeć w kącik obok pianina, o czym zapewne wiesz doskonale. I w ogóle możesz się teraz rozejrzeć, gdzie tylko chcesz. Ja teraz zapraszam Ciebie na chwilę obok do ściągawki, po cichu napełniając Twoją na razie jedyną pustą butelkę czyściutką wodą. Nie martw się, nie tą z akwarium.",
        "Tak. Zerkając na ściągawkę, zamiast samemu ganiać po całym świecie, znacznie szybciej przekonasz się, kto obecnie jest Ci pomocny w uzyskaniu kolejnej ilustracji znanych Ci wspaniałych i ciekawych przygód. Tutaj też znajdziesz echo wydarzeń z miasta, w którym postanowili mieszkać ludzie zajmujący się rzeczami niepotrzebnymi do szczęśliwego i pięknego życia. Bo po co komu giełda, banki albo niemądrzy urzędnicy? Tu w końcu możesz zrestartować swoją grę... A teraz za to zapraszam Cię w najpiękniejsze miejsce na tym gospodarstwie. Tam, gdzie żyją najpiękniejsze istoty!",
        "Och, teraz nie mogę Ci poświęcić czasu... Proszę, weź to mleko i zacznij robić kawę... Aha, żebym nie zapomniał: sprzedaj też 4 miody w lesie... Zostaw sobie jeden!",
        "Tak szybko tu jesteś, nie zdążyłem się nacieszyć moją Kurką... Poradziłeś sobie już z kawą? Nie żałuj składników, dam Ci jeszcze teraz ekstra 3 drewna za tę kawę. Przed nami jeszcze długa droga, ale to miejsce, gdzie jesteśmy, warto zapamiętać. To tutaj będą powstawać najsmaczniejsze potrawy i napoje. Owszem, spotkamy różnych ludzi związanych z przygotowywaniem żywności, ale nie ma to jak własna kuchnia... A na razie chodź, pokażę Ci Twoje gąski!",
        "Ojej, ale tu nie ma żadnej gęsi! Tu nie ma nawet miejsca, gdzie godnie mogłyby mieszkać gęsi! Ojej, ojej, ojej... Wiesz co, to zróbmy tak: Dorzucę Ci teraz 10 drewien, 10 siana i po 2 gliny i trzciny, a Ty popracuj, bo następny krok nie będzie zaliczony bez zbudowanej gęsiarni. No kto to słyszał? Gospodarstwo bez gąsek? Słucham? Ach, ci beznadziejni urzędnicy... Weź ten papier, który znalazłem kiedyś w wyrzuconych niepotrzebnych śmieciach i buduj. Buduj, buduj, a my spotkamy się na spokojnie u kaczek!",
        "No co to wszystko ma znaczyć? Jak można być tak nieprzygotowanym do prowadzenia tak wielkiego gospodarstwa? Słucham? Zaczynasz? No dobrze. I bardzo mądrym posunięciem było zaproszenie mnie do pomocy. Tak... Dobrze, jeszcze ten raz tu Ci pomogę i po zbudowaniu gęsiarni możesz zbudować jeszcze choćby podstawowe pomieszczenie dla jednej kaczuszki. Tak, dam Ci i ten świstek. Trzcinę i glinę już masz. Jeszcze zatem chwytaj to siano i buduj, buduj! Ja polecę oglądać fundamenty pod oborę... Co? Teraz już ani słowa więcej, buduj, buduj, a ja lecę!",
        "I tu jestem miło zaskoczony! Piękna obora już gotowa stoi! Na pewno w przyszłości będzie tu miło mieszkać krówce. Tak, masz więc już kurnik, gęsiarnię, kacznik i oborę, a w przyszłości postarasz się zapewne też o inne istotne budynki dla zwierząt. Bo powtarzam raz jeszcze: zwierzęta to podstawa dla dobrze utrzymanego gospodarstwa. No skąd masz mieć jajka czy mleko... Za długo mówię? Chyba czasem mi się to zdarza. Dobrze, no tak. Ale nie samymi zwierzętami człowiek żyje, myślę, że czas najwyższy obejrzeć Twoje pola! Wy, Ludzie, lubicie chyba jeść cebulę? Wlej tę kropelkę paliwa do traktora i w drogę!",
        "Po drodze mijaliśmy sympatycznego pana, który chętnie odstąpi Ci kropelkę na drogę powrotną. Jeśli go nie mijaliśmy, to znaczy, że masz swoje paliwo, o kupienie którego nie prosiłem wcześniej, a to oznacza, że nasze spotkania musimy zacząć od nowa... Ale, ale. Nie myśl, że jestem zawsze taki surowy. Zobacz, specjalnie dla Ciebie przygotuję to miejsce pod uprawę cebuli. A nawet więcej! Po każdym naszym spotkaniu dostaniesz ode mnie motykę i oczyścisz sobie wybrane przez siebie pole! Mam nadzieję, że Cię już udobruchałem. Chodźmy obejrzeć więc Twoją jabłonkę!",
        "Spójrz, ile drzewek czeka tu na uporządkowanie!\nJa dla Ciebie teraz przygotuję tę jabłonkę i słuchaj uważnie: Od teraz po KAŻDYM naszym skutecznym spotkaniu (zielona opcja) otrzymasz ode mnie sekator i motykę, by upiększać swoje pole. Pamiętaj o tym, aby skorzystać możliwie maksymalnie z tych możliwości. A od następnego spotkania będziesz też miał stan 2 paliwa, by starczyło na traktor tam i z powrotem. To tyle ze spraw organizacyjnych.\nA wracając do naszej opowieści: Niedaleko Twego gospodarstwa żyje pewna sympatyczna rybacka rodzina. Dlaczego by nie zajrzeć do nich teraz?",
        "Ci mili państwo mieszkają w bardzo ciekawym miejscu. Spójrz! Niedaleko jest wysepka, na której rośnie tyle trzciny, ile tylko zapragniesz. Trzeba jedynie rozwiązać pewien prosty teścik...\nCi dobrzy ludzie często pod chmurką przy stole spożywają swe posiłki. A to mi przypomniało o Twojej wspaniałej kuchni i pewnym biednym chłopcu leżącym na sianie w stajni. Dlaczego by nie przygotować mu słodkiej bułeczki? Chwytaj składniki i czekam w kuchni! Ostatni też raz przypominam, że w międzyczasie możesz oczyścić pole i drzewo.",
        "Jesteś na miejscu, świetnie! Zabierzemy się teraz razem za bardziej zaawansowane działanie kuchenne. Tu można naprawdę sporo różnych różności przygotować! A my zrobimy chłopcu niespodziankę: Zaniesiemy mu słodką, pyszną bułeczkę z wisienkami. Wybierz odpowiednie opcje i podążaj za mną (po odwiedzeniu pola, ale już o tym miałem nie przypominać) do stajni, gdzie za drzwiczkami siedzi sobie ten biedaczyna.",
        "O, jesteś! Umiesz grać w karty? Przyłączysz się do nas? Zagraj lepiej z kimś prawdziwym z Twojej Rodziny.\nNo dobrze, pochwalę Cię: Bułka była przepyszna. Też się poczęstowałem. Rozejrzyj się, ile tu jest siana! To mi coś przypomina... Tak! Koniecznie udaj się za mną w pewne miejsce! Jest pewien tajemniczy dół w zbożu! Tak! Chodź, spodoba Ci się! Dam Ci to teraz i wrzucimy to tam! Śmiało!",
        "Zapewniam Cię, że nigdzie indziej nie spotkasz takiego wyjątkowego dołu! Tu, wśród tych wspaniałych, kołyszących się łanów zbóż, to właśnie w tym miejscu masz szansę powiększać pojemność swojej skrzyni na siano. Wystarczy wrzucić trochę monet, drewna, całe swoje siano i już! Teraz zrobisz to aż dwa razy, sprawiając zatrzymanie się licznika na liczbie 60! A jeśli już o liczniku mowa, to obejrzyjmy Twój piękny żółty samochód!",
        "Chyba nikt nie ma takiego wspaniałego samochodu! I ten jego kolor świeżo wyklutych kurczaczków! No ale przed podróżą raz jeszcze wdepnij do kuchni. Tym razem wyciśnij sok ze świeżych malin, a potem wracaj i pojedziemy do miasta. Od tej pory po każdym naszym spotkaniu będziesz miał aż 4 paliwa na podróż do domu i na pole. Czekam w kuchni!",
        "Tak, ostatnie prace przy wyciskarce i nadszedł w końcu czas na opuszczenie domowych pieleszy i wypłynięcie na głęboką wodę, a raczej wyjechanie na szerokie drogi. Nieopodal znajduje się bardzo urocze miasteczko, do którego będziesz często jeździć. A jeszcze częściej przejeżdżać, o czym się przekonasz. Jest tam dobrze zorganizowana komunikacja autobusowa i jeszcze lepiej kolejowa. Na dobry początek pokażę Ci szkołę. Często ją odwiedzaj!",
        "Tak więc witaj w mieście! Wiem, że korci Cię, by wsiąść jak najszybciej do autobusu. (Ja przynajmniej tak miałem). Ale powolutku, poczekaj jeszcze. Na wszystko przyjdzie czas. Jeszcze się najeździsz, zobaczysz, obiecuję Ci to.\nA tymczasem zapraszam Cię do tej oto szkoły! Tu możesz się dokształcić m.in. przez trenowanie słówek z języków obcych. A przede wszystkim masz szansę zapoznać się z Czytaniami z bieżącego dnia. Skorzystaj z tej szansy!",
        "...",
        "Tak, chyba już nadszedł czas na pierwszą przejażdżkę autobusem. Od teraz po każdym spotkaniu przybędzie Ci też 5 biletów autobusowych. Zbieraj je, nie zaszkodzi Ci ich nadmiar. Mają nieograniczony termin ważności.\nA przy następnym przystanku znajduje się także interesujące miejsce, do którego warto zaglądać nie tylko ze względu na kolejne ruchome obrazki. Ale dalej niech powie Ci tamta pani.",
        "Witaj, moje Dziecko! Dobrze zrobił ten Kogut, przyprowadzając Cię tutaj. Często tu przychodź, by zagłębić się w interesującej lekturze, a jeszcze lepiej, gdy naprawdę często będziesz otwierać prawdziwe papierowe książki. Tak, to zdecydowanie lepiej będzie dla Twoich oczu. Twój pierzasty Przewodnik powiedział mi, że znajdziesz go w domu różnych zapachów i kolorowych napojów. Biedak miał pewnie na myśli aptekę... Jest przy następnym przystanku. Powodzenia w dalszych przygodach!",
        "O, jesteś w końcu. Dziwnie mi tutaj i jeszcze ten pan się ciągle ze mnie śmieje. Chcę wyjść stąd jak najszybciej, a tyle muszę Ci przekazać... Od teraz co spotkanie będziesz dostawać ode mnie także po 7 biletów na pociąg. Te także radzę Ci zbierać i nie martwić się ich nadmiarem. Tak więc oto ruszamy naprawdę w dalekie trasy. Zobaczysz też, że będzie trzeba się już naprawdę nabiegać, by mnie dogonić. Tak... Na początek znajdziesz mnie rozmawiającego z pewnym panem, który ma dużo do czynienia z piórami w swojej pracowni. Cześć!",
        "Odbyłem przed chwilą bardzo interesującą rozmowę i powiem Ci, że wcale się nie gniewam na tego pana, że tyle piór od nas bierze. Zobacz, ile tu wspaniałych dzieł. Ja też dam Ci solidny zestaw gęsich piór. A co, Wy chodzicie do fryzjerów, to i jemu nie wolno? Masz! Tak... Tak... Przytulnie tutaj i miło... Chyba potrzebuję się zdrzemnąć. Do zobaczenia!",
        "Nie hałasuj tak, pozwól mu spokojnie spać. Tu się naprawdę dobrze śpi. Tak... Wyspałem się chyba za wszystkie czasy. Widzisz, że tu też masz podpowiedź ze ściągawki. A te senne chmurki to jak baranki, jak owieczki. Znam pewnego pana, który chętnie rozdaje pieniądze właścicielom owieczek. Lecę!",
        "O, dotarłeś i tutaj! Z owieczkami to jest taki kłopot, że one są bardzo ładne, miłe i w ogóle, ale kompletnie nie słuchają tego, co do nich mówię! Ba! Nie zwracają na mnie zupełnie uwagi! Może dlatego, że owce słuchają tylko swojego pasterza? W każdym razie ja się zmęczyłem i zasłużyłem na mocną kawę. Przyjmij też to, o co wcale nie będzie tak łatwo później - wełnę z prawdziwej owcy!",
        "Właśnie tłumaczę temu poczciwemu człowiekowi, jak powinien właściwie uprawiać kawę, ale on - mam wrażenie - nie bardzo mnie słucha. U Ciebie ta kawa była taka pyszna, a tu zobacz, kiedy to w końcu ma wyrosnąć... No dobrze. Nie chce słuchać, jego strata. Ty sobie weź od niego gotową kawę, ja nie będę się tu niepotrzebnie gimnastykował przecież. Gimnastykować to ja się będę... To ja się będę... Już wiem, gdzie będę! Cześć!",
        "O, właśnie tego mi było potrzeba! Trochę intensywnych ćwiczeń dobrze zrobi każdemu, nieprawdaż? Pamiętaj o regularnych ćwiczeniach, najlepiej na świeżym powietrzu! Ach, gdyby tak wszyscy robili, co do nich należy... Znam miasto, gdzie wszyscy zajmują się różnymi bzdurami. No ale i tam trzeba czasem się wybrać... ",
        "Widzisz? To przykład człowieka, który niedawno miał tyle świetnych pomysłów. Był taki pomocny dla wielu ludzi. Czasem przyjeżdżam tu przypomnieć mu, że pieniądze to nie wszystko. Niech przypomina sobie czasy, kiedy dobrze się rozwijał. Kiedy lubił czytać dużo mądrych książek. Właśnie... czas teraz spotkać mądre dzieci, które wiedzą, jak dobrze korzystać z czasu wolnego! A teraz tyle dobrego, że wymogłem na nim pozwolenie na lepszy kurnik dla Ciebie.",
        "To bardzo istotne miejsce, zapamiętaj je. Prócz przypomnienia, że naprawdę warto czytać książki, raz dziennie otrzymasz tu naprawdę spory zastrzyk monet, cofając się jedynie o 2 obrazki w Twojej kolekcji. Właśnie, i ja czytałem zajmującą opowieść o dobrym gospodarzu, który miał swoją farmę nad morzem. Morze... Tak. Znam jedną całkiem fajną nadmorską knajpę, muszę koniecznie teraz ją odwiedzić. Czekam!",
        "Bardzo tu kulturalna i ekskluzywna obsługa. Powoli kończymy nasze spotkania, więc dobrze jest je zakończyć posiłkiem, nieprawdaż? A przypominam, że najlepsze posiłki są... w Twojej własnej kuchni! Utrwalmy sobie jeszcze gotowanie, dam Ci kilka składników, a Ty mi jeszcze przyrządzisz u siebie pyszny barszcz czerwony i upieczesz żytni chleb. Do zobaczenia!",
        "Nie ma jak w domu! Wszystko dobre, co się dobrze kończy. I my prawie już skończyliśmy naszą podróż przez te kilka miast, ale... mam jeszcze dla Ciebie jedną niespodziankę. Dostaniesz właśnie tyle drewna, by kupić od pewnego artysty 10 figurek drewnianych. No i bilet na pewien specjalny autobus!",
        "To miejsce na uboczu, niedoceniane. Właśnie w takich skromnych miejscach pracują bardzo utalentowani i skromni artyści. Nie muszą się afiszować na YouTubie czy innych TikTokach. To oni są klasą samą dla siebie. Radzę Ci, odwiedzaj czasem tego pana, a efekty jego pracy sprawią Ci dużo przyjemności, zobaczysz. I tak kończymy nasz przewodnik. Na koniec zajrzyj jeszcze do chłopca, który ewidentnie nie radzi sobie ze swoją lodówką na targowisku...",
        "Na pewno poznajesz tego dzielnego chłopca i jego muszelki.\nDziękuję Ci za wspólne pobieganie po zakątkach tej gry. Twa cierpliwość i wytrwałość zasługują na nagrodę. Życzę Ci powodzenia w grze. Prócz zysków w postaci uprawnych pól i wyczyszczonych drzew, do Twego gospodarstwa przybywają gąska, kaczka i krowa! To nie koniec, Twoja skrzynia na siano znacznie się zwiększyła i sporo w niej też już siana się znajduje. Ponadto jeden zakup siekiery da Ci spore możliwości działania. Cześć!",
        ""];
    public static readonly string[] GuzikOk = [ "No jasne!", "Pamiętam i biorę 3 siekiery.", "Spójrzmy obok.", "Biegnę!", "Oczywiście, lecę!", "Proszę, napij się więc też kawy.", "Czas na budowę gęsiarni!", "Dobrze, buduję, ale...", "Zobaczmy cebulę!", "Oczyszczę pole i idę.", "Pracuję na polu i lecę do rybaków!", "Do dzieła!", "Dajmy mu bułkę!", "Super! Nie mogę się doczekać!", "Wrzucone!", "O tak, napiję się pysznego soku!", "Do miasta!", "Oczywiście!", "", "Wsiadamy do autobusu! Hurra!", "Dziękuję! Do widzenia!", "Wsiadamy do pociągu nareszcie!", "Świetnie, fajne pióra!", "Do zobaczenia!", "Ta wełna jest wspaniała!", "Cześć!", "Jasna sprawa.", "Jedziemy do dzieci!", "Nad morze!", "Dobrze, chętnie Ci przygotuję, zapraszam!", "Jadę po figurki!", "Znowu na targowisko.", "Hurra dzięki!"];
    public static readonly string[] GuzikNo = ["Ale...", "Jeszcze się rozglądam...", "Spójrzmy jeszcze na rybki.", "Chwileczkę.", "Słucham??", "Kawa jeszcze niegotowa...", "Muszę pomyśleć...", "Ale...", "Odpocznijmy jeszcze...", "Ojej, ale jak to?", "Pomieszało mi się, daj mi chwilę...", "Czekaj, czekaj, zaraz...", "Ojej, ile tu różnych możliwości...", "Ile tu siana...", "Chwilę zaczekam...", "Popatrzę jeszcze na samochód.", "Wielka ta kuchnia...", "Jej...", "", "Ojej, daleko jedziemy?", "Duża ta biblioteka...", "Ale ja chcę się tu rozejrzeć...", "Ale tu ciekawie...", "Chrrr...", "Może pochodzę trochę po górach?", "Cześć?", "Może jeszcze poćwiczę.", "Dziwnie tu...", "Jakie ciekawe książki!", "Ach, fale morskie...", "Och dom...", "Ile tu ciekawych figurek!", "Ojej już koniec?"];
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
            14 => gracz.Przedmioty.First(p => p.Nazwa == "siano").Poziom == 2,
            15 => gracz.Przedmioty.First(p => p.Nazwa == "siano").Poziom == 3,
            16 => gracz.JestProduktP("malinaSok"),
            17 => true, 18 => true, 19 => true, 20 => true, 21 => true, 22 => true, 23 => true, 24 => true, 25 => true, 26 => true, 27 => true, 28 => true, 29 => true,
            30 => gracz.JestObiad("barszczCzerwony") && gracz.JestProduktP("zytoChleb"),
            31 => gracz.Statystyki.Figurki.Count >= 10, 32 => true,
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
            case 15:
                DajNarzedziaIPaliwo(gracz);
                gracz.Owoc("malina").Ilosc += 3;
                break;
            case 16:
                LepszePaliwo(gracz);
                gracz.ProduktP("malinaSok").Ilosc--;
                break;
            case 17: LepszePaliwo(gracz); break;
            case 18: LepszePaliwo(gracz); break;
            case 19: TezBusBilety(gracz); break;
            case 20: TezBusBilety(gracz); break;
            case 21: FullZestaw(gracz); break;
            case 22:
                FullZestaw(gracz);
                gracz.ProduktZ("gesPioro").Ilosc += 2;
                break;
            case 23: FullZestaw(gracz); break;
            case 24:
                FullZestaw(gracz);
                gracz.ProduktZ("owcaWelna").Ilosc++;
                break;
            case 25:
                FullZestaw(gracz);
                gracz.ZywnoscP("kawa").Ilosc++;
                break;
            case 26: FullZestaw(gracz); break;
            case 27:
                FullZestaw(gracz);
                gracz.Zwierzeta.First(z => z.Nazwa == "kura").MoznaUpgBudynek = true;
                break;
            case 28: FullZestaw(gracz); break;
            case 29:
                FullZestaw(gracz);
                gracz.Przedmiot("drewno").Ilosc += 2;
                gracz.Przedmiot("pustaButelka").Ilosc--;
                gracz.Przedmiot("pelnaButelka").Ilosc += 2;
                gracz.Warzywo("marchew").Ilosc++;
                gracz.Warzywo("burak").Ilosc++;
                gracz.Warzywo("cebula").Ilosc++;
                gracz.Warzywo("czosnek").Ilosc++;
                gracz.ZywnoscP("sol").Ilosc += 2;
                gracz.ProduktP("zytoMaka").Ilosc++;
                gracz.ProduktZ("gesSmalec").Ilosc++;
                break;
            case 30:
                FullZestaw(gracz);
                gracz.Przedmiot("drewno").Ilosc = 55;
                gracz.Statystyki.Bonusy.Add("biletAutobusTargowisko");
                gracz.Obiad("barszczCzerwony").Ilosc--;
                gracz.ProduktP("zytoChleb").Ilosc--;
                break;
            case 31: FullZestaw(gracz); break;
            case 32: 
                FullZestaw(gracz);
                gracz.Zwierze("ges").Ilosc++;
                gracz.Zwierze("krowa").Ilosc++;
                gracz.Zwierze("kaczka").Ilosc++;
                gracz.Przedmioty.First(p => p.Nazwa == "siano").Poziom = 5;
                gracz.Przedmiot("siano").Ilosc = 90;
                gracz.Przedmioty.First(p => p.Nazwa == "siekiera").Poziom = 8;
                gracz.Przedmiot("siekiera").Ilosc = 30;
                break;
        }
    }
    private static void FullZestaw(Gracz g)
    {
        TezBusBilety(g);
        g.Przedmiot("biletPociag").Ilosc += 7;
    }
    private static void TezBusBilety(Gracz g)
    {
        LepszePaliwo(g);
        g.Przedmiot("biletAutobus").Ilosc += 5;
    }
    private static void LepszePaliwo(Gracz g)
    {
        DajNarzedzie(g, "motyka");
        DajNarzedzie(g, "sekator");
        g.Paliwo.IloscPaliwa = 4;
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