using System;
using System.Collections.Generic;
using System.Text;

namespace WorkshoopPooHeritage.Backend;

public class Trapeze : Triangle
{
    // Fields

    private double _d;

    // Constructors

    public Trapeze(string name, double a, double b, double c, double h, double d) : base(name, a, b, c, h)
    {
        D = d;
    }

    // Properties

    public double D 
    { 
        get => _d; 
        set => _d = ValidateD(value); 
    }

    // Methods

    public override double GetArea()
    {
        return ((B + D) * H) / 2;
    }

    public override double GetPerimiter()
    {
        return A + B + C + D;
    }

    private double ValidateD(double d)
    {
        if (d <= 0)
            throw new ArgumentException("The side length D must be greater than 0.");
        return d;
    }

}

