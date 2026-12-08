using System.Linq;
using System.Numerics;
using Robust.Client.UserInterface;
using static Content.Client._VDS.UserInterface.Controls.VectorCanvas.VectorCanvas;

namespace Content.Client._VDS.UserInterface.Controls.VectorCanvas;

/// <summary>
/// Contract that states this is a <see cref="VectorCanvas"/> slot.
/// Positional slot that requests an <see cref="IVectorCanvasBrush"/> via <see cref="BrushKey"/> to fill and handle.
/// </summary>
[ImplicitDataDefinitionForInheritors]
public partial interface IVectorCanvasSlot
{
    /// <summary>
    /// The brush this slot wants to be filled by.
    /// </summary>
    [ViewVariables(VVAccess.ReadWrite)]
    string BrushKey { get; set; }

    /// <summary>
    /// Add this slot to a canvas.
    /// </summary>
    /// <param name="canvas">The canvas to add to.</param>
    void AddSlot(VectorCanvas canvas);

    VectorCanvas Canvas { get; set; }

    int DataCount { get; }

    /// <summary>
    /// Desired pixel position(s) of this slot, placed on <see cref="VectorCanvas.DesignSize"/>.
    /// </summary>
    Vector2[] PixelPosition { get; }

    // /// <summary>
    // /// Normalized <see cref="PixelPosition"/> coordinate(s) of this slot on its <see cref="VectorCanvas"/>.
    // /// </summary>
    // Vector2[] DesignPosition { get; }

    /// <summary>
    /// Our current offset away from our <see cref="PixelPosition"/>, inside the <see cref="VectorCanvas.DesignSize"/>.
    /// </summary>
    Vector2 Offset { get; set; }

    /// <summary>
    /// Desired pixel size(s) of this slot.
    /// </summary>
    Vector2[] PixelSize { get; }

    /// <summary>
    /// Current slot scale(s). Multiplied ontop of <see cref="PixelSize"/>.
    /// </summary>
    Vector2[] Scale { get; set; }

    /// <summary>
    ///
    /// </summary>
    SlotScaleType ScaleType { get; set; }
}

[Virtual]
public abstract partial class VectorCanvasSlot : IVectorCanvasSlot
{
    /// <inheritdoc/>
    [ViewVariables(VVAccess.ReadWrite)]
    public string BrushKey { get; set; } = "default";

    /// <inheritdoc/>
    public void AddSlot(VectorCanvas canvas)
    {
        canvas.Slots.Add(this);
    }

    /// <inheritdoc/>
    public VectorCanvas Canvas { get; set; }

    public virtual int DataCount => Math.Max(PixelPosition.Length, PixelSize.Length);

    #region Position Data

    private Vector2[]? _pixelPosition;

    /// <inheritdoc/>
    public virtual Vector2[] PixelPosition => _pixelPosition ??= InitPixelPosition();

    /// <summary>
    /// Lazily supplies the initial pixel position(s).
    /// </summary>
    /// <returns>List of pixel positions this slot inhabits.</returns>
    public abstract Vector2[] InitPixelPosition();

    /// <summary>
    /// Explicitly move the pixel position(s) on the <see cref="VectorCanvas.DesignSize"/>.
    /// </summary>
    /// <remarks>
    /// Use for custom animations & the like.
    /// </remarks>
    /// <param name="value">Our new position(s)</param>
    public virtual void SetPixelPosition(Vector2[] value)
    {
        _pixelPosition = value;
    }

    #endregion

    #region Offset Data

    private Vector2? _offset;

    /// <inheritdoc/>
    [ViewVariables(VVAccess.ReadWrite)]
    public virtual Vector2 Offset
    {
        get => _offset ??= Vector2.Zero;
        set => _offset = value;
    }

    #endregion

    #region Size Data

    private Vector2[]? _pixelSize;

    /// <inheritdoc/>
    public virtual Vector2[] PixelSize => _pixelSize ??= InitPixelSize();

    /// <summary>
    /// Lazily supplies the initial pixel size(s).
    /// </summary>
    /// <returns>List of pixel sizes this slot has, matching the order of its <see cref="PixelPosition"/>(s).</returns>
    public abstract Vector2[] InitPixelSize();

    /// <summary>
    /// Explicitly change the pixel size(s) of a slot.
    /// </summary>
    /// <remarks>
    /// Use for custom animations & the like.
    /// ONLY CHANGE IF YOU WANT THE ACTUAL DESIGN DATA TO CHANGE. Otherwise, use <see cref="Scale"/> for external
    /// manipulation.
    /// </remarks>
    /// <param name="value">Our new sizes(s)</param>
    public virtual void SetPixelSize(Vector2[] value)
    {
        _pixelSize = value;
    }

    #endregion

    #region Scale Data

    private Vector2[]? _scale;

    /// <inheritdoc/>
    [ViewVariables(VVAccess.ReadWrite)]
    public virtual Vector2[] Scale
    {
        get => _scale ??= InitScale();
        set => _scale = value;
    }

    public virtual Vector2[] InitScale()
    {
        var scale = new Vector2[PixelPosition.Length];
        Array.Fill(scale, Vector2.One);
        return scale;
    }

    /// <inheritdoc/>
    [ViewVariables(VVAccess.ReadWrite)]
    public SlotScaleType ScaleType { get; set; } = SlotScaleType.Fixed;

    #endregion

    public virtual Vector2[] ClampInOrder(Vector2[] values, Vector2[] min, Vector2[] max)
    {
        var clamped = new Vector2[values.Length];

        for (var index = 0; index < values.Length; index++)
        {
            // stay within index
            var lowerBound = min[Math.Min(index, min.Length - 1)];
            var upperBound = max[Math.Min(index, max.Length - 1)];

            clamped[index] = Vector2.Clamp(values[index], lowerBound, upperBound);
        }

        return clamped;
    }
}
