using Godot;
using static Godot.DisplayServer;

namespace F00F.NEW;

[Tool]
public partial class Test3D : Game3D
{
    #region Private

    protected Node World => field ??= GetNode("World");
    protected Options Options => field ??= (Options)UX.GetNode("Options");
    protected Settings Settings => field ??= (Settings)UX.GetNode("Settings");
    private ResourcePreloader Preload => field ??= (ResourcePreloader)World.GetNode("Preload");

    #endregion

    protected virtual void InitOptions() { }
    protected virtual void InitWorld(in Vector3 spawn) { }
    protected virtual void InitCamera(in Vector3 spawn)
    {
        Camera.LookAtFromPosition(
            spawn + Camera.Config.TargetFollowOffset * 2,
            spawn + Camera.Config.TargetLookAtOffset * 2);
    }

    #region Godot

    protected sealed override void OnReady()
    {
        InitSettings();
        InitOptions();
        InitWorld();

        void InitOptions()
        {
            AddNetworkControls();
            AddDisplayOptions();
            AddWorldOptions();
            this.InitOptions();
            AddDebugOptions();
            AddPerfMetrics();
        }

        void InitSettings()
        {
            UpdateSettings();
            Camera.TargetChanged += UpdateSettings;

            void UpdateSettings()
            {
                Settings.Clear();
                if (Camera.Target is IEditableProvider ep)
                {
                    var folded = false;
                    foreach (var name in ep.EditableItems)
                    {
                        Settings.AddGroup(name, GetTargetConfig(name), cfg => SetTargetConfig(name, cfg), folded);
                        folded = true;
                    }
                }
                else if (Camera.Target.NotNull())
                {
                    var config = GetTargetConfig("Config"); if (config.IsNull()) return;
                    Settings.SetData("Config", config, cfg => SetTargetConfig("Config", cfg));
                }

                IEditable GetTargetConfig(StringName name) => (IEditable)Camera.Target.Get(name).Obj;
                void SetTargetConfig(StringName name, IEditable cfg) => Camera.Target.Set(name, (Resource)cfg);
            }
        }
    }

    protected sealed override bool OnUnhandledKeyInput(InputEventKey e)
    {
        return this.Handle(e.IsActionJustPressed(MyInput.ToggleVSync), ToggleVSync)
            || this.Handle(e.IsActionJustPressed(MyInput.ToggleValues), ToggleValues);

        void ToggleVSync()
            => IX.VSyncMode = Options.Visible && IX.VSyncMode is VSyncMode.Enabled ? VSyncMode.Disabled : VSyncMode.Enabled;

        void ToggleValues()
            => Settings.Activate(Options.Visible = !Options.Visible);
    }

    #endregion
}
