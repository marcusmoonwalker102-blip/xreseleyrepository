using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Data;

namespace MekoPersonel
{
    public class calisan_data : INotifyPropertyChanged
    {
        private Calisanlar current_calisan;
        public Calisanlar Current_calisan
        {
            get { return current_calisan; }
            set { current_calisan = value; }
        }

        public DateTime Baslangic_Zamani { get; set; }
        public DateTime Bitis_Zamani { get; set; }
        
        public DateTime GunlukBaslangic { get; set; } = DateTime.MinValue;
        public DateTime GunlukBitis { get; set; } = DateTime.MinValue;

        private Dictionary<DateTime, MolaKategori> _kategoriHafizasi = new Dictionary<DateTime, MolaKategori>();


        private double _mesaiOncesiGenislik;
        public double MesaiOncesiGenislik
        {
            get => _mesaiOncesiGenislik;
            set { if (Math.Abs(_mesaiOncesiGenislik - value) > 0.0001) { _mesaiOncesiGenislik = value; OnPropertyChanged(); } }
        }

        private double _mesaiBitisX;
        public double MesaiBitisX
        {
            get => _mesaiBitisX;
            set { if (Math.Abs(_mesaiBitisX - value) > 0.0001) { _mesaiBitisX = value; OnPropertyChanged(); } }
        }

        private double _mesaiSonrasiGenislik;
        public double MesaiSonrasiGenislik
        {
            get => _mesaiSonrasiGenislik;
            set { if (Math.Abs(_mesaiSonrasiGenislik - value) > 0.0001) { _mesaiSonrasiGenislik = value; OnPropertyChanged(); } }
        }



        public void ctor_dataseource_olustur(List<TimeRecords> _kayitlari)
        {
            if (_kayitlari == null || _kayitlari.Count == 0) return;

            var temizKayitlar = TemizleArdisikKayitlar(_kayitlari);
            
            var ilkGiris = temizKayitlar.OrderBy(x => x.TARIH_SAAT).FirstOrDefault();
            if (ilkGiris?.TARIH_SAAT != null)
            {
                DateTime giris = ilkGiris.TARIH_SAAT.Value;
                DateTime gunTarih = giris.Date;
                
                if (giris.TimeOfDay < new TimeSpan(7, 0, 0))
                {
                    Baslangic_Zamani = gunTarih.AddHours(7);
                }
                else if (giris.TimeOfDay <= new TimeSpan(10, 0, 0))
                {
                    Baslangic_Zamani = giris;
                }
                else
                {
                    Baslangic_Zamani = gunTarih.AddHours(10);
                }

                Bitis_Zamani = Baslangic_Zamani.AddHours(9);
                DateTime maxCikis = gunTarih.AddHours(19);
                if (Bitis_Zamani > maxCikis)
                    Bitis_Zamani = maxCikis;
                
                if (giris.TimeOfDay > new TimeSpan(10, 25, 0))
                {
                    Bitis_Zamani = maxCikis;
                }
            }

            source_user_kayitlar = new ObservableCollection<TimeRecords>(temizKayitlar);
            
            var sonKayit = source_user_kayitlar.OrderByDescending(x => x.TARIH_SAAT).FirstOrDefault();
            Disarda = (sonKayit?.YON == "Cikis") ? 1 : -1;

            OnPropertyChanged(nameof(Baslangic_Zamani));
            OnPropertyChanged(nameof(Bitis_Zamani));
            HesaplaMolalar();
        }

        public List<TimeRecords> TemizleArdisikKayitlar(List<TimeRecords> kayitlar)
        {
            if (kayitlar == null || kayitlar.Count <= 1) return kayitlar;

            var sirali = kayitlar.OrderBy(x => x.TARIH_SAAT).ToList();
            var sonuc = new List<TimeRecords> { sirali[0] };

            for (int i = 1; i < sirali.Count; i++)
            {
                var onceki = sonuc.Last();
                var suanki = sirali[i];

                // Aynı yönde ardışık kayıt varsa sonrakini yok say
                if (suanki.YON == onceki.YON)
                {
                    continue;
                }
                sonuc.Add(suanki);
            }
            return sonuc;
        }

