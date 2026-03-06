using System;
using System.Collections.Generic;
using System.Text;

namespace WorkshoopPooHeritage.Backend;

public class Rectangle : Square
{
    // Fields

    private double _b;

    // Constructors

    public Rectangle(string name, double a, double b) : base(name, a)
    {
        B = b;
    }

    // Properties

    public double B 
    { 
        get => _b; 
        set => _b = ValidateB(value); 
    }

    // Methods

    public override double GetArea()
    {
        return A * B;
    }

    public override double GetPerimiter()
    {
        return 2 * (A + B);
    }

    private double ValidateB(double b)
    {
        if (b <= 0)
            throw new ArgumentException("The side length B must be greater than 0.");
        return b;
    }
}

