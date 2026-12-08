using Robust.Client.Graphics;

namespace Content.Client._VDS.UserInterface.Controls.VectorCanvas;

/// <summary>
/// Simple circle brush, wrapper for <see cref="DrawingHandleScreen.DrawCircle(Vector2, float, Color, bool)"/>.
/// </summary>
[DataDefinition]
public sealed partial class BrushCircle : VectorCanvasBrush
{
    [ViewVariables(VVAccess.ReadWrite)]
    public override string Key { get; set; } = "circle";

    /// <summary>
    /// The color of our fill.
    /// </summary>
    [ViewVariables(VVAccess.ReadWrite)]
    public Color Color { get; set; }

    /// <summary>
    /// If our circle is filled or not.
    /// </summary>
    [ViewVariables(VVAccess.ReadWrite)]
    public bool Filled { get; set; }

    public override void DrawStroke(VectorCanvas canvas, IVectorCanvasSlot slot, DrawingHandleScreen handle)
    {
        var pixelPos = slot.PixelPosition;

        // nothing to draw.
        if (pixelPos.Length < 1)
            return;

        for (var index = 0; index < slot.DataCount; index++)
        {
            var (pos, size) = canvas.ArrangeSlot(
                slot.PixelPosition[Math.Min(index, slot.PixelPosition.Length - 1)],
                slot.PixelSize[Math.Min(index, slot.PixelSize.Length - 1)],
                slot.Scale[Math.Min(index, slot.Scale.Length - 1)],
                slot.Offset,
                slot.ScaleType
            );
            var radius = float.Hypot(size.X, size.Y);
            handle.DrawCircle(pos, radius, Color, Filled);
        }
    }
}
