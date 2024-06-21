using System;
using Godot;

namespace F00F;

[Tool]
public partial class SlideBar : Container
{
    #region Private

    private Label Sep => field ??= (Label)GetNode(nameof(Sep));
    private Label Title => field ??= (Label)GetNode(nameof(Title));
    private Container Content => field ??= (Container)GetNode(nameof(Content));

    #endregion

    #region Export

    public event Action TitleTextChanged;
    public event Action TitleTextColorChanged;
    public event Action TitleBackColorChanged;

    [Export] public string TitleText { get; set => this.Set(ref field, value, TitleTextChanged); }
    [Export] public WidthGroup TitleWidth { get; set => this.Set(ref field, value, (o, n) => WidthGroup.Init(Title, o, n)); }
    [Export] public Color TitleTextColor { get; set => this.Set(ref field, value, TitleTextColorChanged); }
    [Export] public Color TitleBackColor { get; set => this.Set(ref field, value, TitleBackColorChanged); }

    #endregion

    public event Action IsOpenChanged;
    public event Action KeepOpenChanged;
    public bool IsOpen { get; private set => this.Set(ref field, value, IsOpenChanged); }
    public bool KeepOpen { get; private set => this.Set(ref field, value, KeepOpenChanged); }

    #region Godot

    protected virtual void OnReady() { }
    public sealed override void _Ready()
    {
        InitTitle();
        InitClick();
        InitHover();
        InitState();
        OnReady();

        void InitTitle()
        {
            SetTitleText();
            SetTitleTextColor();
            SetTitleBackColor();

            TitleTextChanged += SetTitleText;
            TitleTextColorChanged += SetTitleTextColor;
            TitleBackColorChanged += SetTitleBackColor;

            void SetTitleText() => Title.Text = TitleText;
            void SetTitleTextColor() => Title.SetTextColor(TitleTextColor.NullIfDefault());
            void SetTitleBackColor() => Title.SetBackColor(TitleBackColor.NullIfDefault());
        }

        void InitClick()
        {
            Title.GuiInput += OnTitleClick;

            void OnTitleClick(InputEvent e)
            {
                if (e.LeftClick())
                    IsOpen = KeepOpen = !KeepOpen;
            }
        }

        void InitHover()
        {
            OnMouseOver(this.MouseOver());
            this.InitMouseOver(OnMouseOver);

            void OnMouseOver(bool MouseOver)
            {
                if (!KeepOpen)
                    IsOpen = MouseOver;
            }
        }

        void InitState()
        {
            SetVisibility();
            IsOpenChanged += SetVisibility;
            Content.VisibilityChanged += OnVisibilityChanged;

            void SetVisibility()
            {
                Sep.Visible = IsOpen;
                Content.Visible = IsOpen;
            }

            void OnVisibilityChanged()
                => IsOpen = Content.Visible;
        }
    }

    #endregion
}
