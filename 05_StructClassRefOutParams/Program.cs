using _3D_Point;

namespace _05_StructClassRefOutParams
{

     partial struct MyStruct
    {
        public int MyProperty { get; set; }
    }
    partial struct MyStruct
    {
        public int MyProperty1 { get; set; }
    }
    class Point
    {
        public int X { get; set; }
        public int Y { get; set; }
    }
    struct Time
    {
        public int Hour { get; set; }
        public int Minute { get; set; }
        public int Second { get; set; }
    }

    internal class Program
    {
        static void MethodWithParams(string name,int count, params int[]marks)
        {
          
            Console.WriteLine($"Name : {name}");
            Console.WriteLine($"Count : {count}");
            Console.Write($"Marks : ");
            foreach (int mark in marks)
            {
                Console.Write(mark + " ");
            }
            Console.WriteLine();

        }
        static void Modify(ref int num,ref  string str, ref Point p )//& ---> ref
        {
            num += 1;
            str += "!!!";
            p.X++;
            p.Y++;
        }
        static void GetCurrentTime(out int hour,out int minute,out int second)
        {
            hour = DateTime.Now.Hour;
            minute= DateTime.Now.Minute;
            second = DateTime.Now.Second;   
   
        }
        static void Main(string[] args)
        {
            Point point = new Point();//new - create dynamic memory

            Time time = new Time();//new - invoke default constructor


            Point p;

            Time t;

            int a;
            try
            {

            }
            catch (Exception)
            {

                throw new Exception("Reason");
            }




            // ------------------- OUT ------------------
            int h , m , s ;
            //Console.WriteLine($"{h}:{m}:{s}");
            GetCurrentTime(out h,out m, out s);
            Console.WriteLine($"{h}:{m}:{s}");


            // ------------------- Ref ------------------
            int num = 10;
            string str = "Hello academy";
            Point p = new Point() { X = 5, Y = 6 };
            Console.WriteLine($"Num : {num}");
            Console.WriteLine($"Str : {str}");
            Console.WriteLine($"Point : {p.X} {p.Y}");
            Modify(ref num,ref str,ref p);
            Console.WriteLine($"Num : {num}");
            Console.WriteLine($"Str : {str}");
            Console.WriteLine($"Point : {p.X} {p.Y}");




            // ------------------- Params ------------------
            /*
            int[] marks = [4, 5, 6, 2, 3, 4];
            MethodWithParams("Iruna",6,marks);
            MethodWithParams("Olga",6,new int[] {8,9,10,12,11,7});

            MethodWithParams("Petro",11,11,12,11,10,12,11,12);
            MethodWithParams("Aphasiy",4,4,4,4,4);
            MethodWithParams("Lmao",1,1,1,1);
            */





           


            /*
            Point point = new Point();
            point.X = 100;
            point.Y = 111;
            point.Z = 10;

            _3D_Point.Point point1 = new _3D_Point.Point();
            point1.Z = 40;
            */

        }
    }
}

namespace _3D_Point
{
    struct Point
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Z { get; set; }
    }
}
