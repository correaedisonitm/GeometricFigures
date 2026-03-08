namespace GeometricFigures.Backend
{
    public class Triangle : FigRectangle
    {
        protected double _c;
        protected double _h;

        public double C { get { return _c; } }
        public double H { get { return _h; } }

        public Triangle(string name, double a, double b, double c, double h) : base(name, a, b)
        {
            if (c <= 0) throw new ArgumentException("C must be > 0");
            if (h <= 0) throw new ArgumentException("H must be > 0");
            _c = c;
            _h = h;
        }

        public override double GetArea() { return (_b * _h) / 2.0; }
        public override double GetPerimeter() { return _a + _b + _c; }
    }
}
