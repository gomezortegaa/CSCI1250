using System.Diagnostics.CodeAnalysis;

static void Question1()
{
    Console.WriteLine("Welcome to CSCI1250");
    Console.WriteLine("My motto is \'Practice makes progress\'");
    Console.WriteLine("Time to write some code.");
}

static void Question2()
{
    string itemName = "Notebook";
    int quantity = 3;
    double price = 2.49;
    bool inStock = true;

    Console.WriteLine("Item: " + itemName);
    Console.WriteLine("Quantity: " + Convert.ToString(quantity));
    Console.WriteLine("Price: " + Convert.ToString(price));
    Console.WriteLine("In Stock: " + Convert.ToString(inStock));
}

static void Question3()
{
    Console.WriteLine("What is your name?");
    string? name = Console.ReadLine();

    Console.WriteLine("How old are you?");
    int age = int.Parse(Console.ReadLine());

    age = age + 1;


    Console.WriteLine("Hello, " + name + "! Next year you will be " + age);

}

static void Question4()
{
    Console.WriteLine("First whole number: ");
    int firstWhole = Convert.ToInt32(Console.ReadLine());

    Console.WriteLine("Second whole number: ");
    int secondWhole = Convert.ToInt32(Console.ReadLine());

    Console.WriteLine("17 + 5 = " + (firstWhole + secondWhole));
    Console.WriteLine("17 - 5 = " + (firstWhole - secondWhole));
    Console.WriteLine("17 * 5 = " + (firstWhole * secondWhole));
    Console.WriteLine("17 / 5 = " + (firstWhole / secondWhole));
    Console.WriteLine("17 % 5 = " + (firstWhole % secondWhole));

}

static void Question5()
{
    Console.WriteLine("Radius of the circle: ");
    int radius = Convert.ToInt32(Console.ReadLine());

    double area = Math.Pow(radius, 2) * Math.PI;

    Console.WriteLine("Area: " + Math.Round(area, 2));
}

static void Question6()
{
    Console.WriteLine("Enter your score: ");
    int score = Convert.ToInt32(Console.ReadLine());

    if(score > 90)
    {
        Console.WriteLine("Your grade is A");
    } else if (score > 80)
    {
        Console.WriteLine("Your grade is B");
    } else if(score > 70)
    {
        Console.WriteLine("Your grade is C");
    } else if(score > 60)
    {
        Console.WriteLine("Your grade is D");
    }else
    {
        Console.WriteLine("Your grade is F");
    }

}

static void Question7()
{
    Console.WriteLine("Enter your age: ");
    int age = Convert.ToInt32(Console.ReadLine());

    if(age > 13 && age < 19)
    {
        Console.WriteLine("You are a Teenager");
        Console.WriteLine("You pay the regular ticket price");
    } else if (age < 12 || age > 65)
    {
        Console.WriteLine("You are not a teenager");
        Console.WriteLine("You get the discount ticket price");
    }
}

static void Question8()
{
    Console.WriteLine("Enter the magic word: ");
    string? magic = Console.ReadLine();

    string magicWord = "please";
    int attempts = 1;

    while(magic != magicWord)
    {
        Console.WriteLine("Try again: ");
        magic = Console.ReadLine();
        attempts++;
    }

    Console.WriteLine("Correct! It took you " + attempts + " attempts.");
}

static void Question9()
{
    Console.WriteLine("Enter a positive whole number: ");
    int positiveNum = Convert.ToInt32(Console.ReadLine());

    int sum = 0;

    for(int i = 0; i <= positiveNum; i++)
    {
        sum = sum + i;
    }

    Console.WriteLine("The sum of the numbers from 1 to " + positiveNum + " is " + sum);
}


Question1();
Question2();
Question3();
Question4();
Question5();
Question6();
Question7();
Question8();
Question9();
