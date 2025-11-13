using System;

#region 1. Фігура
// 🔹 Базовий клас "Фігура"
class Figure
{
    public virtual double CalculateArea()
    {
        return 0;
    }

    public virtual double CalculatePerimeter()
    {
        return 0;
    }
}

// 🔹 Похідний клас "Коло"
class Circle : Figure
{
    public double Radius { get; set; }

    public Circle(double radius)
    {
        Radius = radius;
    }

    public override double CalculateArea()
    {
        return Math.PI * Radius * Radius;
    }

    public override double CalculatePerimeter()
    {
        return 2 * Math.PI * Radius;
    }
}

// 🔹 Похідний клас "Прямокутник"
class Rectangle : Figure
{
    public double Width { get; set; }
    public double Height { get; set; }

    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }

    public override double CalculateArea()
    {
        return Width * Height;
    }

    public override double CalculatePerimeter()
    {
        return 2 * (Width + Height);
    }
}
#endregion

#region 2. Фрукт
// 🔹 Базовий клас "Фрукт"
class Fruit
{
    public string Name { get; set; }

    public Fruit(string name)
    {
        Name = name;
    }

    public virtual void PrintInfo()
    {
        Console.WriteLine($"Фрукт: {Name}");
    }
}

// 🔹 Похідний клас "Яблуко"
class Apple : Fruit
{
    public string Variety { get; set; }
    public string Color { get; set; }

    public Apple(string name, string variety, string color) : base(name)
    {
        Variety = variety;
        Color = color;
    }

    public override void PrintInfo()
    {
        Console.WriteLine($"Фрукт: {Name}, Сорт: {Variety}, Колір: {Color}");
    }
}

// 🔹 Похідний клас "Груша"
class Pear : Fruit
{
    public string Variety { get; set; }
    public string Color { get; set; }

    public Pear(string name, string variety, string color) : base(name)
    {
        Variety = variety;
        Color = color;
    }

    public override void PrintInfo()
    {
        Console.WriteLine($"Фрукт: {Name}, Сорт: {Variety}, Колір: {Color}");
    }
}
#endregion

#region 3. Тварини
// 🔹 Абстрактний клас Animal
public abstract class Animal
{
    public float Weight { get; set; }
    public string Color { get; set; }

    public Animal(string color, float weight)
    {
        Color = color;
        Weight = weight;
    }

    public abstract string MakeSound();
}

// 🔹 Абстрактний клас AnimalWithTail
public abstract class AnimalWithTail : Animal
{
    public float TailLength { get; set; }

    public AnimalWithTail(string color, float weight, float tailLength)
        : base(color, weight)
    {
        TailLength = tailLength;
    }
}

// 🔹 Клас Cat
public class Cat : AnimalWithTail
{
    public Cat(string color, float weight, float tailLength)
        : base(color, weight, tailLength)
    {
    }

    private string Purr() => "purrrrrrrr";
    private string Meow() => "Meow";

    public override string MakeSound()
    {
        return Purr() + " " + Meow();
    }

    public override string ToString()
    {
        return $"This is a Cat, Color = {Color}, Weight = {Weight}, TailLength = {TailLength}";
    }
}

// 🔹 Клас Dog
public class Dog : AnimalWithTail
{
    public Dog(string color, float weight, float tailLength)
        : base(color, weight, tailLength)
    {
    }

    public override string MakeSound()
    {
        return "Woof";
    }

    public override string ToString()
    {
        return $"This is a Dog, Color = {Color}, Weight = {Weight}, TailLength = {TailLength}";
    }
}
#endregion

// 🔹 Головний клас
class Program
{
    static void Main()
    {
        Console.WriteLine("=== 1. Фігури ===");
        Circle circle = new Circle(5);
        Rectangle rectangle = new Rectangle(4, 6);

        Console.WriteLine($"Коло: Площа = {circle.CalculateArea():F2}, Периметр = {circle.CalculatePerimeter():F2}");
        Console.WriteLine($"Прямокутник: Площа = {rectangle.CalculateArea():F2}, Периметр = {rectangle.CalculatePerimeter():F2}");

        Console.WriteLine("\n=== 2. Фрукти ===");
        Fruit fruit = new Fruit("Фрукт");
        Apple apple = new Apple("Яблуко", "Голден", "Жовтий");
        Pear pear = new Pear("Груша", "Конференс", "Зелена");

        fruit.PrintInfo();
        apple.PrintInfo();
        pear.PrintInfo();

        Console.WriteLine("\n=== 3. Тварини ===");
        Cat cat = new Cat("Сірий", 4.2f, 25f);
        Dog dog = new Dog("Коричневий", 15.3f, 30f);

        Console.WriteLine(cat.ToString());
        Console.WriteLine($"Звук кота: {cat.MakeSound()}");

        Console.WriteLine(dog.ToString());
        Console.WriteLine($"Звук собаки: {dog.MakeSound()}");
    }
}
