
using _04_IntroToOOP;
using System.Text;

string str = "hello";
str += "bla";
str += "bla";
str += "bla";
str += "bla";
str += "bla";
str += "bla";
str += "bla";
str += "bla";
str += "bla";
str += "bla";
str += "bla";
Console.WriteLine(str);


StringBuilder builder = new StringBuilder();
Console.WriteLine($"Size : {builder.Length}");
Console.WriteLine($"Capacity : {builder.Capacity}");

builder.Append("bla");
builder.Append("bla");
builder.Append("bla");
builder.Append("bla");
builder.AppendLine("bla");
builder.Append("bla");
builder.Append("bla");
builder.Append("bla");
builder.Append("bla");
Console.WriteLine(builder);

Console.WriteLine($"Size : {builder.Length}");
Console.WriteLine($"Capacity : {builder.Capacity}");

builder.Append("bla");
builder.Append("bla");
builder.Append("bla");
builder.Append("bla");
builder.AppendLine("bla");
builder.Append("bla");
builder.Append("bla");
builder.Append("bla");
builder.Append("bla");
Console.WriteLine(builder);

Console.WriteLine($"Size : {builder.Length}");
Console.WriteLine($"Capacity : {builder.Capacity}");


MyClass m = new MyClass();

class NewClass : MyClass
{
    public NewClass()
    {
        name = "Olena";
    }
}