        private TimeRecords eklenecek;
        public TimeRecords Eklenecek
        {
            set
            {
                eklenecek = value;
                if (source_user_kayitlar != null && eklenecek != null)
                {
                    var sirali = source_user_kayitlar.OrderByDescending(x => x.TARIH_SAAT).ToList();
                    var sonKayit = sirali.FirstOrDefault();
                    
                    if (sonKayit != null && sonKayit.YON == eklenecek.YON)
                    {
                        // Aynı yönde kayıt, ekleme yapma (yok say)
                        return;
                    }

                    Disarda = (eklenecek.YON == "Cikis") ? 1 : -1;
                    source_user_kayitlar.Insert(0, eklenecek);
                    HesaplaMolalar();
                    OnPropertyChanged(nameof(source_user_kayitlar));
                }
            }
            get { return eklenecek; }
        }

        private ObservableCollection<TimeRecords> _source_user_kayitlar = new ObservableCollection<TimeRecords>();
        public ObservableCollection<TimeRecords> source_user_kayitlar
        {
            get { return _source_user_kayitlar; }
            set
            {
                if (_source_user_kayitlar != value)
                {
                    _source_user_kayitlar = value ?? new ObservableCollection<TimeRecords>();
                    view_user_kayitlar = (ListCollectionView)CollectionViewSource.GetDefaultView(_source_user_kayitlar);
                    OnPropertyChanged();
                }
            }
        }

        private ListCollectionView _view_user_kayitlar;
        public ListCollectionView view_user_kayitlar
        {
            get { return _view_user_kayitlar; }
            set
            {
                if (_view_user_kayitlar != value)
                {
                    _view_user_kayitlar = value;
                    if (_view_user_kayitlar != null)
                    {
                        _view_user_kayitlar.SortDescriptions.Clear();
                        _view_user_kayitlar.SortDescriptions.Add(new SortDescription("TARIH_SAAT", ListSortDirection.Descending));
                    }
                    OnPropertyChanged();
                }
            }
        }

        private ObservableCollection<mola> _molalar = new ObservableCollection<mola>();
        public ObservableCollection<mola> Molalar
        {
            get { return _molalar; }
            set
            {
                _molalar = value ?? new ObservableCollection<mola>();
                OnPropertyChanged();
            }
        }

        public void HesaplaMolalar()
        {
            var records = source_user_kayitlar
                .Where(r => r.TARIH_SAAT.HasValue)
                .OrderBy(r => r.TARIH_SAAT.Value)
                .ToList();

            if (records.Count == 0)
            {
                if (Molalar.Count > 0) Molalar.Clear();
                UpdateMolaTotals();
                return;
            }

            var gunTarih = records.First().TARIH_SAAT.Value.Date;
            var lunchStart = gunTarih.AddHours(12).AddMinutes(30);
            var lunchEnd = gunTarih.AddHours(13).AddMinutes(30);

            List<mola> yeniMolaListesi = new List<mola>();

            var ilkGiris = records.FirstOrDefault(x => x.YON == "Giris");
            if (ilkGiris != null && ilkGiris.TARIH_SAAT.Value.TimeOfDay > new TimeSpan(10, 0, 0))
            {
                DateTime onSaat = gunTarih.AddHours(10);
                DateTime girisSaat = ilkGiris.TARIH_SAAT.Value;
                var gecMola = new mola(onSaat) 
                { 
                    mola_bitis = girisSaat, 
                    Mola_Fark_sn = (girisSaat - onSaat).TotalSeconds,
                    Kategori = MolaKategori.GecKalma
                };
                yeniMolaListesi.Add(gecMola);
            }

            for (int i = 0; i < records.Count - 1; i++)
            {
                if (records[i].YON == "Cikis" && records[i + 1].YON == "Giris")
                {
                    AddMolaIntervalsToList(records[i].TARIH_SAAT.Value, records[i + 1].TARIH_SAAT.Value, lunchStart, lunchEnd, yeniMolaListesi);
                }
            }

            var sonKayit = records.LastOrDefault();
            if (sonKayit?.YON == "Cikis" && sonKayit.TARIH_SAAT.HasValue)
            {
                DateTime acikBaslangic = sonKayit.TARIH_SAAT.Value;
                DateTime simdi = DateTime.Now;

                if (acikBaslangic >= lunchStart && acikBaslangic < lunchEnd) acikBaslangic = lunchEnd;

                if (acikBaslangic < simdi)
                {
                    var acikMola = new mola(acikBaslangic);
                    if (_kategoriHafizasi.ContainsKey(acikBaslangic)) acikMola.Kategori = _kategoriHafizasi[acikBaslangic];

                    bool mesaiBitti = simdi >= Bitis_Zamani;
                    if (mesaiBitti)
                    {
                        // Mesai bitiminde otomatik kapatılan 0sn molaları engelle
                        if (acikBaslangic < Bitis_Zamani)
                        {
                            acikMola.mola_bitis = Bitis_Zamani;
                            acikMola.Mola_Fark_sn = (Bitis_Zamani - acikBaslangic).TotalSeconds;
                            if (acikMola.Mola_Fark_sn > 0)
                                yeniMolaListesi.Add(acikMola);
                        }
                    }
                    else
                    {
                        acikMola.mola_bitis = null;
                        acikMola.Mola_Fark_sn = (simdi - acikBaslangic).TotalSeconds;
                        yeniMolaListesi.Add(acikMola);
                    }
                }
            }

            SyncMolaCollection(yeniMolaListesi);
            UpdateMolaTotals();
        }

