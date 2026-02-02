using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MekoPersonel
{
    public class Calisan_info
    {
        public Calisanlar Calisan { get; set; } //calisan Kaydı 
        public oneUser UserUI { get; set; }  //arayuzu
        public string CALISAN_NO { get; set; }  // CTOR ILE SET EDILIR
        public bool VarYok { get; set; } = false; //kalkacak

        public Calisan_info(Calisanlar _calisan)
        {
            Calisan = _calisan;
            CALISAN_NO = _calisan.CALISAN_NO;
        }
    }
}
