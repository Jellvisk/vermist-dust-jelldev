using System.Linq;
using System.Numerics;
using Content.Client._VDS.UserInterface.Controls.VectorCanvas.Brushes;
using Robust.Client.Graphics;
using Robust.Client.UserInterface;

namespace Content.Client._VDS.UserInterface.Controls.VectorCanvas;

[DataDefinition]
public sealed partial class BrushControl : VectorCanvasBrushControl
{
    /// <inheritdoc/>
    [ViewVariables(VVAccess.ReadWrite)]
    public override string Key { get; set; } = "control";

    public override HashSet<List<VectorCanvasControlMarker>?> Markers { get; set; } = [];

    public override void AddControl(VectorCanvas canvas, IVectorCanvasSlot slot)
    {
        var pixelPos = slot.PixelPosition;

        if (pixelPos.Length < 1)
            return;

        var index = 0;
        var slotMarkers = new List<VectorCanvasControlMarker>(pixelPos.Length);
        foreach (var point in pixelPos)
        {
            var marker = new VectorCanvasControlMarker
            {
                Index = index,
                Key = Key,
                SetSize = slot.PixelSize[index],
            };
            slotMarkers.Add(marker);
            canvas.AddChild(marker);
            index++;
        }
        Markers.Add(slotMarkers);
    }

    public override void UpdateMarker(VectorCanvas canvas, IVectorCanvasSlot slot, VectorCanvasControlMarker marker)
    {
        var (pos, size) = canvas.ArrangeSlot(
            slot.PixelPosition[marker.Index],
            slot.PixelSize[marker.Index],
            slot.Scale[marker.Index],
            slot.Offset,
            slot.ScaleType
        );

        marker.CanvasPosition = pos;
        marker.CanvasSize = size;
    }
}
