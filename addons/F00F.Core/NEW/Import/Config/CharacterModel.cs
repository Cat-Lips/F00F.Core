using Godot;

namespace F00F.NEW;

[Tool, GlobalClass]
public partial class CharacterModel : ModelConfig
{
    //protected sealed override Node InitScene(Node model)
    //{
    //    model.RecurseVisible<MeshInstance3D>(x => x.Skin.NotNull(), self: true)
    //        .ForEach(x => GD.PrintT(x.Name, x.GetClass()));

    //    return base.InitScene(model);
    //}
}
