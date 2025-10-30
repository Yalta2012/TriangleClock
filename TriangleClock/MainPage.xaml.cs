namespace TriangleClock
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();

            Dispatcher.StartTimer(TimeSpan.FromSeconds(1), () =>
            {
                Clock.Text = DateTime.Now.ToString("hh:mm:ss");
                myGraphicsView.Invalidate();
                return true;
            });
        }

    }

    public class GraphicsDrawable : IDrawable
    {
        float size = 395;
        public void Draw(ICanvas canvas, RectF dirtyRect)
        {



            var triangle = new ClockTriangle(10, 10, size);

            canvas.StrokeColor = Color.FromRgba(255, 255, 255, 75);
            canvas.StrokeSize = 3;
            canvas.DrawCircle(size + 10, size + 10, size);

            canvas.FillColor = Color.FromRgba(255, 255, 255, 50);

            PathF path = new PathF();

            path.MoveTo(triangle.SecondPoint);
            path.LineTo(triangle.MinutePoint);
            path.LineTo(triangle.HourPoint);

            path.Close();

            canvas.FillPath(path);

            canvas.StrokeSize = 2;
            canvas.DrawPath(path);

            canvas.FillColor = Color.FromArgb("#E60A39");
            canvas.FillCircle(triangle.HourPoint, 6.0);



            canvas.FillColor = Color.FromArgb("#0BA0E5");
            canvas.FillCircle(triangle.MinutePoint, 5.0);

            canvas.FillColor = Color.FromArgb("#33FAEb");
            canvas.FillCircle(triangle.SecondPoint, 4.0);
        }
    }

    public class ClockTriangle
    {
        public Point SecondPoint = new Point();
        public Point MinutePoint = new Point();
        public Point HourPoint = new Point();

        public ClockTriangle(double x, double y, double scale)
        {
            var time = DateTime.Now;
            SecondPoint = TimeToPoint(time.Second, 60, scale, x, y);
            MinutePoint = TimeToPoint(time.Minute, 60, scale, x, y);
            HourPoint = TimeToPoint(time.Hour, 12, scale, x, y);
        }

        static public Point TimeToPoint(double currentUnits, double totalUnits, double scale, double x, double y)
        {
            var angle = Math.PI / 2 - currentUnits * 2 * Math.PI / totalUnits;
            return new Point
            (
                (Math.Cos(angle) + 1) * scale + x,
                (-Math.Sin(angle) + 1) * scale + y
            );
        }

    }
}
