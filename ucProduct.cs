using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RX_Store
{
    public partial class ucProduct : UserControl
    {

        public event EventHandler onSelect = null;
        public ucProduct()
        {
            InitializeComponent();
        }

        private void gunaPictureBox1_Click(object sender, EventArgs e)
        {
            onSelect?.Invoke(this, e);

        }

        public int ProductID {  get; set; }
        public string Description
        {
            get { return lbDescription.Text; }
            set { lbDescription.Text = value; }
        }
        public string Price
        {
            get { return lbPrice.Text; }
            set { lbPrice.Text = value; }
        }

        public Image Pimage
        {
            get { return pbProduct.Image; }
            set {  pbProduct.Image = value; }
        }

        private void ucProduct_Load(object sender, EventArgs e)
        {

        }
    }
}
