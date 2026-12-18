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

namespace KatmanliMimari_NTierDesign.UI.Forms.Category
{
    public partial class FrmCategoryRUD : Form
    {
        public FrmCategoryRUD()
        {
            InitializeComponent();
        }

        private void FrmCategoryRUD_Load(object sender, EventArgs e)
        {
            Cls_Category cls_Category = new Cls_Category();
            string CategoryList = cls_Category.Select();

            foreach (var item in CategoryList)
            {
                //Listwiev i kategorilerle dolduracağız
            }
        }
    }
}
