using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    public class product
    {
        public product(string name,  int price, Image image)
        {
            this.name = name;
            
            this.price = price;
            _image = image;
        }

        public string name { get; protected set; }
        
        public int price { get; protected set; }
        public Image _image { get; protected set; }
    }
}
