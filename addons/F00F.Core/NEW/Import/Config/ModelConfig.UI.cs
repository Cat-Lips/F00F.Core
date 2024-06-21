using System;
using System.Collections.Generic;
using Godot;

namespace F00F.NEW;

using ControlPair = (Control Label, Control EditControl);

public partial class ModelConfig : IEditable<ModelConfig>
{
    public virtual IEnumerable<ControlPair> GetEditControls() => GetEditControls(out var _);
    public IEnumerable<ControlPair> GetEditControls(out Action<ModelConfig> SetData)
    {
        var ec = EditControls(out SetData);
        SetData(this);
        return ec;
    }

    public static IEnumerable<ControlPair> EditControls(out Action<ModelConfig> SetData)
    {
        return UI.Create(out SetData, CreateUI);

        static void CreateUI(UI.IBuilder ui)
            => ui.AddScene(nameof(Scene));
    }
}
