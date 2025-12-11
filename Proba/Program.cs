namespace Proba
{
    internal class Program
    {
        static void Main(string[] args)
        {
            KonyvDbContext ctx = new KonyvDbContext();
            ctx.Konyvek.Add(new Konyv("Vuk", "Fekete István", 215));
            ctx.Konyvek.Add(new Konyv("Kele", "Fekete István", 355));
            ctx.Konyvek.Add(new Konyv("Egri Csillagok", "Gárdonyi Géza", 587));
            ctx.Konyvek.Add(new Konyv("A Pál utcai fiúk", "Molnár Ferenc", 298));
            ctx.Konyvek.Add(new Konyv("Tüskevár", "Fekete István", 223));
            ctx.Konyvek.Add(new Konyv("Légy jó mindhalálig", "Móricz Zsigmond", 312));
            ctx.Konyvek.Add(new Konyv("Az arany ember", "Jókai Mór", 412));
            ctx.Konyvek.Add(new Konyv("A kőszívű ember fiai", "Jókai Mór", 389));
            ctx.Konyvek.Add(new Konyv("A kis herceg", "Saint-Exupéry", 142));
            ctx.SaveChanges();

            var vastag = ctx.Konyvek.Where(x => x.Oldalszam > 400);
            Console.WriteLine(vastag.ElementAt(0).Cim);
        }
    }
}
