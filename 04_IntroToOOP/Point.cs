using System.ComponentModel.DataAnnotations;

namespace _04_IntroToOOP
{
    partial class Point//references types
    {
        private int x;
        //Properties
        public int X// int value = newX
        {
            get { return x; }
            set {
                if (value > 0)
                    x = value;
                else
                    x = 0;
            }
        }



        private int y;
        public int Y// int value = newX
        {
            get { return y; }
            set
            {
                if (value > 0)
                    y = value;
                else
                    y = 0;
            }
        }
        //Properties  Full property  propfull + TAB.
        private decimal salary;
        public decimal Salary
        {
            get { return salary; }
            set 
            {
                if (value > 0)
                    salary = value;
                else
                    salary = 0;
            }
        }

        /*
        private string name;
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        */
        //Properties  Auto property   prop + TAB

        public string Name { get; set; }//null
        //public string Type { get; private set; } = "2D Point";
        public string Type { get;  } = "2D Point";//read only

        static int count;
        static Point()
        {
            count = 0;
        }

        public Point() : this(0,0){}
        public Point(int x, int y)
        {
            X = x;//setX(x);
            setY(y);
            count++;
        }
       

     

    }
}
