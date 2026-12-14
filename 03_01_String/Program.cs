

/*
string fname= null, lname = null;
fname = "Roman";
lname = "Ivanchuk";

string fullname = fname + " " + lname;
Console.WriteLine($"Full name : {fullname}");

char[] letters = { 'H', 'e', 'l', 'l', 'o', '!' };

string greetings = new string(letters, 1,3);
Console.WriteLine($"Greetings : {greetings}");

string[] words = { "Word", "tree", "potato", "paint", "From" };

string message = string.Join(" - ", words);
Console.WriteLine($"Message : {message}");


string[] split_words = message.Split(" - ");
foreach (string w in split_words)
{
    Console.WriteLine(w);
}

string line = "Lorem Ipsum is simply dummy text of the printing " +
    "and typesetting industry. " +
    "Lorem Ipsum has been the industry's standard dummy " +
    "text ever since 1966, when designers at Letraset " +
    "and James Mosley, the librarian at St Bride Printing " +
    "Library in London, took a 1914 Cicero translation and " +
    "scrambled it to make dummy text for Letraset's Body Type sheets.";
string [] split_line =line.Split(new char[] { ' ', '.', ',', '!', '?', '\n' }, 
    StringSplitOptions.RemoveEmptyEntries);
Console.WriteLine($"Lenght : {split_line.Length}");
foreach (string w in split_line)
{
    Console.WriteLine($"|{w}|");
}

using System.Globalization;

DateTime dateNow = DateTime.Now;
Console.WriteLine(dateNow);
Console.WriteLine(dateNow.ToShortDateString());
Console.WriteLine(dateNow.ToShortTimeString());
Console.WriteLine(dateNow.ToLongDateString());
Console.WriteLine(dateNow.ToLongTimeString());
Console.WriteLine(dateNow.ToString("HH:mm:ss"));
Console.WriteLine(dateNow.ToString("yyyy-MM-dd"));

DateTime vacations = new DateTime(2026, 12, 18);


TimeSpan difference = vacations - dateNow;
Console.WriteLine(difference);
Console.WriteLine($"Milliseconds : {difference.Milliseconds}");
Console.WriteLine($"Seconds : {difference.Seconds}");
Console.WriteLine($"Minutes : {difference.Minutes}");
Console.WriteLine($"Hours : {difference.Hours}");
Console.WriteLine($"Days : {difference.Days}");


Console.WriteLine($"TotalMilliseconds : {difference.TotalMilliseconds}");
Console.WriteLine($"TotalSeconds : {difference.TotalSeconds}");
Console.WriteLine($"TotalMinutes : {difference.TotalMinutes}");
Console.WriteLine($"TotalHours : {difference.TotalHours}");
Console.WriteLine($"TotalDays : {difference.TotalDays}");

decimal money = 35.3m;
//CultureInfo culture = new  CultureInfo("es-ES");
//CultureInfo culture = new  CultureInfo("en-US");
CultureInfo culture = new  CultureInfo("mk-MK");

Console.WriteLine($"Price product : {money.ToString("C2", culture)}");


string nullStr = null;

if (nullStr != null)
    nullStr.ToUpper();

//null-consditional operator

nullStr?.ToLower();

string emptyStr = "";

if( string.IsNullOrEmpty(emptyStr) && string.IsNullOrEmpty(nullStr) )
    Console.WriteLine("Is null or empty!!!");

string str = "                    ";
Console.WriteLine($" {nullStr?.Length}  {emptyStr.Length}.   {str.Length}");

if(string.IsNullOrWhiteSpace(str))
    Console.WriteLine("Isnull or white spaces");

string str1 = "This is text";
string str2 = "This is text";

if(string.Compare(str1, str2) == 0)
{
    Console.WriteLine("Is equals");
}
else
{
    Console.WriteLine("Not equals");
}

string str3 = "This is testing";
if(str3.Contains("test"))
    Console.WriteLine("Is test in line");


string str4 = "Hello my dear friend";
string subString = str4.Substring(6, 7);
Console.WriteLine(subString);

//C / c
//Задаємо грошові одиниці , вказуючи кількість цифр після коми
//
//D / d
//Цілочисельний формат, де ми вказуємо максимальну кількість цифр (5)
//
//  00015
//  00155
//  01478
//  00587
//
//E / e
//Кількість цифр після коми
//
//F / f
//Кількість цифр після коми
//
//G / g
//Вибирає більш короткий варіант : F або E
//
//
//P / p
//Задает відображення знаку відсотків поряд з числом
//

float digit = 2.63487987978979f;
Console.WriteLine(Math.Round( digit,2));

int number = 23;
Console.WriteLine($"Number : {number}");
Console.WriteLine($"Number : {number:d5}");
Console.WriteLine($"Number : {number:f2}");
string result = String.Format("Number : {0:f2}", number);
string result2 = String.Format($"{result:d5}");
Console.WriteLine(result2);

*/
using System.Runtime.Intrinsics.Arm;

float number2 = 45.285f;
Console.WriteLine($"Number 2 : {number2 :f4}");

long phone = 380954783652;
Console.WriteLine($"Phone number : {phone}");
Console.WriteLine($"{phone:+## (###) ###-##-##}");

Console.WriteLine($"Name : {"Ivan",-20} Age {25,15}");
Console.WriteLine($"Name : {"Veronika",-20} Age {18,15}");

string s1 = "hello";
string s2 = "world";
string s3 = s1 + " " + s2;
string s4 = String.Concat(s3, "!!!!!");
Console.WriteLine(s4);

string str5 = "hello world";
Console.WriteLine(str5.IndexOf('o'));
Console.WriteLine(str5.IndexOf("wor"));
Console.WriteLine(str5.IndexOf("Jump"));

string str6 = "   ?   Me tendo! To be honest!!!!    ";

//str6 = str6.Trim(new char[] { ' ', '?', '!' });
//str6 = str6.TrimEnd(new char[] { ' ', '?', '!' });
str6 = str6.TrimStart(new char[] { ' ', '?', '!' });
Console.WriteLine($"After trimming : /{str6}/");














