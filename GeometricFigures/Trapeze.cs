namespace GeometricFigures.Backend
{
    public class Trapeze : Triangle
    {
        protected double _d;

        public double D { get { return _d; } }

        public Trapeze(string name, double a, double b, double c, double d, double h) : base(name, a, b, c, h)
        {
            if (d <= 0) throw new ArgumentException("D must be > 0");
            _d = d;
        }

        public override double GetArea() { return (_b + _d) * _h / 2.0; }
        public override double GetPerimeter() { return _a + _b + _c + _d; }
    }
}
