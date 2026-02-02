using System;
using System.IO;
using System.Windows;

namespace MekoPersonel
{
    class Log
    {
        public Log(string mesaj)
        {
            try
            {
                string path = @"C:\Logfile";

                if (!Directory.Exists(path))
                {
                    Directory.CreateDirectory(path);
                }

                path += @"\" + "Personel" + "_" + Guid.NewGuid().ToString() + ".txt";
                StreamWriter dosya = new StreamWriter(path);
                dosya.WriteLine(mesaj.ToString());
                dosya.Close();
                dosya = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

    }
}
