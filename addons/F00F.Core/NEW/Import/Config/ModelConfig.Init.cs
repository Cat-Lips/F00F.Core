using Godot;

namespace F00F.NEW;

public partial class ModelConfig
{
    public void Init(CollisionObject3D root, ModelConfig old, ModelConfig @new)
    {
        root.SafeInit(old, @new, OnConfigChanged);

        void OnConfigChanged()
        {
            GLB.PurgeParts(root);
            InitScene(out var model);
            GLB.SetAsPart(model);
            root.AddChild(model);

            void InitScene(out Node model)
            {
                model = Scene?.New<Node>();
                model = model.IsNull()
                    ? CreatePlaceholder()
                    : this.InitScene(model);
            }
        }
    }
}
