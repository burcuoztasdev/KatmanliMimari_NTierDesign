using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KatmanliMimari_NTierDesign.BusinessLayer
{
    public class Cls_Supplier
    {
        //save - yeni kayıt yapan metot
        //select - marka listesini getiren metot
        //update - güncelleme yapan metot
        //delete - silme yapan metot
        //eğer marka menüsünde başka sorgu yazılacak olursa bu class'ta metot yazacağız

        //markayı veritabanına kaydeden metot
        public string Save(string SupplierName)
        {
            try
            {
                //datalayer içindeki bağlantı metodunu kullanacak
                //gelen markayı veritabanına kaydetmeye çalışacak
                //insert into Suppliers ...
                //eğer kaydederse
                return "Başarılı";
                //eğer try içinde herhangi bir satırda hata alırsa catch e gidecek
            }
            catch (Exception)
            {
                return "Başarısız";

            }
        }


        //markayı veritabanından getiren metot
        public string Select()
        {
            try
            {
                //datalayer içindeki bağlantı metodunu kullanacak
                //select from Suppliers ...
                //eğer getirirse
                return "veritabanındaki markalar listesini döndürecek";
                //eğer try içinde herhangi bir satırda hata alırsa catch e gidecek
            }
            catch (Exception)
            {
                return "Başarısız";

            }
        }
    }
}
