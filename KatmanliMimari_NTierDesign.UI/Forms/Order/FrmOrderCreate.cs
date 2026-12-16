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

namespace KatmanliMimari_NTierDesign.UI.Forms.Order
{
    public partial class FrmOrderCreate : Form
    {
        public FrmOrderCreate()
        {
            InitializeComponent();
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            int EmployeeID = Cmb_EmployeeID.SelectedIndex;
            int ProductID = Cmb_ProductID.SelectedIndex;
            int Quantity = Convert.ToInt32(NUD_Quantity.Value);

            Cls_Order cls_Order = new Cls_Order();
            bool Answer = cls_Order.Save(EmployeeID, ProductID, Quantity);
            if (Answer == true)
            {
                MessageBox.Show("Sipariş başarıyla kaydedildi.");
            }
            else
            {
                MessageBox.Show("HATA!!! Sipariş kaydedilemedi...");
            }
        }
    }
}
