namespace GeometricFigures.Backend
{
    public class Rhombus : Square
    {
        protected double _d1;
        protected double _d2;

        public double D1 { get { return _d1; } }
        public double D2 { get { return _d2; } }

        public Rhombus(string name, double a, double d1, double d2) : base(name, a)
        {
            if (d1 <= 0) throw new ArgumentException("D1 must be > 0");
            if (d2 <= 0) throw new ArgumentException("D2 must be > 0");
            _d1 = d1;
            _d2 = d2;
        }

        public override double GetArea() { return (_d1 * _d2) / 2.0; }
        public override double GetPerimeter() { return 4 * _a; }
    }
}
