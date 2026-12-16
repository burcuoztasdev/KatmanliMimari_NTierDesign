using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KatmanliMimari_NTierDesign.BusinessLayer
{
    public class Cls_Supplier
    {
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
    }
}
