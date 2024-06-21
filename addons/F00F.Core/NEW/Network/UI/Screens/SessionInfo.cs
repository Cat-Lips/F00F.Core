using Godot;

namespace F00F.NEW;

[Tool]
public partial class SessionInfo : RootView
{
    #region Godot

    protected override void InitReady()
    {
        OnTreeEntered();
        TreeEntered += OnTreeEntered;
        TreeExiting += OnTreeExiting;

        void OnTreeEntered()
        {
            SetState();
            Network.Instance.StateChanged += SetState;
        }

        void OnTreeExiting()
            => Network.Instance.StateChanged -= SetState;

        void SetState()
            => Visible = Network.Instance.HasState;
    }

    #endregion
}