        private void AddMolaIntervalsToList(DateTime start, DateTime end, DateTime lunchStart, DateTime lunchEnd, List<mola> list)
        {
            if ((end - start).TotalSeconds <= 1) return; // 1 saniyeden kısa molaları yok say

            DateTime effectiveStart = start >= lunchStart && start < lunchEnd ? lunchEnd : start;
            DateTime effectiveEnd = end > lunchStart && end <= lunchEnd ? lunchStart : end;

            if (start < lunchStart && effectiveEnd > start)
            {
                DateTime p1End = end < lunchStart ? end : lunchStart;
                if (p1End > start)
                {
                    var m = new mola(start) { mola_bitis = p1End, Mola_Fark_sn = (p1End - start).TotalSeconds };
                    if (_kategoriHafizasi.ContainsKey(start)) m.Kategori = _kategoriHafizasi[start];
                    if (m.Mola_Fark_sn > 0) list.Add(m);
                }
            }

            if (end > lunchEnd && effectiveStart < end)
            {
                DateTime p2Start = start > lunchEnd ? start : lunchEnd;
                if (end > p2Start)
                {
                    var m = new mola(p2Start) { mola_bitis = end, Mola_Fark_sn = (end - p2Start).TotalSeconds };
                    if (_kategoriHafizasi.ContainsKey(p2Start)) m.Kategori = _kategoriHafizasi[p2Start];
                    if (m.Mola_Fark_sn > 0) list.Add(m);
                }
            }
        }

        private void SyncMolaCollection(List<mola> yeniList)
        {
            if (Molalar.Count != yeniList.Count)
            {
                Molalar.Clear();
                foreach (var m in yeniList) Molalar.Add(m);
            }
            else
            {
                for (int i = 0; i < yeniList.Count; i++)
                {
                    if (Molalar[i].mola_bitis != yeniList[i].mola_bitis)
                        Molalar[i].mola_bitis = yeniList[i].mola_bitis;

                    if (Math.Abs(Molalar[i].Mola_Fark_sn - yeniList[i].Mola_Fark_sn) > 0.1)
                        Molalar[i].Mola_Fark_sn = yeniList[i].Mola_Fark_sn;

                    if (Molalar[i].mola_baslangic == yeniList[i].mola_baslangic)
                    {
                        if (_kategoriHafizasi.ContainsKey(Molalar[i].mola_baslangic))
                        {
                            if (Molalar[i].Kategori != _kategoriHafizasi[Molalar[i].mola_baslangic])
                                Molalar[i].Kategori = _kategoriHafizasi[Molalar[i].mola_baslangic];
                        }
                        else if (yeniList[i].Kategori == MolaKategori.GecKalma)
                        {
                            Molalar[i].Kategori = MolaKategori.GecKalma;
                        }
                    }
                }
            }
        }

