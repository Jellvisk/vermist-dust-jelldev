using Content.Client.Resources;
using Robust.Client.Graphics;
using Robust.Client.ResourceManagement;
using Robust.Client.UserInterface;

namespace Content.Client._VDS.UserInterface.Controls.VectorCanvas;

[DataDefinition]
public sealed partial class BrushStamp : VectorCanvasBrush
{
    [ViewVariables(VVAccess.ReadWrite)]
    public override string Key { get; set; } = "stamp";

    /// <summary>
    /// Texture path.
    /// </summary>
    [ViewVariables(VVAccess.ReadWrite)]
    public string TexturePath { get; set; }

    /// <summary>
    /// Optional color to modulate the texture by.
    /// </summary>
    [ViewVariables(VVAccess.ReadWrite)]
    public Color? Color { get; set; }

    public override void DrawStroke(VectorCanvas canvas, IVectorCanvasSlot slot, DrawingHandleScreen handle)
    {
        var pixelPos = slot.PixelPosition;
        var texture = canvas.GetTexture(TexturePath);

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

            // TODO: size
            handle.DrawTexture(texture, pos, Color);
        }
    }
}
