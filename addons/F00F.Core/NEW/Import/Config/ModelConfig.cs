using Godot;

namespace F00F.NEW;

[Tool, GlobalClass]
public partial class ModelConfig : CustomResource
{
    #region Export

    [Export] public PackedScene Scene { get; set => this.Set(ref field, value); }

    #endregion

    protected virtual Node InitScene(Node model)
        => New.Player(model);

    protected virtual Node CreatePlaceholder()
        => New.Player(Colors.Purple, Colors.Red);
}