        public void SetMolaKategori(mola m, MolaKategori kat)
        {
            if (m == null) return;
            _kategoriHafizasi[m.mola_baslangic] = kat;
            m.Kategori = kat;
            UpdateMolaTotals();
        }

        public void UpdateMolaTotals()
        {
            var normalMolaSn = Molalar.Where(m => m.Kategori == MolaKategori.Mola).Sum(m => m.Mola_Fark_sn);
            MolaSuresi = TimeSpan.FromSeconds(normalMolaSn);
            
            var yis = YillikIzinSuresi = TimeSpan.FromSeconds(Molalar.Where(m => m.Kategori == MolaKategori.YillikIzin).Sum(m => m.Mola_Fark_sn));
            var mis = MazeretIzniSuresi = TimeSpan.FromSeconds(Molalar.Where(m => m.Kategori == MolaKategori.MazeretIzni).Sum(m => m.Mola_Fark_sn));
            var gs = GorevliSuresi = TimeSpan.FromSeconds(Molalar.Where(m => m.Kategori == MolaKategori.Gorevli).Sum(m => m.Mola_Fark_sn));
            var gks = GecKalmaSuresiMola = TimeSpan.FromSeconds(Molalar.Where(m => m.Kategori == MolaKategori.GecKalma).Sum(m => m.Mola_Fark_sn));

            if (Baslangic_Zamani != DateTime.MinValue)
            {
                DateTime simdi = DateTime.Now;
                var records = source_user_kayitlar.OrderBy(x => x.TARIH_SAAT).ToList();
                var ilkGirisKaydi = records.FirstOrDefault(x => x.YON == "Giris");
                DateTime gercekGiris = ilkGirisKaydi?.TARIH_SAAT ?? Baslangic_Zamani;
                
                GecKalmaSuresi = TimeSpan.Zero;
                
                TimeSpan fazla_calisma = TimeSpan.Zero;
                foreach(var rec in records.Where(x => x.YON == "Giris"))
                {
                    int idx = records.IndexOf(rec);
                    DateTime g = rec.TARIH_SAAT.Value;
                    DateTime c = (idx + 1 < records.Count && records[idx+1].YON == "Cikis") ? records[idx+1].TARIH_SAAT.Value : simdi;
                    
                    if (g < Baslangic_Zamani)
                    {
                        DateTime endOfEarly = c < Baslangic_Zamani ? c : Baslangic_Zamani;
                        fazla_calisma += (endOfEarly - g);
                    }
                    if (c > Bitis_Zamani)
                    {
                        DateTime startOfLate = g > Bitis_Zamani ? g : Bitis_Zamani;
                        fazla_calisma += (c - startOfLate);
                    }
                }
                FazlaCalismaSuresi = fazla_calisma;
                
                DateTime gunTarih = Baslangic_Zamani.Date;
                DateTime lunchStart = gunTarih.AddHours(12).AddMinutes(30);
                DateTime lunchEnd = gunTarih.AddHours(13).AddMinutes(30);
                
                DateTime calculationEnd = simdi > Bitis_Zamani ? Bitis_Zamani : simdi;
                double totalSecondsInRange = (calculationEnd - Baslangic_Zamani).TotalSeconds;
                
                if (Baslangic_Zamani < lunchEnd && calculationEnd > lunchStart)
                {
                    DateTime overlapStart = Baslangic_Zamani > lunchStart ? Baslangic_Zamani : lunchStart;
                    DateTime overlapEnd = calculationEnd < lunchEnd ? calculationEnd : lunchEnd;
                    totalSecondsInRange -= (overlapEnd - overlapStart).TotalSeconds;
                }

                double molaCikarilacak = Math.Max(0, normalMolaSn - 1800);
                double calismaSnesi = totalSecondsInRange - molaCikarilacak - yis.TotalSeconds - mis.TotalSeconds - gs.TotalSeconds - gks.TotalSeconds;
                
                if (calismaSnesi < 0) calismaSnesi = 0;
                if (calismaSnesi > 28800) calismaSnesi = 28800;
                
                CalismaSuresi = TimeSpan.FromSeconds(calismaSnesi);
                MolaLimitAsildi = normalMolaSn > 1800;
            }
            HesaplaProgressSegments();
        }

