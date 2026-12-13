using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace KeyCanvas;

internal enum AnimalGroup { Domestic, Forest, Africa }

internal enum Animal
{
    Kitten, Puppy, Bunny, Cow, Pig, Sheep, Duck,
    Fox, Frog, Bear, Owl, Wolf, Squirrel, Cuckoo,
    Lion, Elephant, Monkey, Zebra, Hippo, Parrot, Crocodile
}

internal static class AnimalArt
{
    private static readonly Animal[] DomesticAnimals = [Animal.Kitten, Animal.Puppy, Animal.Bunny, Animal.Cow, Animal.Pig, Animal.Sheep, Animal.Duck];
    private static readonly Animal[] ForestAnimals = [Animal.Fox, Animal.Frog, Animal.Bear, Animal.Owl, Animal.Wolf, Animal.Squirrel, Animal.Cuckoo];
    private static readonly Animal[] AfricaAnimals = [Animal.Lion, Animal.Elephant, Animal.Monkey, Animal.Zebra, Animal.Hippo, Animal.Parrot, Animal.Crocodile];
    // Rasterize each face once on demand so fading faces stay translucent as a whole.
    private static readonly Bitmap?[] Faces = new Bitmap?[Enum.GetValues<Animal>().Length];

    internal static Animal[] Group(AnimalGroup group) => group switch
    {
        AnimalGroup.Forest => ForestAnimals,
        AnimalGroup.Africa => AfricaAnimals,
        _ => DomesticAnimals
    };

    internal static Animal Pick(AnimalGroup group, Random random)
    {
        var choices = Group(group);
        return choices[random.Next(choices.Length)];
    }

