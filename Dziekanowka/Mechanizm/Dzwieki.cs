using Plugin.Maui.Audio;
namespace Dziekanowka.Mechanizm
{
    public class Dzwieki
    {
        public static Dzwieki? Dzwiek { get; set; }
        private readonly IAudioManager audioManager;
        private IAudioPlayer? tloPlayer;
        private string? aktualnieGraneTlo;
        private int aktualnieGrajaceDzwieki = 0;
        private readonly object blokada = new object();
        public event Action? WideoPowitalneZakonczoneEvent;
        public Dzwieki(IAudioManager audioManager)
        {
            this.audioManager = audioManager;
        }
        private static bool JestLasem(EkranGry ekran)
        {
            var nazwa = ekran.ToString();
            return nazwa.Length > 3 && nazwa.StartsWith("Las") && nazwa.Substring(3).All(char.IsDigit);
        }
        public async Task GraTlo(EkranGry ekran)
        {
            var sciezka = ekran switch
            {
                EkranGry.Stajenny => "mp3/Tla/stajnia.mp3",
                EkranGry.DomWiatrolap or EkranGry.DomSalon or EkranGry.DomKuchnia or EkranGry.KawaPraca or EkranGry.DomSciagawka or EkranGry.DomSkrytka => "mp3/Tla/dom.mp3",
                EkranGry.PoleIntro or EkranGry.Pole1 or EkranGry.Pole2 or EkranGry.Sad1 or EkranGry.Sad2 => "mp3/Tla/poleIntro.mp3",
                EkranGry.SianoPlus => "mp3/Tla/zboze.mp3",
                EkranGry.AnimacjaTraktora or EkranGry.AnimacjaTraktoraPowrot or EkranGry.SamochodDoMiasta or EkranGry.SamochodDoDomu or EkranGry.AutobusJedzie or EkranGry.AutobusJedzie21 or EkranGry.AutobusJedzie22 or EkranGry.AutobusJedzie3 => "mp3/Tla/traktorJazda.mp3",
                EkranGry.Garaz or EkranGry.GarazGospodarczy => "mp3/Tla/garazgospodarczy.mp3",
                EkranGry.LasIntro => "mp3/Tla/las.mp3",
                var e when JestLasem(e) => "mp3/Tla/las.mp3",
                EkranGry.DomSlodkichBulek => "mp3/Tla/miejsceLas.mp3",
                EkranGry.SzkolaIntro => "mp3/Tla/szkola.mp3",
                EkranGry.SzkolaJezykiIntro or EkranGry.SzkolaJezykiPortier or EkranGry.SzkolaJezykiSlownik or EkranGry.SzkolaJezykiGry => "mp3/Tla/szkolajezyki.mp3",
                EkranGry.SzkolaMatematykaIntro or EkranGry.SzkolaMatematykaGry => "mp3/Tla/szkolamatematyka.mp3",
                EkranGry.SzkolaGeografiaMapa => "mp3/Tla/szkolageografia.mp3",
                EkranGry.BibliotekaIntro or EkranGry.BibliotekaCzytelnia or EkranGry.BibliotekaGaleria or EkranGry.WejscieDoGalerii or EkranGry.BibliotekaPani => "mp3/Tla/biblioteka.mp3",
                EkranGry.Stacja or EkranGry.PociagJedzie or EkranGry.PociagCzarnyDoTunelu or EkranGry.PociagCzarnyZTunelu or EkranGry.WjazdStacjaKopalnie => "mp3/Tla/kolej.mp3",
                EkranGry.GrzybyZnalezione or EkranGry.RybaZlowiona or EkranGry.UzyskanieObrazu or EkranGry.BonusZaOwce or EkranGry.DzieciCiekaweCiesza or EkranGry.BabciaDajeKwiaty or EkranGry.BiletWStodole or EkranGry.RzezbiarzWrecza => "mp3/Dzwieki/fanfaraKrotka.mp3",
                EkranGry.GarnekGotowanie or EkranGry.PatelniaSmazenie or EkranGry.PieczenieChleba or EkranGry.PieczenieCiasta or EkranGry.PieczenieWedliny or EkranGry.MaselnicaPraca or EkranGry.SerowarniaPraca or EkranGry.ZarnaPraca
                or EkranGry.PlatkarkaPraca or EkranGry.BeczkaPraca or EkranGry.MlynekPraca or EkranGry.WyciskarkaPraca or EkranGry.WinoMorskieDlaPlebana or EkranGry.SzyjeZPiorIFutra or EkranGry.SprzedajeTowarZGliny or EkranGry.SprzedajeTowarZTrzciny
                or EkranGry.SprzedajePozwolenieZwierza or EkranGry.RybacyKarmieni or EkranGry.BankierDziala => "mp3/Tla/akcjaSprawna.mp3",
                EkranGry.FanZdrowy or EkranGry.AutostopDoSerowLesnych or EkranGry.PrzystanekDoSerowLesnych or EkranGry.ZwierzPuszczaDoSerowLesnych or EkranGry.SeryLesne => "mp3/Tla/miastolesne.mp3",
                EkranGry.DomMleka or EkranGry.ManufakturaPiorIFuter => "mp3/Tla/miastobiale.mp3",
                EkranGry.KuchniaMorska or EkranGry.Molo or EkranGry.DoWyspyAlpaki => "mp3/Tla/miastomorskie.mp3",
                EkranGry.GorskiePlatki or EkranGry.OwceGorskie => "mp3/Tla/miastogorskie.mp3",
                EkranGry.DzieciCiekawe or EkranGry.WiesSurowkaKwiaty => "mp3/Tla/miastowiejskie.mp3",
                EkranGry.PotrzebaKawy or EkranGry.HodowcaKawy => "mp3/Tla/miastokawy.mp3",
                EkranGry.OczekujacyPiorIFuter or EkranGry.InfoMisjaSny => "mp3/Tla/miastosnow.mp3",
                EkranGry.PoSchodachDoOwczarza or EkranGry.MiastoChmurIntro => "mp3/Tla/miastochmur.mp3",
                EkranGry.TargowiskoBilety or EkranGry.TargowiskoGlina or EkranGry.TargowiskoTrzcina or EkranGry.AutobusTargowisko or EkranGry.TargowiskoSzemrane or EkranGry.TargowiskoNabial => "mp3/Tla/miastohandlu.mp3",
                EkranGry.Bank or EkranGry.Gielda or EkranGry.Ratusz or EkranGry.RatuszSentymentalny or EkranGry.RatuszUrzedyIntro => "mp3/Tla/miastopieniedzy.mp3",
                EkranGry.RatuszUrzadKury or EkranGry.UrzadKurAkceptuje => "mp3/Tla/kurnik.mp3",
                EkranGry.RatuszUrzadGesi or EkranGry.UrzadGesiAkceptuje => "mp3/Tla/gesiarnia.mp3",
                EkranGry.RatuszUrzadIndyka or EkranGry.UrzadIndykaAkceptuje => "mp3/Tla/indyczarnia.mp3",
                EkranGry.RatuszUrzadKaczki or EkranGry.UrzadKaczkiAkceptuje => "mp3/Tla/kacznik.mp3",
                EkranGry.OwczarzDaje or EkranGry.Owczarz => "mp3/Tla/owczarnia.mp3",
                EkranGry.PozwolenieKozy or EkranGry.DostanPozwolenieKozy => "mp3/Tla/koziarnia.mp3",
                EkranGry.GospodarzKrowy or EkranGry.CertyfikatKrowy => "mp3/Tla/obora.mp3",
                EkranGry.WyspaAlpaki or EkranGry.TaniecAlpaki => "mp3/Tla/alpakarium.mp3",
                EkranGry.AltruistaJaskiniowy => "mp3/Tla/stacjajaskinia.mp3",
                EkranGry.WyjazdStacjaKopalnie or EkranGry.WjazdKopalniaGliny or EkranGry.KopalniaGlinyWygrana => "mp3/Tla/stacjakopalnie.mp3",
                EkranGry.KopalniaGlinyPrzegrana => "mp3/Tla/kopalniagliny.mp3",
                EkranGry.LasRodzinaRybakow or EkranGry.PlynieNaWyspeTrzcin or EkranGry.KopalniaTrzcinyWygrana or EkranGry.KopalniaTrzcinyRemis => "mp3/Tla/lasjezioro.mp3",
                EkranGry.KopalniaTrzcinyPrzegrana => "mp3/Tla/kopalniatrzciny.mp3",
                EkranGry.RzezbiarzDrewno or EkranGry.DomSkrytkaFigurki => "mp3/Tla/drewnianaoaza.mp3",
                EkranGry.ChlopiecZje or EkranGry.KotZje or EkranGry.FanZdrowyRadosc or EkranGry.MlekoLeciWDomMleka or EkranGry.KuchniaPracuje or EkranGry.WniesionoBuleczke or EkranGry.LesneMyszyZjedza or EkranGry.ZjedzaPlatki or EkranGry.CiastoDlaStajennego
                or EkranGry.KlaunNalewaKawe or EkranGry.DoczekalPiorIFuter or EkranGry.ChlopiecStodolaOtrzymal or EkranGry.ZielarzDostal or EkranGry.LingwistaDostal or EkranGry.AltruistaJaskiniowyDaje or EkranGry.RatuszSentymentalnyDostal
                or EkranGry.RozbudowaZwierzynca or EkranGry.SianoPlusDziala => "mp3/Dzwieki/fanfara.mp3",
                EkranGry.CzyszczeniePola or EkranGry.CzyszczenieDrzewa or EkranGry.PtaszkiZjedza => null,
                _ => $"mp3/Tla/{ekran.ToString().ToLower()}.mp3"
            };
            
            if (sciezka == null) return;
            if (aktualnieGraneTlo == sciezka && tloPlayer != null && tloPlayer.IsPlaying) return;
            tloPlayer?.Stop();
            tloPlayer?.Dispose();
            var stream = await FileSystem.OpenAppPackageFileAsync(sciezka);
            tloPlayer = audioManager.CreatePlayer(stream);
            tloPlayer.Loop = true;
            tloPlayer.Play();
            aktualnieGraneTlo = sciezka;
        }
        public async Task GraDzwiek(string sciezka)
        {
            lock (blokada)
            {
                if (aktualnieGrajaceDzwieki >= 3) return;
                aktualnieGrajaceDzwieki++;
            }
            IAudioPlayer? player = null;
            try
            {
                var stream = await FileSystem.OpenAppPackageFileAsync(sciezka);
                player = audioManager.CreatePlayer(stream);
                var tcs = new TaskCompletionSource<bool>();
                player.PlaybackEnded += (s, e) => { tcs.TrySetResult(true); };
                player.Play();
                await tcs.Task;
            }
            catch { }
            finally
            {
                player?.Dispose();
                lock (blokada)
                {
                    aktualnieGrajaceDzwieki--;
                }
            }
        }
        public void ZakonczWidePowitalne()
        {
            WideoPowitalneZakonczoneEvent?.Invoke();
        }
    }
}