        public class mola : INotifyPropertyChanged
        {
            public mola(DateTime baslangic)
            {
                mola_baslangic = baslangic;
                _kategori = MolaKategori.Mola;
            }
            public DateTime mola_baslangic { get; set; }

            private DateTime? _mola_bitis;
            public DateTime? mola_bitis
            {
                get => _mola_bitis;
                set { if (_mola_bitis != value) { _mola_bitis = value; OnPropertyChanged(); } }
            }

            private MolaKategori _kategori;
            public MolaKategori Kategori
            {
                get => _kategori;
                set
                {
                    if (_kategori != value)
                    {
                        _kategori = value;
                        OnPropertyChanged();
                        OnPropertyChanged(nameof(KategoriAdi));
                    }
                }
            }

            public string KategoriAdi => MolaKategoriHelper.GetKategoriAdi(Kategori);

            private double _mola_Fark_sn;
            public double Mola_Fark_sn
            {
                get => _mola_Fark_sn;
                set
                {
                    if (Math.Abs(_mola_Fark_sn - value) > 0.001)
                    {
                        _mola_Fark_sn = value;
                        OnPropertyChanged();
                    }
                }
            }

            public event PropertyChangedEventHandler PropertyChanged;
            protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        private double _molaToplamSn;
        public double MolaToplamSn
        {
            get => _molaToplamSn;
            set { if (Math.Abs(_molaToplamSn - value) > 0.001) { _molaToplamSn = value; OnPropertyChanged(); OnPropertyChanged(nameof(MolaLimitAsildi)); } }
        }

        private bool _molaLimitAsildi = false;
        public bool MolaLimitAsildi 
        { 
            get => _molaLimitAsildi;
            set { if (_molaLimitAsildi != value) { _molaLimitAsildi = value; OnPropertyChanged(); } }
        }

        private double _molayuzde;
        public double MolaYuzde
        {
            get => _molayuzde;
            set { if (Math.Abs(_molayuzde - value) > 0.0001) { _molayuzde = value; OnPropertyChanged(); } }
        }

        private TimeSpan _molaSuresi = TimeSpan.Zero;
        public TimeSpan MolaSuresi
        {
            get => _molaSuresi;
            set
            {
                _molaSuresi = value;
                MolaToplamSn = _molaSuresi.TotalSeconds;
                StrmolaSuresi = _molaSuresi.ToString(@"hh\:mm\:ss");
                MolaYuzde = (MolaToplamSn / 1800.0) * 100.0;
                OnPropertyChanged();
            }
        }

        private string strmolaSuresi = "00:00:00";
        public string StrmolaSuresi
        {
            get => strmolaSuresi;
            set { if (strmolaSuresi != value) { strmolaSuresi = value; OnPropertyChanged(); } }
        }

        private string _strYillikIzinSuresi = "00:00:00";
        public string StrYillikIzinSuresi
        {
            get => _strYillikIzinSuresi;
            set { if (_strYillikIzinSuresi != value) { _strYillikIzinSuresi = value; OnPropertyChanged(); } }
        }
        public TimeSpan YillikIzinSuresi { set { StrYillikIzinSuresi = value.ToString(@"hh\:mm\:ss"); } }

        private string _strMazeretIzniSuresi = "00:00:00";
        public string StrMazeretIzniSuresi
        {
            get => _strMazeretIzniSuresi;
            set { if (_strMazeretIzniSuresi != value) { _strMazeretIzniSuresi = value; OnPropertyChanged(); } }
        }
        public TimeSpan MazeretIzniSuresi { set { StrMazeretIzniSuresi = value.ToString(@"hh\:mm\:ss"); } }

        private string _strGorevliSuresi = "00:00:00";
        public string StrGorevliSuresi
        {
            get => _strGorevliSuresi;
            set { if (_strGorevliSuresi != value) { _strGorevliSuresi = value; OnPropertyChanged(); } }
        }
        public TimeSpan GorevliSuresi { set { StrGorevliSuresi = value.ToString(@"hh\:mm\:ss"); } }

        private string _strGecKalmaSuresiMola = "00:00:00";
        public string StrGecKalmaSuresiMola
        {
            get => _strGecKalmaSuresiMola;
            set { if (_strGecKalmaSuresiMola != value) { _strGecKalmaSuresiMola = value; OnPropertyChanged(); } }
        }
        public TimeSpan GecKalmaSuresiMola { set { StrGecKalmaSuresiMola = value.ToString(@"hh\:mm\:ss"); } }

