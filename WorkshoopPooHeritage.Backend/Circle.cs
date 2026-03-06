using System;
using System.Collections.Generic;
using System.Text;

namespace WorkshoopPooHeritage.Backend;

public class Circle : GeometricFigure
{
    // Fields

    private double _r;


    // Constructors

    public Circle(string name, double r) :
        base(name)
    {
        R = r;
    }

    // Properties


    public double R 
    { 
        get => _r; 
        set => _r = ValidateR(value); 
    }

    // Methods


    public override double GetArea()
    {
       return Math.PI* R *R;
    }
    public override double GetPerimiter()
    {
        return 2 * Math.PI * R;
    }

    private double ValidateR(double value)
    {
        if (value <= 0)
            throw new ArgumentException("The radius must be greater than 0.");
        return value;
    }       
}
