Kitap nutuk = new Kitap
{
    Ad = "nutuk",
    Yazar = "Mustafa Kemal",
    SayfaSayisi = 650,
    BasimTarihi = new DateTime(2025,11,11)
    

};


using AppDbContext Db = new AppDbContext();
Db.Kitaplar.Add(nutuk);
Db.SaveChanges();
Db.Kitaplar.Where(k=> k.SayfaSayisi>1000);

/* silme işleminde önce silincek datalar getirilmeli */
Kitap silincekk = Db.Kitaplar.Find(3);
Db.Kitaplar.Remove(silincekk);
Db.SaveChanges();




//var tumkitaplar = Db.Kitaplar.Where(k=>k.SayfaSayisi>100).ToList;