        private string _strCalismaSuresi = "00:00:00";
        public string StrCalismaSuresi
        {
            get => _strCalismaSuresi;
            set { if (_strCalismaSuresi != value) { _strCalismaSuresi = value; OnPropertyChanged(); } }
        }

        private double _calismaYuzde;
        public double CalismaYuzde
        {
            get => _calismaYuzde;
            set { if (Math.Abs(_calismaYuzde - value) > 0.0001) { _calismaYuzde = value; OnPropertyChanged(); } }
        }

        private TimeSpan _calismaSuresi = TimeSpan.Zero;
        public TimeSpan CalismaSuresi 
        { 
            get => _calismaSuresi;
            set 
            { 
                _calismaSuresi = value;
                StrCalismaSuresi = value.ToString(@"hh\:mm\:ss");
                CalismaYuzde = (value.TotalSeconds / 28800.0) * 100.0;
                OnPropertyChanged();
            } 
        }
        
        private string _strGecKalmaSuresi = "00:00:00";
        public string StrGecKalmaSuresi
        {
            get => _strGecKalmaSuresi;
            set { if (_strGecKalmaSuresi != value) { _strGecKalmaSuresi = value; OnPropertyChanged(); } }
        }
        
        private TimeSpan _gecKalmaSuresi = TimeSpan.Zero;
        public TimeSpan GecKalmaSuresi
        {
            get => _gecKalmaSuresi;
            set
            {
                _gecKalmaSuresi = value;
                StrGecKalmaSuresi = value.ToString(@"hh\:mm\:ss");
                OnPropertyChanged();
            }
        }
        
        private string _strFazlaCalismaSuresi = "00:00:00";
        public string StrFazlaCalismaSuresi
        {
            get => _strFazlaCalismaSuresi;
            set { if (_strFazlaCalismaSuresi != value) { _strFazlaCalismaSuresi = value; OnPropertyChanged(); } }
        }
        
        private TimeSpan _fazlaCalismaSuresi = TimeSpan.Zero;
        public TimeSpan FazlaCalismaSuresi
        {
            get => _fazlaCalismaSuresi;
            set
            {
                _fazlaCalismaSuresi = value;
                StrFazlaCalismaSuresi = value.ToString(@"hh\:mm\:ss");
                OnPropertyChanged();
            }
        }

        private bool _sec = false;
        public bool Sec
        {
            get => _sec;
            set { if (_sec != value) { _sec = value; OnPropertyChanged(); } }
        }

        private int _disarda = 0;
        public int Disarda
        {
            get => _disarda;
            set { if (_disarda != value) { _disarda = value; OnPropertyChanged(); } }
        }

        private double _yuzde;
        public double Yuzde
        {
            get => _yuzde;
            set { if (Math.Abs(_yuzde - value) > 0.0001) { _yuzde = value; OnPropertyChanged(); } }
        }
        
        private double _progressBarGenislik = 100;
        public double ProgressBarGenislik
        {
            get => _progressBarGenislik;
            set { if (Math.Abs(_progressBarGenislik - value) > 0.0001) { _progressBarGenislik = value; OnPropertyChanged(); HesaplaProgressSegments(); } }
        }
        
        private double _oglenArasiBaslangicX;
        public double OglenArasiBaslangicX
        {
            get => _oglenArasiBaslangicX;
            set { if (Math.Abs(_oglenArasiBaslangicX - value) > 0.0001) { _oglenArasiBaslangicX = value; OnPropertyChanged(); } }
        }
        
        private double _oglenArasiGenislik;
        public double OglenArasiGenislik
        {
            get => _oglenArasiGenislik;
            set { if (Math.Abs(_oglenArasiGenislik - value) > 0.0001) { _oglenArasiGenislik = value; OnPropertyChanged(); } }
        }

        private double _bitisCizgisiX;
        public double BitisCizgisiX
        {
            get => _bitisCizgisiX;
            set { if (Math.Abs(_bitisCizgisiX - value) > 0.0001) { _bitisCizgisiX = value; OnPropertyChanged(); } }
        }
        
