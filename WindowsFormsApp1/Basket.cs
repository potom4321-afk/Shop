using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Basket : UserControl
    {
        
        public product pr;
        private int quantity = 1;
        
        public int Quantity
        {
            get
            {
                return quantity;
            }
            set
            {
                quantity = value;
                lquantity.Text = "Количество: " + quantity.ToString();
            }
        }

        public Basket(product d)
        {
            InitializeComponent();
            pr = d;
            
            lname.Text = "Имя: " + pr.name;
            lcost.Text = "Стоимость: " + pr.price.ToString();
            lquantity.Text = "Количество: " + quantity.ToString();
            pimage.Image = pr._image;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Bask.ucontrols.Remove(pr);
            

        }

        private void Basket_Load(object sender, EventArgs e)
        {

        }
    }
}
