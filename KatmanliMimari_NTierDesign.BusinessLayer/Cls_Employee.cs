using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KatmanliMimari_NTierDesign.BusinessLayer
{
    public class Cls_Employee
    {

        //kullanıcıyı veritabanına kaydeden metot
        public byte Save(string EmployeeName)
        {
            try
            {
                return 1;
            }
            catch (Exception)
            {
                return 0;

            }
        }

    }
}
