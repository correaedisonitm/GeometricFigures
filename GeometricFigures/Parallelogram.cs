namespace GeometricFigures.Backend
{
    public class Parallelogram : FigRectangle
    {
        protected double _h;

        public double H { get { return _h; } }

        public Parallelogram(string name, double a, double b, double h) : base(name, a, b)
        {
            if (h <= 0) throw new ArgumentException("H must be > 0");
            _h = h;
        }

        public override double GetArea() { return _b * _h; }
        public override double GetPerimeter() { return 2 * (_a + _b); }
    }
}
