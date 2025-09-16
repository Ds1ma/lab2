using System.ComponentModel.Design;

Console.WriteLine("Введите первое число");
double a = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Введите второе число");
double b = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Введите третье число");
double c = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Введите четвёртое число");
double d = Convert.ToDouble(Console.ReadLine());
if (a%2==0 && a>b && a>c && a>d)
{
    Console.WriteLine(a);
}
else if (b%2==0 && b>a && b>c && b>d)
{
    Console.WriteLine(b);
}
else if (c%2==0 && c>a && c>b && c>d)
{
    Console.WriteLine(c);
}
else if (d%2==0 && d>a && d>b && d>c){
    Console.WriteLine(d);
}
else
{
    Console.WriteLine("Not found");
}