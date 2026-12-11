//main

//Console.WriteLine("Enter number : ");
//string str = Console.ReadLine()!;
//int number = int.Parse(str);
//double num = Convert.ToDouble(str);
//Console.WriteLine($"Number = {number}");
//Console.WriteLine($"Num = {num}");

#region One Demention Array
/*
// int[]  ==  Array

int[] arr = new int[5];

arr[0] = 1;
arr[1] = 2;
arr[2] = 3;
arr[3] = 4;
arr[4] = 5;

Console.WriteLine(arr[0]);
Console.WriteLine(arr[1]);
Console.WriteLine(arr[2]);
Console.WriteLine(arr[3]);
Console.WriteLine(arr[4]);

//-------------------- 2 -----------------
int[] arr2 = new int[5];

for (int i = 0; i < arr2.Length; i++)
{
    arr2[i] = i * 2;
    Console.Write(arr2[i] + " ");
}
Console.WriteLine();

//------------------- 3 -----------------
//int[]arr3= new int[5] { 1,2,3,4,5};
int[]arr3= [1,2,3,4,5];

for (int i = 0; i < arr3.Length; i++)
{
    Console.Write(arr3[i] + " ");
}
Console.WriteLine();

//------------------- 4 -----------------
//int[] arr4 = new int[] { 11, 12, 13, 14, 15, 16 };
int[] arr4 = [11, 12, 13, 14, 15, 16];
for (int i = 0; i < arr4.Length; i++)
{
    Console.Write(arr4[i] + " ");
}
Console.WriteLine();

//------------------- 5 -----------------
int[] arr5 = new int[10];
//numbers --> 0     bool --> false     reference = null
for (int i = 0; i < arr5.Length; i++)
{
    //arr[i] = 100;
    Console.Write(arr5[i] + " ");
}
Console.WriteLine();

arr5.SetValue(44, 2);
arr5.SetValue(55, 4);

foreach (int elem in arr5)//readonly
{
    //elem = 100;
    Console.Write(elem + " ");
}
Console.WriteLine();
*/
#endregion
#region Two Demention Array
/*
int[,] arr2 = new int[5, 5];
//int[,,] arr3 = new int[5, 5,5];
//int[,,,] arr4 = new int[5, 5,5,5];
//int[,,,,] arr5 = new int[5, 5,5,5,5];

//row col
Console.WriteLine($"Lenght : {arr2.Length}");
for (int i = 0; i < arr2.GetLength(0); i++)// 0 - rows  5
{
    for (int j = 0; j < arr2.GetLength(1); j++)// 1 - cols  5
    {
        arr2[i, j] = i * j + 1;
    }
}

for (int i = 0; i <= arr2.GetUpperBound(0); i++)// 0 - rows  4
{
    for (int j = 0; j <= arr2.GetUpperBound(1); j++)// 1 - cols 4
    {
        Console.Write(arr2[i,j] + " ");
    }
    Console.WriteLine();
}
*/

#endregion
#region Methods Array

using System.Security.Cryptography.X509Certificates;
using static System.Net.Mime.MediaTypeNames;

int[] arr = new int[] {1,2,3,4,5,6,7,8,9,10};
PrintArray("Original array : ", arr);

int [] clone = (int[])arr.Clone();
PrintArray("Clone array : ", clone);

//Array.Reverse(arr);
Array.Reverse(arr, 5,3);
PrintArray("Reverse array : ", arr);

arr = clone;
PrintArray("Original array : ", arr);

int[] copy = new int[20];
arr.CopyTo(copy, 6);
PrintArray("Copy array : ", copy);

//Array.Clear(arr);
Array.Clear(arr,3,2);
PrintArray("Clear array : ", arr);

Array.Resize(ref arr, 30);
PrintArray("Resize array : ", arr);

Array.Sort(arr);
PrintArray("Sort array : ", arr);

Console.WriteLine($"Index element 6 :{Array.IndexOf(arr,6)}");
Console.WriteLine($"Index element 55 :{Array.IndexOf(arr,55)}");

Console.WriteLine($"Max element : {arr.Max()}");
Console.WriteLine($"Min element : {arr.Min()}");
Console.WriteLine($"Average  : {arr.Average()}");
Console.WriteLine($"Summa : {arr.Sum()}");

Console.WriteLine($"Demention array  : {arr.Rank}");
int[,] mass = new int[3, 3];
Console.WriteLine($"Demention array  : {mass.Rank}");

PrintArray("Original array : ", arr);
arr = ModifyArray(arr, 5);
PrintArray("Original array : ", arr);

int[] massiv = new int[10] { 11,12,13,14,15,16,17,18,19,20};
ShowArray("My array : ", massiv);

ShowArray("My array : ", new int[] {1,2,3,4,5,6,7});

ShowArray("My array : ", 4,7,8,5,6,9,5);
ShowArray("My array : ", 4,7,8,5,6,9,5,11,44,55);
ShowArray("My array : ", 4,7,8,5,6,9,5,11,44,55,88,55,22);

double[] randArray = new double[10];

Random random   = new Random();

for (int i = 0; i < randArray.Length; i++)
{
    //randArray[i] = int.Parse( Console.ReadLine()!);
    randArray[i] =Math.Round( random.Next(50, 100) + random.NextDouble(),2);
    Console.Write(randArray[i] + " ");
}

#endregion

//function class 
void ShowArray(string text,params int[]arr)
{
    Console.Write(text + " ");
    for (int i = 0; i < arr.Length; i++)
    {
        Console.Write(arr[i] + " ");
    }
    Console.WriteLine();
}
int [] ModifyArray(int[]arr, int modifier)
{
    for (int i = 0; i < arr.Length; i++)
    {
        arr[i] *= modifier;
    }
    return arr;
}

void PrintArray(string text, int[] arr)
{
    Console.Write(text + " ");
    for (int i = 0; i < arr.Length; i++)
    {
        Console.Write(arr[i] + " ");
    }
    Console.WriteLine();
}










