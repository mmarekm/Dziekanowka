namespace Dziekanowka.Mechanizm.Geografia
{
    public static class GeometriaGeografia
    {
        private const double MetrowNaStopien = 111320.0;
        public static double MetryWschodZachod(Punkt a, Punkt b)
        {
            double sredniaSzerokosc = (a.Y + b.Y) / 2;
            double radiany = sredniaSzerokosc * Math.PI / 180;
            return (b.X - a.X) * MetrowNaStopien * Math.Cos(radiany);
        }
        public static double MetryPolnocPoludnie(Punkt a, Punkt b) => (b.Y - a.Y) * MetrowNaStopien;
        public static double Odleglosc(Punkt a, Punkt b)
        {
            double x = MetryWschodZachod(a, b);
            double y = MetryPolnocPoludnie(a, b);
            return Math.Sqrt(x * x + y * y);
        }
    }
}