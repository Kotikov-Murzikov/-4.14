
Console.Write("Введите напряжение первого участка: ");
double a = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите сопротивление первого участка: ");
double b = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите напряжение второго участка: ");
double c = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите сопротивление второго участка: ");
double d = Convert.ToDouble(Console.ReadLine());

double t;
t = a / b;
double z = Math.Round(t, 2);
double f;
f = c / d;
double g = Math.Round(f, 2);

if (z < g)
{
    Console.WriteLine($"Меньший ток у первого участка.");
}
else if (g < z)
{
    Console.WriteLine($"Меньший ток у второго участка.");
}