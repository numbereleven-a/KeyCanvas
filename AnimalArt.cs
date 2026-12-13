using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace KeyCanvas;

internal enum Animal { Kitten, Puppy, Bunny, Panda, Fox, Frog, Penguin }

internal static class AnimalArt
{
    private static readonly Animal[] Animals = Enum.GetValues<Animal>();
    // Rasterize the seven faces just once. A fading face stays translucent as a whole.
    private static readonly Bitmap[] Faces = Animals.Select(Render).ToArray();

    internal static Animal Pick(Random random) => Animals[random.Next(Animals.Length)];

    internal static void Draw(Graphics graphics, Animal animal, RectangleF bounds, float opacity)
    {
        var face = Faces[(int)animal];
        if (opacity >= 1)
        {
            graphics.DrawImage(face, bounds);
            return;
        }
        using var fade = new ImageAttributes();
        fade.SetColorMatrix(new ColorMatrix { Matrix33 = opacity });
        graphics.DrawImage(face, Rectangle.Round(bounds), 0, 0, face.Width, face.Height, GraphicsUnit.Pixel, fade);
    }

    private static Bitmap Render(Animal animal)
    {
        var image = new Bitmap(256, 256, PixelFormat.Format32bppPArgb);
        using var g = Graphics.FromImage(image);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.ScaleTransform(2, 2);
        g.TranslateTransform(64, 64);
        using var fill = new SolidBrush(Color.White);
        using var line = new Pen(Color.Black, 3) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        const int Ink = 0x332640, White = 0xfffdf4, Pink = 0xff939e;
        static Color Paint(int rgb) => Color.FromArgb(rgb | unchecked((int)0xff000000));
        void Oval(int color, int x, int y, int rx, int ry)
        {
            fill.Color = Paint(color);
            g.FillEllipse(fill, x - rx, y - ry, rx * 2, ry * 2);
        }
        void Smile(int x, int y, int width, int height)
        {
            line.Color = Paint(Ink);
            g.DrawArc(line, x, y, width, height, 12, 156);
        }
        void Eye(int x, int y)
        {
            Oval(Ink, x, y, 6, 8);
            Oval(White, x - 2, y - 3, 2, 2);
        }
        void Ear(int side, int fur)
        {
            using var ear = new GraphicsPath();
            ear.AddBezier(side * 50, -9, side * 51, -64, side * 44, -68, side * 12, -32);
            ear.CloseFigure();
            fill.Color = Paint(fur);
            g.FillPath(fill, ear);
            fill.Color = Paint(Pink);
            g.FillPolygon(fill, [new Point(side * 43, -45), new Point(side * 43, -18), new Point(side * 23, -29)]);
        }

        int fur = animal switch
        {
            Animal.Kitten => 0xffbd49,
            Animal.Puppy => 0xffcf96,
            Animal.Fox => 0xff7939,
            Animal.Bunny => 0xffdeee,
            Animal.Frog => 0x92df72,
            Animal.Penguin => 0x42487b,
            _ => White
        };
        foreach (int side in new[] { -1, 1 })
        {
            switch (animal)
            {
                case Animal.Kitten:
                case Animal.Fox:
                    Ear(side, fur);
                    break;
                case Animal.Bunny:
                    Oval(fur, side * 23, -28, 15, 34);
                    Oval(Pink, side * 23, -30, 8, 24);
                    break;
                case Animal.Panda:
                    Oval(Ink, side * 37, -33, 21, 21);
                    Oval(0x655776, side * 37, -33, 12, 12);
                    break;
                case Animal.Frog:
                    Oval(fur, side * 28, -22, 23, 24);
                    break;
            }
        }

        int y = animal == Animal.Bunny ? 16 : 6;
        if (animal == Animal.Panda)
            Oval(0xb7afc9, 0, y, 55, 50);
        Oval(fur, 0, y, animal == Animal.Frog ? 58 : 53, animal == Animal.Bunny ? 41 : 48);
        if (animal == Animal.Kitten)
        {
            Oval(0xf38937, 0, -31, 5, 11);
            Oval(0xf38937, -14, -31, 4, 8);
            Oval(0xf38937, 14, -31, 4, 8);
        }
        if (animal == Animal.Penguin)
            Oval(White, 0, 23, 42, 28);
        if (animal == Animal.Puppy)
            Oval(0xc87845, -21, y - 4, 17, 20);

        foreach (int side in new[] { -1, 1 })
        {
            int x = side * 21;
            switch (animal)
            {
                case Animal.Puppy:
                    Oval(0x99533f, side * 45, -6, 16, 29);
                    break;
                case Animal.Panda:
                    Oval(0x4c435d, x, y - 2, 15, 18);
                    break;
                case Animal.Fox:
                    Oval(White, side * 22, 27, 25, 19);
                    break;
                case Animal.Frog:
                    Oval(White, side * 28, -22, 15, 16);
                    Eye(side * 28, -21);
                    break;
                case Animal.Penguin:
                    Oval(White, side * 18, 8, 24, 31);
                    break;
            }
            if (animal != Animal.Frog)
                Eye(x, y - 3);
            Oval(Pink, side * 33, y + 11, 8, 5);
        }

        if (animal == Animal.Frog)
            Smile(-19, -1, 38, 22);
        else if (animal == Animal.Penguin)
        {
            Oval(0xff9234, 0, 16, 13, 9);
            Oval(0xffc33e, 0, 13, 13, 6);
        }
        else
        {
            if (animal is Animal.Puppy or Animal.Kitten)
                Oval(White, 0, y + 15, 20, 15);
            Smile(-14, y + 7, 14, 12);
            Smile(0, y + 7, 14, 12);
            Oval(animal == Animal.Bunny ? 0xed6e90 : Ink, 0, y + 8, 7, 5);
            if (animal == Animal.Kitten)
                foreach (int side in new[] { -1, 1 })
                {
                    g.DrawLine(line, side * 38, 18, side * 57, 14);
                    g.DrawLine(line, side * 38, 24, side * 56, 29);
                }
        }
        return image;
    }
}
