using KatmanliMimari_NTierDesign.BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KatmanliMimari_NTierDesign.UI.Forms.Supplier
{
    public partial class FrmSupplierRUD : Form
    {
        public FrmSupplierRUD()
        {
            InitializeComponent();
        }

        private void FrmSupplierRUD_Load(object sender, EventArgs e)
        {
            Cls_Supplier cls_Supplier = new Cls_Supplier();
            string SupplierList = cls_Supplier.Select();

            foreach (var item in SupplierList)
            {
                //Listwiev i markalarla dolduracağız
            }
        }
    }
}
