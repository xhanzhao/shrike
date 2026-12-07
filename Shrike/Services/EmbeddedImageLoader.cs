using System.Reflection;
using Eto.Drawing;

namespace Shrike.Services;

public static class EmbeddedImageLoader
{
    public static Bitmap? LoadBitmap(
        string resourceName)
    {
        var assembly =
            Assembly.GetExecutingAssembly();

        using var stream =
            assembly.GetManifestResourceStream(
                resourceName);

        if (stream is null)
            return null;

        return new Bitmap(stream);
    }

    /// <summary>
    /// Loads an embedded .ico with all of its sizes, so a control
    /// can pick the sharpest one for its size and the screen scale.
    /// </summary>
    public static Icon? LoadIcon(
        string resourceName)
    {
        var assembly =
            Assembly.GetExecutingAssembly();

        using var stream =
            assembly.GetManifestResourceStream(
                resourceName);

        if (stream is null)
            return null;

        // Copied so the icon does not depend on the resource
        // stream staying open after this method returns.
        var copy =
            new MemoryStream();

        stream.CopyTo(copy);
        copy.Position = 0;

        return new Icon(copy);
    }
}
