using System.Collections.Generic;
using Godot;

namespace F00F;

public interface IPlayer : ITarget, IActive, IEditableProvider
{
    IEnumerable<StringName> IEditableProvider.EditableItems => ["Model", "Config"];

    PlayerInput Input { get; set; }
    NEW.ModelConfig Model { get; set; }
    PlayerConfig Config { get; set; }

    StringName Name { get; }

    bool Grounded { get; }
    Vector3 Velocity { get; }
}
