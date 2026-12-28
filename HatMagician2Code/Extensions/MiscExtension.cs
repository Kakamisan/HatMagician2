using Godot;
using MegaCrit.Sts2.Core.HoverTips;

namespace HatMagician2.HatMagician2Code.Extensions;

public static class MiscExtension
{
    public static HoverTipAlignment GetHoverTipAlignment(this Node2D node, float threshold = 0.75f)
    {
        return node.GlobalPosition.X <= node.GetViewport().GetVisibleRect().Size.X * (double) threshold ? HoverTipAlignment.Right : HoverTipAlignment.Left;
    }
}