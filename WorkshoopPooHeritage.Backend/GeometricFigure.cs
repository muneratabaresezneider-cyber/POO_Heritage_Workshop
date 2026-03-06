namespace WorkshoopPooHeritage.Backend
{
    public abstract class GeometricFigure
    {
        // Constructors

        public GeometricFigure(string name)
        {
            Name = name;
        }

        // Properties

        public string Name { get; set; }



        // Methods

        public abstract double GetArea();
        public abstract double GetPerimiter();
        public override string ToString()
        {
            return $"{Name,-15} => Area.....: {GetArea(),15:N5}    Perimiter: {GetPerimiter(),15:N5}";
        }

    }
}