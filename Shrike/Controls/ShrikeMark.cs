using Eto.Drawing;
using Eto.Forms;

namespace Shrike.Controls;

/// <summary>
/// Shrike's color mark, drawn as vector shapes so it stays sharp
/// at every size and display scale. The shapes are laid out on a
/// 24 x 24 grid and scaled to the control's size. The same artwork
/// is in Resources/Shrike.ico for places that need an image file.
/// </summary>
public sealed class ShrikeMark : Drawable
{
    private const float GridSize = 24f;

    private static readonly Color Ink =
        Color.FromRgb(0x1B1A19);

    private static readonly Color Light =
        Color.FromRgb(0xF4F4F2);

    private const string Silhouette =
        "M 20.50 4.09 C 20.51 3.88 20.55 3.67 20.54 3.45 C 20.52 3.23 20.49 2.98 20.41 2.75 C 20.33 2.53 20.23 2.33 20.09 2.11 C 19.94 1.88 19.83 1.64 19.55 1.43 C 19.27 1.23 18.82 1.00 18.41 0.88 C 18.01 0.76 17.56 0.69 17.14 0.71 C 16.72 0.74 16.30 0.80 15.89 1.01 C 15.47 1.23 15.02 1.54 14.63 1.99 C 14.24 2.43 13.92 3.12 13.54 3.68 C 13.16 4.24 12.79 4.82 12.36 5.35 C 11.93 5.88 11.42 6.34 10.97 6.86 C 10.52 7.39 10.05 7.92 9.65 8.51 C 9.24 9.10 8.85 9.77 8.51 10.41 C 8.16 11.05 7.86 11.72 7.58 12.34 C 7.31 12.95 7.10 13.53 6.86 14.12 C 7.29 13.74 7.65 13.36 8.14 12.96 C 8.62 12.57 9.10 12.20 9.76 11.76 C 10.42 11.32 11.23 10.83 12.08 10.32 C 12.93 9.80 13.94 9.22 14.87 8.67 C 14.49 9.15 14.22 9.65 13.75 10.11 C 13.29 10.57 12.71 10.99 12.08 11.41 C 11.45 11.83 10.65 12.23 9.99 12.61 C 9.34 13.00 8.66 13.36 8.14 13.73 C 7.62 14.10 7.29 14.46 6.86 14.82 C 6.73 14.99 6.57 15.17 6.47 15.33 C 6.36 15.48 6.31 15.61 6.23 15.75 C 6.42 15.63 6.61 15.50 6.79 15.40 C 6.97 15.29 7.15 15.21 7.33 15.12 C 6.44 16.32 5.56 17.51 4.66 18.72 C 3.75 19.92 2.82 21.14 1.90 22.36 C 1.87 22.54 1.77 22.74 1.80 22.89 C 1.84 23.05 2.02 23.16 2.13 23.29 C 2.43 23.19 2.73 23.12 3.03 23.01 C 3.34 22.89 3.65 22.73 3.96 22.59 C 4.76 21.49 5.57 20.33 6.35 19.27 C 7.14 18.21 7.90 17.25 8.67 16.23 C 9.20 15.90 9.74 15.49 10.27 15.24 C 10.80 14.98 11.35 14.81 11.85 14.73 C 12.34 14.64 12.78 14.82 13.24 14.75 C 13.71 14.68 14.12 14.54 14.63 14.29 C 15.15 14.03 15.77 13.71 16.33 13.24 C 16.88 12.78 17.51 12.12 17.95 11.50 C 18.39 10.88 18.73 10.16 18.97 9.53 C 19.21 8.90 19.27 8.27 19.39 7.74 C 19.51 7.21 19.58 6.77 19.69 6.35 C 19.80 5.93 19.93 5.61 20.06 5.24 C 20.20 4.86 20.36 4.47 20.50 4.09 Z";

