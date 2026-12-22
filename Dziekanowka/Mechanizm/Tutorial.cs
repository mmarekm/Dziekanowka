namespace Dziekanowka.Mechanizm;
public static class Tutorial
{
    public static EkranGry EkranTutoriala(int etap) => Ekrany[etap];
    private static readonly EkranGry[] Ekrany = [ EkranGry.Gospodarstwo, EkranGry.LasKarczowisko, EkranGry.Stodola ];
    public static readonly string[] Tresc = ["Witaj! Poznajesz mnie?\nCo za pytanie! Przecież każdego dnia, zanim tu pograsz, witam Cię swoim \"kukuryku\".\nMożesz już teraz zacząć grać po swojemu, ale ja...\nProponuję Ci podążać DOKŁADNIE za moimi radami, żebyś szybciej się rozwinął.\nNie martw się, kiedy się pogubisz, bo zawsze możesz zacząć rozgrywkę od nowa w salonie za szafką z grami. Oczywiście stracisz cały swój stan z wyjątkiem hasła i znów rozpoczniesz od pierwszego obrazka \"Srebrnego Krzesła\"...\n No ale my tu gadu-gadu, a tymczasem się rozejrzyj i czekam na Ciebie na polanie z rąbanym drewnem! Znajdziesz mnie?",
        "Udało Ci się znów mnie znaleźć? Dobrze.\nTo miejsce będziesz często odwiedzał.", "" ];
    public static readonly string[] GuzikOk = [ "No jasne!", "Idę, idę", "" ];
    public static readonly string[] GuzikNo = ["Ale...", "Zaraz...", "" ];
    public static bool WarunekOk(int etap, Gracz gracz) => etap switch {
            0 => true,
            1 => true,
            2 => true,
            _ => false };
    public static void WykonajFunkcje(int etap, Gracz gracz)
    {
        switch (etap)
        {
            case 0:
                break;
            case 1:
                break;
            case 2:
                break;
        }
    }
}