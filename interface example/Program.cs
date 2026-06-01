
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace interface_example
{
    interface ishape
    {
        void area();
        double perimeter();
    }
    public class circle:ishape
    {
        public double radius {  get; set; }
        public void area()
        {
            Console.WriteLine("area of circle is:"+(Math.PI*radius*radius));
        }
        public double perimeter()
        {
            return 2 * Math.PI * radius;
        }
    }
    class rectangle:ishape
    {
        public double lenth {  get; set; }
        public double width { get; set; }
        public void area()
        {
            Console.WriteLine("area of rectangle is:" +(lenth*width));

        }
        public double perimeter()
        {
            return 2 * (width+lenth);
        }


    }
    internal class Program
    {
        static void Main(string[] args)
        {
            ishape circle = new circle { radius = 5 };
            circle.area();
            Console.WriteLine("perimeter of circle is:"+circle. perimeter());
            ishape rectangle = new rectangle { lenth = 4,width = 6};
            rectangle.area();
            Console.WriteLine("perimeter of rectangle is:"+rectangle. perimeter());


        }
    }
}