    private const string Belly =
        "M 15.33 4.84 L 25.54 2.52 L 25.54 17.02 L 10.23 17.02 C 12.08 14.82 14.63 13.66 15.56 12.03 C 15.91 10.64 15.56 9.48 14.87 8.79 C 15.21 7.63 15.45 6.23 15.33 4.84 Z";

    private const string Supercilium =
        "M 14.40 3.62 C 14.75 2.99 15.39 2.62 16.14 2.29 C 16.95 2.00 17.77 2.06 18.58 2.27 C 19.27 2.46 19.85 2.70 20.34 3.04 C 20.27 3.22 20.15 3.33 19.91 3.36 C 19.16 3.10 18.46 2.64 17.79 2.58 C 16.95 2.64 16.03 3.10 14.40 3.62 Z";

    private const string Mask =
        "M 20.67 2.55 C 19.74 2.57 19.04 2.64 18.23 2.71 C 16.95 2.82 15.56 3.33 14.52 3.80 C 14.05 4.15 13.88 4.61 14.00 5.19 C 14.52 5.48 15.10 5.42 15.56 5.14 C 16.14 4.67 16.61 4.44 17.07 4.32 C 18.11 4.19 19.27 4.31 20.67 4.33 Z";

    private const string Wing =
        "M 15.10 7.97 C 14.17 7.39 13.01 6.70 11.73 6.47 L 4.66 10.41 L 4.19 18.76 L 6.05 17.49 C 7.91 16.67 9.76 15.75 11.62 15.05 C 13.47 14.35 14.98 13.43 15.56 12.03 C 15.91 10.64 15.56 9.48 15.10 7.97 Z";

    private const string WingBar =
        "M 6.86 14.24 C 7.91 12.96 9.30 11.80 10.34 11.11 C 11.85 10.18 13.47 9.25 14.87 8.67 C 14.40 9.48 13.71 10.29 12.89 10.99 C 10.69 12.15 8.49 13.43 6.80 14.82 Z";

    private const string Tail =
        "M 7.09 15.05 C 5.59 17.14 3.73 19.69 2.17 22.08 C 1.87 22.53 1.71 23.01 1.83 23.29 C 2.11 23.45 2.80 23.24 3.89 22.78 C 5.35 20.62 6.98 18.41 8.49 16.44 C 8.14 15.75 7.67 15.28 7.09 15.05 Z";

    private const string Beak =
        "M 19.27 2.69 C 20.20 2.62 21.30 2.96 21.99 3.54 C 22.22 3.89 22.24 4.26 22.10 4.59 C 21.94 4.36 21.73 4.25 21.48 4.25 C 20.78 4.25 19.97 4.30 19.04 4.26 Z";

    private const string Branch =
        "M 9.53 20.10 C 11.62 18.99 13.36 18.07 15.10 17.49 C 16.84 16.91 18.81 16.33 20.67 15.86 M 11.39 19.11 C 11.27 18.65 11.15 18.30 11.15 17.83 M 18.11 16.56 C 18.58 16.09 19.04 15.86 19.62 15.75";

    private const string Legs =
        "M 12.66 14.59 C 13.01 15.40 13.42 16.21 13.88 17.20 M 14.75 14.59 C 15.21 15.28 15.74 15.98 16.32 16.62 M 13.88 17.31 C 14.34 17.21 14.82 17.25 15.05 17.53 C 15.19 17.70 15.19 17.90 15.07 18.07 M 13.91 17.37 C 14.24 17.53 14.47 17.79 14.54 18.11 M 13.88 17.32 C 13.57 17.37 13.31 17.56 13.19 17.86 M 16.32 16.72 C 16.77 16.61 17.23 16.63 17.46 16.88 C 17.60 17.05 17.60 17.25 17.49 17.42 M 16.35 16.77 C 16.67 16.91 16.91 17.14 16.98 17.46 M 16.32 16.72 C 16.00 16.77 15.75 16.95 15.63 17.25";

    public ShrikeMark(
        int size)
    {
        Size =
            new Size(
                size,
                size);
    }

