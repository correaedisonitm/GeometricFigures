namespace GeometricFigures.Backend
{
    public class FigRectangle : Square
    {
        protected double _b;

        public double B { get { return _b; } }

        public FigRectangle(string name, double a, double b) : base(name, a)
        {
            if (b <= 0) throw new ArgumentException("B must be > 0");
            _b = b;
        }

        public override double GetArea() { return _a * _b; }
        public override double GetPerimeter() { return 2 * (_a + _b); }
    }
}