        private ObservableCollection<ProgressSegment> _calismaSegments = new ObservableCollection<ProgressSegment>();
        public ObservableCollection<ProgressSegment> CalismaSegments
        {
            get => _calismaSegments;
            set { _calismaSegments = value; OnPropertyChanged(); }
        }
        
        private ObservableCollection<ProgressSegment> _molaSegments = new ObservableCollection<ProgressSegment>();
        public ObservableCollection<ProgressSegment> MolaSegments
        {
            get => _molaSegments;
            set { _molaSegments = value; OnPropertyChanged(); }
        }
        
        public class ProgressSegment : INotifyPropertyChanged
        {
            private double _x;
            public double X
            {
                get => _x;
                set { if (Math.Abs(_x - value) > 0.0001) { _x = value; OnPropertyChanged(); } }
            }
            
            private double _genislik;
            public double Genislik
            {
                get => _genislik;
                set { if (Math.Abs(_genislik - value) > 0.0001) { _genislik = value; OnPropertyChanged(); } }
            }
            
            public event PropertyChangedEventHandler PropertyChanged;
            protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }
        
        public void HesaplaProgressSegments()
        {
            if (ProgressBarGenislik <= 0) return;

            // Görsel pencere: 07:00 - 19:00 (12 Saat)
            DateTime visualStart = Baslangic_Zamani.Date.AddHours(7);
            DateTime visualEnd = Baslangic_Zamani.Date.AddHours(19);

            DateTime simdi = DateTime.Now;
            double toplamSaniye = (visualEnd - visualStart).TotalSeconds;
            if (toplamSaniye <= 0) return;

            double pixelPerSecond = ProgressBarGenislik / toplamSaniye;

            // --- 1. MESAI ÖNCESİ (07:00'den personelin Baslangic_Zamani'na kadar olan kısım) ---
            if (Baslangic_Zamani > visualStart)
            {
                double farkSn = (Baslangic_Zamani - visualStart).TotalSeconds;
                MesaiOncesiGenislik = farkSn * pixelPerSecond;
            }
            else { MesaiOncesiGenislik = 0; }

            // --- 2. ÖĞLEN ARASI (12:30 - 13:30) ---
            DateTime oglenBaslangic = visualStart.Date.AddHours(12).AddMinutes(30);
            DateTime oglenBitis = visualStart.Date.AddHours(13).AddMinutes(30);

            if (oglenBaslangic >= visualStart && oglenBaslangic < visualEnd)
            {
                double oglenBasX = (oglenBaslangic - visualStart).TotalSeconds * pixelPerSecond;
                double oglenBitX = (oglenBitis - visualStart).TotalSeconds * pixelPerSecond;
                OglenArasiBaslangicX = oglenBasX;
                OglenArasiGenislik = oglenBitX - oglenBasX;
            }

            // --- 3. MESAI SONRASI (Personelin Bitis_Zamani'ndan 19:00'a kadar olan kısım) ---
            if (Bitis_Zamani < visualEnd)
            {
                double bitisX = (Bitis_Zamani - visualStart).TotalSeconds * pixelPerSecond;
                MesaiBitisX = bitisX; // Gri alanın başlayacağı X koordinatı
                MesaiSonrasiGenislik = ProgressBarGenislik - bitisX;
            }
            else
            {
                MesaiBitisX = ProgressBarGenislik;
                MesaiSonrasiGenislik = 0;
            }

            // --- 4. BİTİŞ ÇİZGİSİ (Turuncu Çizgi) ---
            if (Bitis_Zamani >= visualStart && Bitis_Zamani <= visualEnd)
            {
                BitisCizgisiX = (Bitis_Zamani - visualStart).TotalSeconds * pixelPerSecond;
            }

            CalismaSegments.Clear();
            MolaSegments.Clear();
            
            var kayitlar = source_user_kayitlar.Where(r => r.TARIH_SAAT.HasValue).OrderBy(r => r.TARIH_SAAT.Value).ToList();
            if (kayitlar.Count == 0) return;
            
            for (int i = 0; i < kayitlar.Count; i++)
            {
                if (kayitlar[i].YON == "Giris")
                {
                    DateTime giris = kayitlar[i].TARIH_SAAT.Value;
                    DateTime cikis;
                    
                    if (i + 1 < kayitlar.Count && kayitlar[i + 1].YON == "Cikis")
                    {
                        cikis = kayitlar[i + 1].TARIH_SAAT.Value;
                    }
                    else
                    {
                        cikis = simdi;
                    }
                    
                    AddCalismaSegment(giris, cikis, oglenBaslangic, oglenBitis, visualStart, pixelPerSecond);
                }
            }
            
            foreach (var mola in Molalar.Where(m => m.Kategori == MolaKategori.Mola))
            {
                DateTime molaBaslangic = mola.mola_baslangic;
                DateTime molaBitis = mola.mola_bitis ?? simdi;
                
                AddMolaSegment(molaBaslangic, molaBitis, oglenBaslangic, oglenBitis, visualStart, pixelPerSecond);
            }
        }
        
