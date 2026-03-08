namespace GeometricFigures.Backend
{
    public class Kite : Rhombus
    {
        protected double _b;

        public double B { get { return _b; } }

        public Kite(string name, double a, double b, double d1, double d2) : base(name, a, d1, d2)
        {
            if (b <= 0) throw new ArgumentException("B must be > 0");
            _b = b;
        }

        public override double GetArea() { return (_d1 * _d2) / 2.0; }
        public override double GetPerimeter() { return 2 * (_a + _b); }
    }
}
