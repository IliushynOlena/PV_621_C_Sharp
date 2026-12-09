

using System.Text;

namespace _01_Intro
{

    class Program
    {
        static void ConsoleMethods()
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.ForegroundColor = ConsoleColor.Black;

            string message = "klsfsaklj j ksjfksljd klsaj lksdj lksdj lksdj ";
            int lenght = message.Length;
            Console.SetWindowSize(lenght + 2, 15);
            Console.WriteLine(message);

            Console.WriteLine($"Input stream : {Console.InputEncoding}");
            Console.WriteLine($"Output stream : {Console.OutputEncoding}");

            Console.WriteLine($"NumberLock : {Console.NumberLock}");
            Console.WriteLine($"CapsLock : {Console.CapsLock}");

            Console.WriteLine("Enter message : ");
            message = Console.ReadLine();
            Console.WriteLine($"You entered : {message}");

            Console.Beep(500, 500);
            Console.Clear();
            Console.WriteLine($"You entered : {message}");
        }
        static void Literals()
        {
            Console.WriteLine((10).GetType());//int
            Console.WriteLine((100l).GetType());//long
            Console.WriteLine((10.5f).GetType());//float
            Console.WriteLine((5.77777777777777777777).GetType());//double
            Console.WriteLine((5.787m).GetType());//decimal
            Console.WriteLine((1111111111UL).GetType());//unsignet long
        }

        static void Main(string[] args)
        {
            //Literals();
            ConsoleMethods();
         

            ConsoleKeyInfo key = Console.ReadKey();
            if( key.Key == ConsoleKey.F12)
                Console.WriteLine("F12 was entered");

            Console.WriteLine("KHFjkdshsj");
            Console.WriteLine("KHFjkdshsj");
            Console.ResetColor();
            Console.WriteLine("KHFjkdshsj");
            Console.WriteLine("KHFjkdshsj");
            //Program program = new Program();
            //program.Main();

            //Program.Main(args); 
            /*
            Console.WriteLine("Hello, World!");
            Console.WriteLine("Hello");
            //cw + TAB
            Console.WriteLine("Hello");
            Console.Write("Hello \nHello \nHello \nHello");
            Console.Write("\t\"Hello\"\n");
            Console.Write("\t\t\'Hello\'\n");
            Console.Write("\t\t\\Hello\\\n");

            object obj = new object();

            Console.WriteLine("Enter number : ");
            string str = Console.ReadLine();

            int number = int.Parse(str);
            float r = float.Parse(str);
            int num = 500;
            Console.WriteLine(str);
            Console.WriteLine(str + "!!!");
            Console.WriteLine(str + 500);
            Console.WriteLine(number);
            Console.WriteLine("You entered : " + number + "!!!");
            Console.WriteLine("You entered : " + number + 500);
            Console.WriteLine("You entered : " + (number + 500));
            Console.WriteLine("You entered : " + number.ToString() + num.ToString());
            Console.WriteLine($"You entered : {number + 500}");

            // Nullable  --> null --> nullptr
            //int *ptr = nullptr;
            int a = 5;
            //Nullable<int> b = 7;
            int? b = 7;
           
            DateTime now = DateTime.Now;
            Console.WriteLine(now);
            Console.WriteLine(now.ToLongDateString());
            Console.WriteLine(now.ToShortDateString());
            Console.WriteLine(now.ToLongTimeString());
            Console.WriteLine(now.ToShortTimeString());
            Console.WriteLine(now.ToString("yyyy-MM-dd"));


            bool myBool = true;
            short myShort = 5;
            int myInt = 55;

            int num = (int)6.35;
            float myFloat = 1.25f;

            Console.WriteLine($"{myBool} {myShort} {myInt}  {num} {myFloat}");

            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Українські букви в консолі");

            //null conditional operator
            string str = null;
            string str2 = null;

            //str.ToUpper();//error

            if (str != null)
                str.ToUpper();

            str?.ToUpper();

            //--------- 1 ----------

            str2 = (str == null) ? "Error" : str;

            //---------------2----------
            if (str == null)
                str2 = "Error";
            else
                str2 = str;
            //---------------- 3 -----------null conditional operator
            str2 = str ?? "Error";


            Random random = new Random();
            Console.WriteLine(random.NextDouble());//0....1
            Console.WriteLine(random.Next());//0....maxInt
            Console.WriteLine(random.Next(100));//0....100-1
            Console.WriteLine(random.Next(100,500));//100....500-1

            if(3 > 8)
            {
                Console.WriteLine(">");
            }
            else if(true)
            {

            }
            else
            {
                Console.WriteLine("<");
            }

            for (int i = 0; i < 10; i++)
            {

            }

            switch (switch_on)
            {
                default:
            }

            while (true) { }
            do
            {

            } while (true);

            foreach (var item in arr)
            {

            }
            */


        }
    }
}
