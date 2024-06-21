using System.Collections.Generic;
using Godot;

namespace F00F;

public interface IEditableProvider
{
    IEnumerable<StringName> EditableItems => ["Config"];
}
