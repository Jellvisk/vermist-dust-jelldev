using System.Linq;
using System.Numerics;

namespace Content.Client._VDS.UserInterface.Controls.VectorCanvas;

/// <summary>
/// A point list of vectors, forming a closed polygon.
/// </summary>
[DataDefinition]
public sealed partial class VectorCanvasPolygon : VectorCanvasSlot
{
    private string _points;
    private string _sizes;

    private Vector2[]? _vector2Points;
    private Vector2[]? _vector2Sizes;

    public Vector2[] Vector2Points
    {
        get => _vector2Points ?? VectorCanvas.XamlParseVector2Array(Points);
        set => _vector2Points = value ?? [];
    }
    public Vector2[] Vector2Sizes
    {
        get => _vector2Sizes ?? VectorCanvas.XamlParseVector2Array(Sizes);
        set => _vector2Sizes = value ?? [];
    }

    /// <summary>
    /// A list of our points on the canvas.
    /// </summary>
    [ViewVariables(VVAccess.ReadWrite)]
    public string Points
    {
        get => _points;
        set
        {
            _points = value;
            var parsed = VectorCanvas.XamlParseVector2Array(value);
            Vector2Points = parsed;
        }
    }

    /// <summary>
    /// A list of our point size. A list smaller than <see cref="Points"/> will re-use the last size until match.
    /// </summary>
    [ViewVariables(VVAccess.ReadWrite)]
    public string Sizes
    {
        get => _sizes;
        set
        {
            _sizes = value;
            var parsed = VectorCanvas.XamlParseVector2Array(value);
            Vector2Sizes = parsed;
        }
    }

    // private Vector2[] FitInArray(Vector2[] source, Vector2[] target)
    // {
    //     if (source.Length >= target.Length)
    //         return source;
    //
    //     var lastEntry = source[^1];
    //     var diff = source.Length - target.Length;
    //     var entries = new List<Vector2>(diff);
    //     for (var loop = 0; loop < diff; loop++)
    //     {
    //         entries.Add(lastEntry);
    //     }
    //
    //     return [.. source, .. entries];
    // }

    public override Vector2[] InitPixelPosition()
    {
        return [.. Vector2Points];
    }

    public override Vector2[] InitPixelSize()
    {
        return [.. Vector2Sizes];
    }
}
