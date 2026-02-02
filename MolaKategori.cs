namespace MekoPersonel
{
    public enum MolaKategori
    {
        Mola = 1,
        YillikIzin = 2,
        MazeretIzni = 3,
        Gorevli = 4,
        GecKalma = 5,
    }

    public static class MolaKategoriHelper
    {
        public static string GetKategoriAdi(MolaKategori kategori)
        {
            switch (kategori)
            {
                case MolaKategori.Mola:
                    return "Mola";
                case MolaKategori.YillikIzin:
                    return "Yıllık İzin";
                case MolaKategori.MazeretIzni:
                    return "Mazeret İzni";
                case MolaKategori.Gorevli:
                    return "Görevli";
                case MolaKategori.GecKalma:
                    return "Geç Kalma";
                default:
                    return "Bilinmeyen";
            }
        }
    }
}
