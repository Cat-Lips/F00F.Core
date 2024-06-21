using Godot;

namespace F00F.NEW;

public static partial class GLB
{
    #region Parts

    private static readonly StringName IsGenerated = "_GLB_";

    public static bool IsPart(Node part)
        => part.HasMeta(IsGenerated);

    public static void SetAsPart(Node part)
        => part.SetMeta(IsGenerated, true);

    public static void PurgeParts(CollisionObject3D root)
        => root.RemoveChildren(IsPart);

    #endregion
}
