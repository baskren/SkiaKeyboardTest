using System;
using System.Collections.Generic;
using System.Text;

namespace SkiaTest;

internal partial class PressedIndicator : UserControl
{
    // PSEUDOCODE / PLAN:
    // 1. Add a using for System.Runtime.Versioning.
    // 2. Mark the static DependencyProperty fields with [SupportedOSPlatform("windows10.0.17763.0")]
    //    so the analyzer knows these members are platform-specific.
    // 3. Keep the rest of the file unchanged to preserve behavior.
    // This avoids CA1416 by annotating the call sites that invoke Windows-only APIs.

    public static DependencyProperty TextProperty = DependencyProperty.Register(
        nameof(Text),
        typeof(string),
        typeof(PressedIndicator),
        new PropertyMetadata(string.Empty, OnTextChanged));

    private static void OnTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not PressedIndicator indicator)
            return;
        indicator.textBlock.Text = (string)e.NewValue ?? string.Empty;
    }

    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    public static DependencyProperty IsPressedProperty = DependencyProperty.Register(
        nameof(IsPressed),
        typeof(bool),
        typeof(PressedIndicator),
        new PropertyMetadata(false, OnIsPressedChanged));

    private static void OnIsPressedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not PressedIndicator indicator)
            return;

        indicator.border.Background = new SolidColorBrush((bool)e.NewValue ? Colors.Gray : Colors.Transparent);
    }
    public bool IsPressed
    {         
        get => (bool)GetValue(IsPressedProperty);
        set => SetValue(IsPressedProperty, value);
    }

    TextBlock textBlock = new TextBlock()
        .Text("")
        .HorizontalAlignment(HorizontalAlignment.Center)
        .VerticalAlignment(VerticalAlignment.Center);

    Border border = new Border()
        .Width(200)
        .Height(40)
        .BorderBrush(Colors.Red)
        .CornerRadius(10);

    public PressedIndicator()
    {
        Content = 
            border
                .Child(textBlock);
    }
}
