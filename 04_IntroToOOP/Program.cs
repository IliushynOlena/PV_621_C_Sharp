namespace _04_IntroToOOP
{
    /*
    private (default for all fields)
    public
    protected
    internal
    protected internal
     */

    public class MyClass
    {
        private int number;
        protected internal string name;
        private const float PI = 3.14f;
        private readonly int id = 10;
        public MyClass()
        {
            id = 100;
        }
        //void SetId(int id)
        //{
        //    this.id = id;
        //}


    }
    internal class DerivedClass : MyClass//public
    {

    }
    partial class Point {
        public void setX(int newX)
        {
            if (newX > 0)
                x = newX;
            else
                x = 0;
        }
        public void setY(int newY)
        {
            if (newY > 0)
                y = newY;
            else
                y = 0;
        }
        public int getX() { return x; }
        public int getY() { return y; }
    }
    partial class Point {
        public void Print()
        {
            Console.WriteLine($"X : {x}. Y : {y}");
        }
        public void PrintCount()
        {
            Console.WriteLine($"Count points : {count}");
        }
        public override string ToString()
        {
            return $"X : {x}. Y : {y}";
        }
    }
    partial class Point {
        public void TestPrint()
        {
            Console.WriteLine("Test printing.....");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Point point = new Point(15,87);
            point.Print();
            Console.WriteLine(point.ToString());

            point.setY(17);
            Console.WriteLine(point.getY());
            Console.WriteLine(point);

            point.X = 555;// set  int value = 555
            Console.WriteLine(point.X);//get
            Console.WriteLine(point);

            point.Name = "2D Point";//set
            Console.WriteLine(point.Name);//get

            point.Salary = 14000;
            Console.WriteLine(point.Salary);

            //point.Type = "4D Point";
            Console.WriteLine(point.Type);

            string message = "ksjdghkjsg";
            //message.Length = 100;


            point.PrintCount();
            Point p = new Point();
            point.PrintCount();

            point.TestPrint();
            point.NewPrintPoint();

            Point[] points = new Point[5];
            points[0] = new Point(10, 15);

           
        }
    }
}

namespace _04_IntroToOOP
{ 
    partial class Point
    {
        public void NewPrintPoint()
        {
            Console.WriteLine("New point print");
        }
    }

}
