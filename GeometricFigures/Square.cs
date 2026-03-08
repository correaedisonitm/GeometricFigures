namespace GeometricFigures.Backend
{
    public class Square : GeometricFigure
    {
        protected double _a;

        public double A { get { return _a; } }

        public Square(string name, double a) : base(name)
        {
            if (a <= 0) throw new ArgumentException("A must be > 0");
            _a = a;
        }

        public override double GetArea() { return _a * _a; }
        public override double GetPerimeter() { return 4 * _a; }
    }
}