    protected override void OnPaint(
        PaintEventArgs e)
    {
        base.OnPaint(e);

        var g = e.Graphics;

        g.AntiAlias = true;

        var scale =
            Math.Min(
                Width,
                Height) / GridSize;

        g.SaveTransform();
        g.ScaleTransform(scale);

        // Branch and legs sit behind the body.
        StrokePath(
            g,
            Branch,
            Color.FromRgb(0x7D746C),
            1.39f);

        StrokePath(
            g,
            Legs,
            Color.FromRgb(0x2B2826),
            0.75f);

        var silhouette =
            ParsePath(
                Silhouette);

        g.FillPath(
            VerticalGradient(
                Color.FromRgb(0xCDD0D4),
                Color.FromRgb(0xA4A8AE),
                0.67f,
                15.28f),
            silhouette);

        // Belly, brow, mask and wing are cut to the body shape.
        g.SaveTransform();
        g.SetClip(
            silhouette);

        g.FillPath(
            VerticalGradient(
                Color.FromRgb(0xFFFFFF),
                Color.FromRgb(0xE2E4E7),
                3.68f,
                15.28f),
            ParsePath(
                Belly));

        g.FillPath(
            Light,
            ParsePath(
                Supercilium));

        g.FillPath(
            Ink,
            ParsePath(
                Mask));

        g.FillPath(
            DarkGradient(),
            ParsePath(
                Wing));

        g.ResetClip();
        g.RestoreTransform();

        g.FillPath(
            Light,
            ParsePath(
                WingBar));

        g.FillPath(
            DarkGradient(),
            ParsePath(
                Tail));

        g.FillPath(
            Ink,
            ParsePath(
                Beak));

        const float eyeRadius = 0.37f;

        g.FillEllipse(
            Colors.White,
            18.30f - eyeRadius,
            3.15f - eyeRadius,
            eyeRadius * 2,
            eyeRadius * 2);

        g.RestoreTransform();
    }

    private static Brush VerticalGradient(
        Color top,
        Color bottom,
        float topY,
        float bottomY)
    {
        return new LinearGradientBrush(
            top,
            bottom,
            new PointF(0, topY),
            new PointF(0, bottomY));
    }

    private static Brush DarkGradient()
    {
        return new LinearGradientBrush(
            Color.FromRgb(0x4A4643),
            Ink,
            new PointF(15.10f, 7.16f),
            new PointF(3.50f, 22.82f));
    }

    private static void StrokePath(
        Graphics g,
        string data,
        Color color,
        float width)
    {
        using var pen =
            new Pen(
                color,
                width)
            {
                LineCap = PenLineCap.Round,
                LineJoin = PenLineJoin.Round
            };

        g.DrawPath(
            pen,
            ParsePath(
                data,
                closeFigures: false));
    }

    /// <summary>
    /// Reads the absolute M, L, C and Z commands that the shapes
    /// above are written in.
    /// </summary>
    private static GraphicsPath ParsePath(
        string data,
        bool closeFigures = true)
    {
        var path =
            new GraphicsPath();

        var tokens =
            data.Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries);

        var i = 0;
        var current = PointF.Empty;

        float Next() =>
            float.Parse(
                tokens[i++],
                System.Globalization.CultureInfo.InvariantCulture);

        while (i < tokens.Length)
        {
            switch (tokens[i++])
            {
                case "M":
                    path.StartFigure();
                    current = new PointF(Next(), Next());
                    path.MoveTo(current);
                    break;

                case "L":
                    var to = new PointF(Next(), Next());
                    path.LineTo(to);
                    current = to;
                    break;

                case "C":
                    var c1 = new PointF(Next(), Next());
                    var c2 = new PointF(Next(), Next());
                    var end = new PointF(Next(), Next());
                    path.AddBezier(current, c1, c2, end);
                    current = end;
                    break;

                case "Z":
                    if (closeFigures)
                        path.CloseFigure();
                    break;
            }
        }

        return path;
    }
}