    internal static void Draw(Graphics graphics, Animal animal, RectangleF bounds, float opacity)
    {
        var face = Faces[(int)animal] ??= Render(animal);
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
        void Oval(int color, float x, float y, float rx, float ry)
        {
            fill.Color = Paint(color);
            g.FillEllipse(fill, x - rx, y - ry, rx * 2, ry * 2);
        }
        void Poly(int color, params PointF[] pts)
        {
            fill.Color = Paint(color);
            g.FillPolygon(fill, pts);
        }
        void Smile(float x, float y, float width, float height)
        {
            line.Color = Paint(Ink);
            line.Width = 3;
            g.DrawArc(line, x, y, width, height, 12, 156);
        }
        void Eye(float x, float y, float rx = 6, float ry = 8)
        {
            Oval(Ink, x, y, rx, ry);
            Oval(White, x - rx * .33f, y - ry * .37f, Math.Max(2, rx * .34f), Math.Max(2, rx * .34f));
        }
        void Ear(int side, int fur, int inner = Pink)
        {
            using var ear = new GraphicsPath();
            ear.AddBezier(side * 50, -9, side * 51, -64, side * 44, -68, side * 12, -32);
            ear.CloseFigure();
            fill.Color = Paint(fur);
            g.FillPath(fill, ear);
            Poly(inner, new PointF(side * 43, -45), new PointF(side * 43, -18), new PointF(side * 23, -29));
        }
        void CatMouth(float y, int noseColor = Ink)
        {
            Smile(-14, y + 7, 14, 12);
            Smile(0, y + 7, 14, 12);
            Oval(noseColor, 0, y + 8, 7, 5);
        }

        switch (animal)
        {
            case Animal.Kitten:
            case Animal.Puppy:
            case Animal.Bunny:
            case Animal.Fox:
            case Animal.Frog:
                RenderClassic(animal);
                break;
            case Animal.Cow:
                foreach (int side in new[] { -1, 1 })
                {
                    Oval(0xf0d8a8, side * 31, -40, 8, 17);
                    Oval(0x523c35, side * 49, -18, 14, 9);
                    Oval(Pink, side * 48, -17, 8, 5);
                }
                using (var head = new GraphicsPath())
                {
                    head.AddEllipse(-50, -40, 100, 92);
                    fill.Color = Paint(White);
                    g.FillPath(fill, head);
                    var clip = g.Save();
                    g.SetClip(head);
                    Oval(0x523c35, -26, -20, 24, 21);
                    Oval(0x523c35, 30, -24, 16, 13);
                    g.Restore(clip);
                }
                foreach (int side in new[] { -1, 1 })
                {
                    Eye(side * 19, -4);
                    Oval(Pink, side * 35, 7, 7, 5);
                }
                Oval(0xffb5c0, 0, 26, 36, 23);
                foreach (int side in new[] { -1, 1 })
                    Oval(0x6b3a48, side * 13, 20, 5, 4);
                Smile(-15, 25, 30, 14);
                break;
            case Animal.Pig:
                foreach (int side in new[] { -1, 1 })
                {
                    Poly(0xff9cb4, new PointF(side * 49, -14), new PointF(side * 46, -54), new PointF(side * 14, -36));
                    Poly(0xf27999, new PointF(side * 43, -22), new PointF(side * 41, -44), new PointF(side * 22, -33));
                }
                Oval(0xffb5c6, 0, 6, 53, 47);
                foreach (int side in new[] { -1, 1 })
                {
                    Eye(side * 21, -8);
                    Oval(0xff8aa6, side * 34, 8, 9, 6);
                }
                Oval(0xff87a2, 0, 14, 23, 16);
                foreach (int side in new[] { -1, 1 })
                    Oval(0x702d42, side * 8, 14, 4, 6);
                Smile(-14, 27, 28, 12);
                break;
            case Animal.Sheep:
                for (int i = 0; i < 12; i++)
                {
                    float a = i * MathF.Tau / 12;
                    Oval(White, MathF.Cos(a) * 40, 4 + MathF.Sin(a) * 38, 18, 18);
                }
                foreach (int side in new[] { -1, 1 })
                    Oval(0x4a4256, side * 49, 2, 12, 8);
                Oval(0xf2e4d5, 0, 12, 35, 34);
                foreach (int side in new[] { -1, 1 })
                {
                    Oval(White, side * 17, -28, 16, 14);
                    Eye(side * 15, 5, 5.5f, 7.5f);
                    Oval(Pink, side * 24, 17, 7, 4.5f);
                }
                Oval(White, 0, -32, 18, 14);
                CatMouth(12, 0x4a4256);
                break;
            case Animal.Duck:
                Oval(0xffd02b, -4, -44, 7, 13);
                Oval(0xffde4d, 5, -42, 7, 11);
                Oval(0xffde4d, 0, 4, 49, 45);
                Oval(0xffde4d, 0, 14, 53, 35);
                foreach (int side in new[] { -1, 1 })
                {
                    Eye(side * 20, -4);
                    Oval(0xff9e8a, side * 35, 9, 9, 5.5f);
                }
                Oval(0xff8b2c, 0, 19, 25, 14);
                Oval(0xffaa44, 0, 15, 21, 9);
                Smile(-15, 15, 30, 11);
                break;
            case Animal.Bear:
                foreach (int side in new[] { -1, 1 })
                {
                    Oval(0x8f5938, side * 38, -33, 19, 19);
                    Oval(0xdfaf82, side * 38, -33, 10, 10);
                }
                Oval(0xa86b43, 0, 6, 53, 48);
                Oval(0xf4d7b5, 0, 21, 24, 18);
                foreach (int side in new[] { -1, 1 })
                {
                    Eye(side * 21, -4);
                    Oval(Pink, side * 34, 10, 8, 5);
                }
                CatMouth(7);
                break;
            case Animal.Owl:
                foreach (int side in new[] { -1, 1 })
                    Poly(0x7c533c, new PointF(side * 46, -16), new PointF(side * 44, -56), new PointF(side * 16, -34));
                Oval(0x9e7152, 0, 7, 52, 47);
                Oval(0x865d43, 0, 34, 34, 18);
                foreach (int side in new[] { -1, 1 })
                {
                    Oval(0xfbf1de, side * 21, 0, 23, 24);
                    Oval(0xffcf5c, side * 21, 0, 14, 15);
                    Eye(side * 21, 0, 8, 9.5f);
                    Oval(Pink, side * 33, 16, 7, 4.5f);
                }
                Poly(0xffa928, new PointF(-10, 12), new PointF(10, 12), new PointF(0, 29));
                Poly(0xffcc4d, new PointF(-7, 12), new PointF(7, 12), new PointF(0, 21));
                break;
            case Animal.Wolf:
                foreach (int side in new[] { -1, 1 })
                {
                    Ear(side, 0x7b869b, 0xd8dce8);
                    Oval(0x7b869b, side * 46, 17, 13, 11);
                }
                Oval(0x7b869b, 0, 6, 51, 46);
                foreach (int side in new[] { -1, 1 })
                {
                    Oval(0xf4f6fb, side * 21, 24, 25, 20);
                    Oval(0xdde2ee, side * 19, -18, 9, 5);
                }
                Oval(0xf4f6fb, 0, 26, 26, 22);
                foreach (int side in new[] { -1, 1 })
                {
                    Eye(side * 20, -2);
                    Oval(Pink, side * 33, 12, 8, 5);
                }
                CatMouth(10);
                break;
            case Animal.Squirrel:
                foreach (int side in new[] { -1, 1 })
                {
                    Oval(0xd65e28, side * 30, -37, 13, 23);
                    Poly(0xd65e28, new PointF(side * 23, -53), new PointF(side * 34, -62), new PointF(side * 37, -46));
                    Oval(0xffcca3, side * 30, -36, 7, 14);
                }
                Oval(0xe67638, 0, 8, 49, 43);
                foreach (int side in new[] { -1, 1 })
                    Oval(0xfff1da, side * 24, 21, 23, 18);
                Oval(0xfff1da, 0, 24, 25, 19);
                fill.Color = Paint(White);
                g.FillRectangle(fill, -5, 24, 10, 9);
                line.Color = Paint(Ink);
                line.Width = 2;
                g.DrawRectangle(line, -5, 24, 10, 9);
                g.DrawLine(line, 0, 24, 0, 33);
                foreach (int side in new[] { -1, 1 })
                {
                    Eye(side * 19, -2);
                    Oval(Pink, side * 33, 12, 8, 5);
                }
                CatMouth(6);
                break;
            case Animal.Cuckoo:
                Oval(0x5d8ec7, -8, -44, 7, 13);
                Oval(0x73a4db, 1, -47, 8, 15);
                Oval(0x5d8ec7, 10, -43, 7, 12);
                Oval(0x6e9fd6, 0, 7, 49, 45);
                Oval(0xf8f3e6, 0, 31, 33, 20);
                foreach (int side in new[] { -1, 1 })
                {
                    Oval(White, side * 21, -2, 13, 14);
                    Eye(side * 21, -2, 6.5f, 8);
                    Oval(Pink, side * 34, 12, 7.5f, 5);
                }
                Poly(0xffb72b, new PointF(-13, 11), new PointF(13, 11), new PointF(0, 26));
                Poly(0xffd45c, new PointF(-10, 11), new PointF(10, 11), new PointF(0, 19));
                break;
            case Animal.Lion:
                for (int i = 0; i < 12; i++)
                {
                    float a = i * MathF.Tau / 12;
                    Oval(0xe57622, MathF.Cos(a) * 42, 4 + MathF.Sin(a) * 41, 17, 17);
                }
                foreach (int side in new[] { -1, 1 })
                {
                    Oval(0xf7bd4a, side * 31, -28, 13, 13);
                    Oval(Pink, side * 31, -28, 7, 7);
                }
                Oval(0xffca57, 0, 6, 39, 36);
                Oval(0xfff1d4, 0, 20, 20, 14);
                foreach (int side in new[] { -1, 1 })
                {
                    Eye(side * 16, -3, 5.5f, 7.5f);
                    Oval(Pink, side * 27, 9, 7, 4.5f);
                }
                CatMouth(8, 0x6e3b24);
                break;
            case Animal.Elephant:
                foreach (int side in new[] { -1, 1 })
                {
                    Oval(0x88a6c4, side * 42, 6, 20, 32);
                    Oval(0xf4b6c4, side * 43, 8, 12, 21);
                }
                Oval(0x9fb9d4, 0, 2, 41, 39);
                foreach (int side in new[] { -1, 1 })
                {
                    Eye(side * 18, -5, 5.5f, 7.5f);
                    Oval(Pink, side * 28, 9, 7.5f, 5);
                }
                using (var trunk = new GraphicsPath())
                {
                    trunk.AddBezier(0, 10, 0, 35, 3, 49, 20, 46);
                    line.Color = Paint(0x88a6c4);
                    line.Width = 17;
                    g.DrawPath(line, trunk);
                    line.Color = Paint(0x9fb9d4);
                    line.Width = 13;
                    g.DrawPath(line, trunk);
                }
                Oval(0xf4b6c4, 21, 46, 5, 5);
                break;
            case Animal.Monkey:
                foreach (int side in new[] { -1, 1 })
                {
                    Oval(0x995e35, side * 47, 2, 15, 16);
                    Oval(0xf5c89e, side * 47, 2, 9, 10);
                }
                Oval(0x995e35, -3, -42, 7, 11);
                Oval(0x995e35, 5, -40, 6, 10);
                Oval(0x995e35, 0, 5, 46, 44);
                foreach (int side in new[] { -1, 1 })
                    Oval(0xf7cfa8, side * 16, -4, 19, 19);
                Oval(0xf7cfa8, 0, 20, 34, 24);
                foreach (int side in new[] { -1, 1 })
                {
                    Eye(side * 15, -4, 5.5f, 7.5f);
                    Oval(Pink, side * 28, 11, 7.5f, 4.5f);
                    Oval(0x6b3f23, side * 5, 11, 2.5f, 3.5f);
                }
                Smile(-16, 15, 32, 16);
                break;
            case Animal.Zebra:
                for (int i = -2; i <= 2; i++)
                    Oval(i % 2 == 0 ? Ink : White, i * 8, -44 + Math.Abs(i) * 2, 6, 12);
                foreach (int side in new[] { -1, 1 })
                {
                    Poly(White, new PointF(side * 44, -14), new PointF(side * 41, -56), new PointF(side * 14, -35));
                    Poly(Pink, new PointF(side * 38, -22), new PointF(side * 36, -44), new PointF(side * 20, -33));
                }
                using (var head = new GraphicsPath())
                {
                    head.AddEllipse(-47, -42, 94, 92);
                    fill.Color = Paint(White);
                    g.FillPath(fill, head);
                    var clip = g.Save();
                    g.SetClip(head);
                    Poly(Ink, new PointF(-12, -45), new PointF(12, -45), new PointF(0, -18));
                    foreach (int side in new[] { -1, 1 })
                    {
                        Poly(Ink, new PointF(side * 50, -28), new PointF(side * 50, -16), new PointF(side * 16, -22));
                        Poly(Ink, new PointF(side * 50, -6), new PointF(side * 50, 6), new PointF(side * 22, 0));
                        Poly(Ink, new PointF(side * 50, 14), new PointF(side * 50, 26), new PointF(side * 24, 18));
                    }
                    g.Restore(clip);
                }
                foreach (int side in new[] { -1, 1 })
                {
                    Eye(side * 18, -4);
                    Oval(Pink, side * 33, 8, 7, 4.5f);
                }
                Oval(0x5a5669, 0, 28, 29, 19);
                foreach (int side in new[] { -1, 1 })
                    Oval(Ink, side * 10, 23, 4.5f, 3.5f);
                line.Color = Paint(White);
                line.Width = 3;
                g.DrawArc(line, -13, 27, 26, 12, 15, 150);
                break;
            case Animal.Hippo:
                foreach (int side in new[] { -1, 1 })
                {
                    Oval(0x8b7aa8, side * 30, -36, 12, 12);
                    Oval(Pink, side * 30, -36, 6.5f, 6.5f);
                }
                Oval(0x9f8ebd, 0, -4, 41, 36);
                Oval(0xb7a7d4, 0, 21, 50, 28);
                foreach (int side in new[] { -1, 1 })
                {
                    Eye(side * 17, -14, 5.5f, 7.5f);
                    Oval(0x63547d, side * 19, 13, 6.5f, 5);
                    Oval(Pink, side * 36, 18, 8, 5);
                    fill.Color = Paint(White);
                    g.FillRectangle(fill, side * 14 - 4, 30, 8, 7);
                }
                Smile(-22, 18, 44, 16);
                break;
            case Animal.Parrot:
                Oval(0x3ec2e8, -10, -44, 7, 14);
                Oval(0xffd23f, 0, -47, 8, 16);
                Oval(0xff574a, 10, -43, 7, 13);
                using (var head = new GraphicsPath())
                {
                    head.AddEllipse(-48, -39, 96, 92);
                    fill.Color = Paint(0xff574a);
                    g.FillPath(fill, head);
                    var clip = g.Save();
                    g.SetClip(head);
                    foreach (int side in new[] { -1, 1 })
                        Oval(0x3ec2e8, side * 42, 22, 18, 22);
                    Oval(0xffd23f, 0, 44, 28, 16);
                    g.Restore(clip);
                }
                foreach (int side in new[] { -1, 1 })
                {
                    Oval(White, side * 21, -2, 16, 15);
                    Eye(side * 20, -2, 6, 8);
                    Oval(Pink, side * 32, 13, 7, 4.5f);
                }
                Oval(0x4b4259, 0, 24, 11, 10);
                using (var beak = new GraphicsPath())
                {
                    beak.AddBezier(-14, 14, -14, 2, 14, 2, 14, 14);
                    beak.AddBezier(14, 14, 14, 25, 5, 32, 0, 35);
                    beak.AddBezier(0, 35, -5, 29, -14, 23, -14, 14);
                    fill.Color = Paint(0xffba2e);
                    g.FillPath(fill, beak);
                }
                Oval(0xffd86b, 0, 12, 9, 5);
                break;
            case Animal.Crocodile:
                foreach (int side in new[] { -1, 1 })
                    Oval(0x66c454, side * 21, -22, 17, 18);
                Oval(0x78d465, 0, 12, 54, 34);
                Oval(0xc5f09e, 0, 26, 44, 18);
                foreach (int side in new[] { -1, 1 })
                {
                    Oval(White, side * 21, -22, 12, 13);
                    Eye(side * 21, -21, 5.5f, 7);
                    Oval(0x3e7d34, side * 14, 6, 5, 4);
                    Oval(Pink, side * 38, 12, 8, 5);
                    Poly(White, new PointF(side * 18 - 5, 24), new PointF(side * 18 + 5, 24), new PointF(side * 18, 33));
                }
                Poly(White, new PointF(-5, 27), new PointF(5, 27), new PointF(0, 36));
                Smile(-31, 12, 62, 18);
                break;
        }
        return image;

        void RenderClassic(Animal classic)
        {
            int fur = classic switch
            {
                Animal.Kitten => 0xffbd49,
                Animal.Puppy => 0xffcf96,
                Animal.Fox => 0xff7939,
                Animal.Bunny => 0xffdeee,
                _ => 0x92df72
            };
            foreach (int side in new[] { -1, 1 })
            {
                switch (classic)
                {
                    case Animal.Kitten:
                    case Animal.Fox:
                        Ear(side, fur);
                        break;
                    case Animal.Bunny:
                        Oval(fur, side * 23, -28, 15, 34);
                        Oval(Pink, side * 23, -30, 8, 24);
                        break;
                    case Animal.Frog:
                        Oval(fur, side * 28, -22, 23, 24);
                        break;
                }
            }

            int y = classic == Animal.Bunny ? 16 : 6;
            Oval(fur, 0, y, classic == Animal.Frog ? 58 : 53, classic == Animal.Bunny ? 41 : 48);
            if (classic == Animal.Kitten)
            {
                Oval(0xf38937, 0, -31, 5, 11);
                Oval(0xf38937, -14, -31, 4, 8);
                Oval(0xf38937, 14, -31, 4, 8);
            }
            if (classic == Animal.Puppy)
                Oval(0xc87845, -21, y - 4, 17, 20);

            foreach (int side in new[] { -1, 1 })
            {
                int x = side * 21;
                switch (classic)
                {
                    case Animal.Puppy:
                        Oval(0x99533f, side * 45, -6, 16, 29);
                        break;
                    case Animal.Fox:
                        Oval(White, side * 22, 27, 25, 19);
                        break;
                    case Animal.Frog:
                        Oval(White, side * 28, -22, 15, 16);
                        Eye(side * 28, -21);
                        break;
                }
                if (classic != Animal.Frog)
                    Eye(x, y - 3);
                Oval(Pink, side * 33, y + 11, 8, 5);
            }

            if (classic == Animal.Frog)
                Smile(-19, -1, 38, 22);
            else
            {
                if (classic is Animal.Puppy or Animal.Kitten)
                    Oval(White, 0, y + 15, 20, 15);
                CatMouth(y, classic == Animal.Bunny ? 0xed6e90 : Ink);
                if (classic == Animal.Kitten)
                    foreach (int side in new[] { -1, 1 })
                    {
                        line.Color = Paint(Ink);
                        line.Width = 3;
                        g.DrawLine(line, side * 38, 18, side * 57, 14);
                        g.DrawLine(line, side * 38, 24, side * 56, 29);
                    }
            }
        }
    }
}
