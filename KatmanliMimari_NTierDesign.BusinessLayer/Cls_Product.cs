using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KatmanliMimari_NTierDesign.BusinessLayer
{
    public class Cls_Product
    {

        //ürünü veritabanına kaydeden metot
        public bool Save(string ProductName, decimal UnitPrice, int UnitsInStock, int CategoryID, int SupplierID)
        {
            try
            {
                return true;
            }
            catch (Exception)
            {
                return false;

            }
        }

    }
}
