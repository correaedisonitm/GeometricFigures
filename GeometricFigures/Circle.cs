namespace GeometricFigures.Backend
{
    public class Circle : GeometricFigure
    {
        protected double _r;

        public double R { get { return _r; } }

        public Circle(string name, double r) : base(name)
        {
            if (r <= 0) throw new ArgumentException("R must be > 0");
            _r = r;
        }

        public override double GetArea() { return Math.PI * _r * _r; }
        public override double GetPerimeter() { return 2 * Math.PI * _r; }
    }
}
