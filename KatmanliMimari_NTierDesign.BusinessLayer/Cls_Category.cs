using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KatmanliMimari_NTierDesign.BusinessLayer
{
    public class Cls_Category
    {
        //save - yeni kayıt yapan metot
        //select - kategori listesini getiren metot
        //update - güncelleme yapan metot
        //delete - silme yapan metot
        //eğer kategori menüsünde başka sorgu yazılacak olursa bu class'ta metot yazacağız

        //kategoriyi veritabanına kaydeden metot
        public string Save(string CategoryName)
        {
            try
            {
                //datalayer içindeki bağlantı metodunu kullanacak
                //gelen kategoriyi veritabanına kaydetmeye çalışacak
                //eğer kaydederse
                return "Başarılı";
                //eğer try içinde herhangi bir satırda hata alırsa catch e gidecek
            }
            catch (Exception)
            {
                return "Başarısız";
                
            }
        }



        //kategorileri veritabanından getiren metot
        public string Select()
        {
            try
            {
                //datalayer içindeki bağlantı metodunu kullanacak
                //select * from Categories
                //eğer veritabanından visual stüdyoya getirirse
                return "veritabanındaki kategoriler listesini döndürecek";
                //eğer try içinde herhangi bir satırda hata alırsa catch e gidecek
            }
            catch (Exception)
            {
                return "Başarısız";

            }
        }
    }
}
