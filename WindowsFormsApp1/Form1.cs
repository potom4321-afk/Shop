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
    public partial class Form1 : Form
    {
        Random rnd = new Random();
        int summa;
        product[] products = new product[4];
        public Form1()
        {
            InitializeComponent();

            products[0] = new product("1",10000,Properties.Resources.фон);
            products[1] = new product("2", 1, Properties.Resources.фон);
            products[2] = new product("3", 100, Properties.Resources.фон);
            products[3] = new product("4", 100000, Properties.Resources.фон);
            for(int i = 0; i < products.Length; i++)
            {
                prodpanel.Controls.Add(new UserControl1(products[i]));
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            button1.Enabled = false;
            progressBar1.Value = 0;
            prodpanel.Visible = false;
            for (int i = 0; i < prodpanel.Controls.Count; i++)
            {
                UserControl1 pr = ((UserControl1)prodpanel.Controls[i]);
                pr.Quantity += rnd.Next(1, 43);
            }
            
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            progressBar1.Value += 2;
            
            if (progressBar1.Value == 100)
            {
                timer1.Enabled = false;
                button1.Enabled = true;
                prodpanel.Visible = true;
            }

        }
        public void addBasket()
        {
            summa = 0;
            fbasket.Controls.Clear();
            for (int i = 0; i < Bask.ucontrols.Count ; i++)
            {
                product prod = Bask.ucontrols[i];
                summa += prod.price;
                 Basket b = new Basket(Bask.ucontrols[i]);
                 
                if (i == 0)
                {
                    
                    fbasket.Controls.Add(b);
                    continue;
                }
                else
                {
                        Basket bb = new Basket(Bask.ucontrols[i-1]);
                
                if (b.pr.name == bb.pr.name)
                {
                        
                        Basket bbb = ((Basket)fbasket.Controls[fbasket.Controls.Count - 1]);
                        bbb.Quantity += b.Quantity;








                    }
                else
                {
                    fbasket.Controls.Add(b);


                }

                }


            }
            sum.Text = "Стоимость: "+summa.ToString();
        }
        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void timer2_Tick(object sender, EventArgs e)
        {
        }

        private void tabControl1_Click(object sender, EventArgs e)
        {
            addBasket();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            addBasket();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (summa > 0)
            {

                string currentTime = DateTime.Now.ToString("HH:mm:ss");
                flowLayoutPanel1.Controls.Add(new UserControl2(summa, currentTime,Bask.ucontrols));
                sum.Text = "Стоимость: 0";
                Bask.ucontrols.Clear();
                fbasket.Controls.Clear();
            }
            else
            {
                MessageBox.Show("Вы ничего не купили");
            }

        }
    }
}
