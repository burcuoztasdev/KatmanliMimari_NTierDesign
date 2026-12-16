using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KatmanliMimari_NTierDesign.BusinessLayer
{
    public class Cls_Order
    {

        //siparişi veritabanına kaydeden metot
        public bool Save(int EmployeeID, int ProductID, int Quantity)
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
