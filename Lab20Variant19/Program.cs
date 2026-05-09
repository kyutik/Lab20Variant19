using System.Globalization;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Лабораторна робота №20");
Console.WriteLine("Варіант 19: відстань від точки до прямої");
Console.WriteLine("Формула: D = |A*x1 + B*y1 + C| / sqrt(A^2 + B^2)");
Console.WriteLine();

try
{
    Point point = new Point(
        ReadDouble("Введіть x1: "),
        ReadDouble("Введіть y1: ")
    );

    Line line = new Line(
        ReadDouble("Введіть A: "),
        ReadDouble("Введіть B: "),
        ReadDouble("Введіть C: ")
    );

    double distance = CalculateDistance(point, line);

    Console.WriteLine();
    Console.WriteLine($"Точка: P1({point.X}; {point.Y})");
    Console.WriteLine($"Пряма: {line.A}x + {line.B}y + {line.C} = 0");
    Console.WriteLine($"Відстань від точки до прямої: {distance:F4}");
}
catch (InvalidLineException ex)
{
    Console.WriteLine();
    Console.WriteLine($"Помилка прямої: {ex.Message}");
    Console.WriteLine($"Некоректні коефіцієнти: A = {ex.Line.A}, B = {ex.Line.B}, C = {ex.Line.C}");
}
catch (FormatException ex)
{
    Console.WriteLine();
    Console.WriteLine($"Помилка введення: {ex.Message}");
}
catch (OverflowException)
{
    Console.WriteLine();
    Console.WriteLine("Помилка: введене число занадто велике або занадто мале.");
}
catch (Exception ex)
{
    Console.WriteLine();
    Console.WriteLine($"Непередбачена помилка: {ex.Message}");
}
finally
{
    Console.WriteLine();
    Console.WriteLine("Блок finally: виконання програми завершено.");
}

Console.WriteLine("Натисніть будь-яку клавішу для виходу...");
Console.ReadKey();

static double ReadDouble(string message)
{
    Console.Write(message);

    string? input = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(input))
    {
        throw new FormatException("Порожнє значення не є числом.");
    }

    input = input.Trim().Replace(',', '.');

    return double.Parse(input, NumberStyles.Float, CultureInfo.InvariantCulture);
}

static double CalculateDistance(Point point, Line line)
{
    if (line.A == 0 && line.B == 0)
    {
        throw new InvalidLineException(
            "Пряма задана некоректно, бо A і B одночасно дорівнюють нулю. Знаменник формули дорівнює 0.",
            line
        );
    }

    double numerator = Math.Abs(line.A * point.X + line.B * point.Y + line.C);
    double denominator = Math.Sqrt(line.A * line.A + line.B * line.B);

    return numerator / denominator;
}

public readonly struct Point
{
    public double X { get; }
    public double Y { get; }

    public Point(double x, double y)
    {
        X = x;
        Y = y;
    }
}

public readonly struct Line
{
    public double A { get; }
    public double B { get; }
    public double C { get; }

    public Line(double a, double b, double c)
    {
        A = a;
        B = b;
        C = c;
    }
}

public class InvalidLineException : ArgumentException
{
    public Line Line { get; }

    public InvalidLineException(string message, Line line) : base(message)
    {
        Line = line;
    }
}