namespace UnoGroupBox;

public sealed partial class GroupBox : ContentControl
{
    public object Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    public DataTemplate HeaderTemplate
    {
        get => (DataTemplate) GetValue(HeaderTemplateProperty);
        set => SetValue(HeaderTemplateProperty, value);
    }

    public GroupBoxTheme Theme
    {
        get => (GroupBoxTheme) GetValue(ThemeProperty);
        set => SetValue(ThemeProperty, value);
    }

    public static readonly DependencyProperty HeaderProperty =
        DependencyProperty.Register(nameof(Header), typeof(object), typeof(GroupBox), new PropertyMetadata(null));

    public static readonly DependencyProperty HeaderTemplateProperty =
        DependencyProperty.Register(nameof(HeaderTemplate), typeof(DataTemplate), typeof(GroupBox), new PropertyMetadata(null));

    public static readonly DependencyProperty ThemeProperty =
        DependencyProperty.Register(nameof(Theme), typeof(GroupBoxTheme), typeof(GroupBox),
            new PropertyMetadata(GroupBoxTheme.Fluent, OnThemeChanged));

    public GroupBox()
    {
        DefaultStyleKey = typeof(GroupBox);
        Loaded += OnLoaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e) => ApplyTheme();

    protected override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        ApplyTheme();
    }

    private static void OnThemeChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
        ((GroupBox) sender).ApplyTheme();

    private void ApplyTheme()
    {
        string state = Theme switch
        {
            GroupBoxTheme.Material => nameof(GroupBoxTheme.Material),
            GroupBoxTheme.Cupertino => nameof(GroupBoxTheme.Cupertino),
            _ => nameof(GroupBoxTheme.Fluent)
        };

        VisualStateManager.GoToState(this, state, true);
    }
}
