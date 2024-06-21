using Godot;

namespace F00F;

[Tool, GlobalClass]
public partial class PlayerConfig : CustomResource
{
    [Export] public float MovementSpeed { get; set => this.Set(ref field, value); } = 5.0f;
    [Export] public float JumpStrength { get; set => this.Set(ref field, value); } = 4.5f;
}