        private void AddCalismaSegment(DateTime baslangic, DateTime bitis, DateTime oglenBas, DateTime oglenBit, DateTime visualStart, double pixelPerSecond)
        {
            DateTime visualEnd = visualStart.AddHours(12);
            
            if (baslangic >= bitis || baslangic >= visualEnd || bitis <= visualStart) return;
            
            DateTime effectiveStart = baslangic < visualStart ? visualStart : baslangic;
            DateTime effectiveBitis = bitis > visualEnd ? visualEnd : bitis;

            if (effectiveStart < oglenBas && effectiveBitis > effectiveStart)
            {
                DateTime segmentBitis = (effectiveBitis < oglenBas) ? effectiveBitis : oglenBas;
                double x = (effectiveStart - visualStart).TotalSeconds * pixelPerSecond;
                double genislik = (segmentBitis - effectiveStart).TotalSeconds * pixelPerSecond;
                
                if (genislik > 0 && x >= 0)
                    CalismaSegments.Add(new ProgressSegment { X = x, Genislik = genislik });
            }
            
            if (effectiveBitis > oglenBit)
            {
                DateTime segmentBaslangic = (effectiveStart > oglenBit) ? effectiveStart : oglenBit;
                if (effectiveBitis > segmentBaslangic)
                {
                    double x = (segmentBaslangic - visualStart).TotalSeconds * pixelPerSecond;
                    double genislik = (effectiveBitis - segmentBaslangic).TotalSeconds * pixelPerSecond;
                    
                    if (genislik > 0 && x >= 0)
                        CalismaSegments.Add(new ProgressSegment { X = x, Genislik = genislik });
                }
            }
        }
        
        private void AddMolaSegment(DateTime baslangic, DateTime bitis, DateTime oglenBas, DateTime oglenBit, DateTime visualStart, double pixelPerSecond)
        {
            DateTime visualEnd = visualStart.AddHours(12);
            
            if (baslangic >= bitis || baslangic >= visualEnd || bitis <= visualStart) return;

            DateTime effectiveStart = baslangic < visualStart ? visualStart : baslangic;
            DateTime effectiveBitis = bitis > visualEnd ? visualEnd : bitis;
            
            if (effectiveStart < oglenBas && effectiveBitis > effectiveStart)
            {
                DateTime segmentBitis = (effectiveBitis < oglenBas) ? effectiveBitis : oglenBas;
                double x = (effectiveStart - visualStart).TotalSeconds * pixelPerSecond;
                double genislik = (segmentBitis - effectiveStart).TotalSeconds * pixelPerSecond;
                
                if (genislik > 0 && x >= 0)
                    MolaSegments.Add(new ProgressSegment { X = x, Genislik = genislik });
            }
            
            if (effectiveBitis > oglenBit)
            {
                DateTime segmentBaslangic = (effectiveStart > oglenBit) ? effectiveStart : oglenBit;
                if (effectiveBitis > segmentBaslangic)
                {
                    double x = (segmentBaslangic - visualStart).TotalSeconds * pixelPerSecond;
                    double genislik = (effectiveBitis - segmentBaslangic).TotalSeconds * pixelPerSecond;
                    
                    if (genislik > 0 && x >= 0)
                        MolaSegments.Add(new ProgressSegment { X = x, Genislik = genislik });
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
