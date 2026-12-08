using System.Numerics;
using Robust.Client.Graphics;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;
using Robust.Client.UserInterface.XAML;

namespace Content.Client._VDS.UserInterface.Controls.VectorCanvas.Brushes;

/// <summary>
/// Abstract canvas control to be used as a container or for events.
/// </summary>
public sealed class VectorCanvasControlMarker : Container
{
    public required int Index { get; init; }

    [ViewVariables(VVAccess.ReadWrite)]
    public string Key { get; set; } = "control";

    [ViewVariables(VVAccess.ReadWrite)]
    public Vector2 CanvasPosition { get; set; }

    [ViewVariables(VVAccess.ReadWrite)]
    public Vector2 CanvasSize { get; set; }


    public VectorCanvasControlMarker()
    {
        RobustXamlLoader.Load(this);
    }
}
