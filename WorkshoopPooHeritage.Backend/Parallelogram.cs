using System;
using System.Collections.Generic;
using System.Text;

namespace WorkshoopPooHeritage.Backend;

public class Parallelogram : Rectangle
{
    // Fields

    private double _h;

    // Constructors

    public Parallelogram(string name, double a, double b, double h) : base(name, a, b)
    {
        H = h;
    }

    // Properties

    public double H 
    { 
        get => _h; 
        set => _h = ValidateH(value); 
    }

    // Methods

    public override double GetArea()
    {
        return B * H;
    }

    public override double GetPerimiter()
    {
        return 2 * (A + B);
    }   

    private double ValidateH(double h)
    {
        if (h <= 0)
            throw new ArgumentException("The height must be greater than 0.");
        return h;
    }
}

