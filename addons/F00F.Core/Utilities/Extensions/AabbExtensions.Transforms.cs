using Godot;

namespace F00F;

public static class AabbExtensions_Transforms
{
    public static Aabb Scaled(this in Aabb bb, float scale)
        => bb.TransformedBy(Transform3D.Identity.Scaled(Vector3.One * scale));

    public static Aabb Grounded(this in Aabb bb)
        => new(new(-bb.Size.X * .5f, 0, -bb.Size.Z * .5f), bb.Size);

    public static Vector3 GetBaseCenter(this in Aabb bb)
        => bb.GetCenter().With(y: bb.Position.Y);
}
