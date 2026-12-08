using System.Linq;
using System.Numerics;
using Robust.Client.Graphics;
using Robust.Shared.Utility;

namespace Content.Client._VDS.UserInterface.Controls.VectorCanvas;

/// <summary>
/// Simple circle brush, wrapper for <see cref="DrawingHandleScreen.DrawCircle(Vector2, float, Color, bool)"/>.
/// </summary>
[DataDefinition]
public sealed partial class BrushFill : VectorCanvasBrush
{
    [ViewVariables(VVAccess.ReadWrite)]
    public override string Key { get; set; } = "fill";

    /// <summary>
    /// The color of our primitive.
    /// </summary>
    [ViewVariables(VVAccess.ReadWrite)]
    public Color Color { get; set; }

    [ViewVariables(VVAccess.ReadWrite)]
    public DrawPrimitiveTopology Topology { get; set; } = DrawPrimitiveTopology.TriangleFan;

    public override void DrawStroke(VectorCanvas canvas, IVectorCanvasSlot slot, DrawingHandleScreen handle)
    {
        var pixelPos = slot.PixelPosition;

        // nothing to draw.
        if (pixelPos.Length == 0)
            return;

        var posList = new List<Vector2>(slot.DataCount);
        for (var index = 0; index < slot.DataCount; index++)
        {
            var (pos, size) = canvas.ArrangeSlot(
                slot.PixelPosition[Math.Min(index, slot.PixelPosition.Length - 1)],
                slot.PixelSize[Math.Min(index, slot.PixelSize.Length - 1)],
                slot.Scale[Math.Min(index, slot.Scale.Length - 1)],
                slot.Offset,
                slot.ScaleType
            );

            posList.Add(pos);
        }

        // we need to close loop!!!
        posList.Add(posList[0]);

        handle.DrawPrimitives(Topology, posList, Color);
    }
}
