using System;
using System.Collections.Generic;
using System.Text;

namespace WorkshoopPooHeritage.Backend;

public class Square : GeometricFigure
{
    // Fields

    private double _a;

    // Constructors

    public Square(string name, double a) : 
        base(name)
    {
        A = a;
    }

    // Properties

    public double A 
    { 
        get => _a; 
        set => _a = ValidateA(value); 
    }

    // Methods
    public override double GetArea()
    {
        return Math.Pow(A, 2);
    }

    public override double GetPerimiter()
    {
        return 4 * A;
    }

    private double ValidateA(double a)
    {
        if (a <= 0)
            throw new ArgumentException("The side length must be greater than 0.");
        return a;
    }
}

