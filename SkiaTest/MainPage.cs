using System.Diagnostics;
using Microsoft.UI.Input;
using Windows.System;

namespace SkiaTest;

public sealed partial class MainPage : Page
{
    TextBlock downTextBlock = new TextBlock().Text("DOWN:");
    TextBlock downDeviceId = new TextBlock().Text("\tDeviceId:");
    TextBlock downKey = new TextBlock().Text("\tKey:");
    TextBlock downRepeat = new TextBlock().Text("\tRepeat:");
    TextBlock downScan = new TextBlock().Text("\tScan:");
    TextBlock downIsExtented = new TextBlock().Text("\tIsExtended:");
    TextBlock downIsMenuDown = new TextBlock().Text("\tIsMenuKeyDown:");
    TextBlock downOriginalKey = new TextBlock().Text("\tOriginalKey:");
    TextBlock upTextBlock = new TextBlock().Text("UP:");
    TextBlock upDeviceId = new TextBlock().Text("\tDeviceId:");
    TextBlock upKey = new TextBlock().Text("\tKey:");
    TextBlock upRepeat = new TextBlock().Text("\tRepeat:");
    TextBlock upScan = new TextBlock().Text("\tScan:");
    TextBlock upIsExtented = new TextBlock().Text("\tIsExtended:");
    TextBlock upIsMenuDown = new TextBlock().Text("\tIsMenuKeyDown:");
    TextBlock upOriginalKey = new TextBlock().Text("\tOriginalKey:");
    
    TextBox textBox = new TextBox()
        .PlaceholderText("TextBox")
        .AcceptsReturn(false)
        .IsReadOnly(false)
        .IsSpellCheckEnabled(false)
        .PreventKeyboardDisplayOnProgrammaticFocus(true)
        ;
    Button button = new Button().Content("Button");
    TextBlock focusedTextBlock = new TextBlock().Text("Focused Element: None");
    TextBlock unfocusedTextBlock = new TextBlock().Text("Unfocused Element: None");
    TextBlock characterRecievedTextBlock = new TextBlock().Text("CharacterReceived: None");

    FrameworkElement uiElement = new Grid().Width(200).Height(50).Background(Colors.Pink);

    PressedIndicator menuPressedIndicator = new PressedIndicator().Text("MENU");
    PressedIndicator controlPressedIndicator = new PressedIndicator().Text("CONTROL");
    PressedIndicator shiftPressedIndicator = new PressedIndicator().Text("SHIFT");
    PressedIndicator capsLockPressedIndicator = new PressedIndicator().Text("CAPS LOCK");
    PressedIndicator numLockPressedIndicator = new PressedIndicator().Text("NUM LOCK");


    public MainPage()
    {


        this
            .Background(ThemeResource.Get<Brush>("ApplicationPageBackgroundThemeBrush"))
            .Content(new StackPanel()
                .VerticalAlignment(VerticalAlignment.Top)
                .HorizontalAlignment(HorizontalAlignment.Left)
                .Children(
                    downTextBlock,
                    downDeviceId,
                    downKey,
                    downRepeat,
                    downScan,
                    downIsExtented,
                    downIsMenuDown,
                    downOriginalKey,

                    upTextBlock,
                    upDeviceId,
                    upKey,
                    upRepeat,
                    upScan,
                    upIsExtented,
                    upIsMenuDown,
                    upOriginalKey,

                    textBox,
                    button,
                    uiElement,

                    focusedTextBlock,
                    unfocusedTextBlock,
                    characterRecievedTextBlock,

                    menuPressedIndicator,
                    controlPressedIndicator, 
                    shiftPressedIndicator,
                    capsLockPressedIndicator,
                    numLockPressedIndicator

                )
            );

        /*

        KeyDown += (s, e) =>
        {
            if (e is null)
                return;
            downTextBlock.Text = $"DOWN [{e.DeviceId}] [{e.VirtualKey}] [{e.KeyStatus}]";
        };

        KeyUp += (s, e) =>
        {
            if (e is null)
                return;
            upTextBlock.Text = $"UP [{e.DeviceId}] [{e.VirtualKey}] [{e.KeyStatus}]";
        };

        */

        //KeyUp += OnKeyUp;
        //KeyDown += OnKeyDown;

        button.FocusEngaged += UpdateFocusText;
        textBox.FocusEngaged += UpdateFocusText;
        uiElement.IsTabStop = true;

        FocusDisengaged += OnFocusLost;
        FocusEngaged += OnFocusGained;

        App.AppIsFocusChanged += OnAppIsFocusedChanged;

        textBox.TextChanged += OnTextBoxTextChanged;
        textBox.TextChanging += OnTextBoxTextChanging;
        textBox.BeforeTextChanging += OnTextBoxBeforeTextChanging;

        FocusManager.LostFocus += OnSomethingLostFocus;
        FocusManager.GotFocus += OnSomethingGotFocus;

    }

    private void OnSomethingGotFocus(object? sender, FocusManagerGotFocusEventArgs e)
    {
        focusedTextBlock.Text = $"Focused Element: {e.NewFocusedElement}";
        if (e.NewFocusedElement is null)
            textBox.Focus(FocusState.Programmatic);
    }

    private void OnSomethingLostFocus(object? sender, FocusManagerLostFocusEventArgs e)
    {
        focusedTextBlock.Text = $"Unocused Element: {e.OldFocusedElement}";
    }

    private void OnTextBoxBeforeTextChanging(TextBox sender, TextBoxBeforeTextChangingEventArgs args)
    {
        if (IsMenuDown() || IsControlDown())
        {
            args.Cancel = true;

        }

        else if (AcceptInput())
        {
            var elapsed = DateTime.Now.Subtract(lastKeyDownTime).TotalMilliseconds;
            characterRecievedTextBlock.Text = $"TextInput: [{args.NewText}] elapsed[{elapsed}]";
            Console.WriteLine($"Before Text Changing: [{args.NewText}]");
            args.Cancel = true;
        }
        UpdateFocusText(this, default);

    }

    private void OnTextBoxTextChanging(TextBox sender, TextBoxTextChangingEventArgs args)
    {
        Console.WriteLine($"Text Changing: [{textBox.Text}]");
        
    }

    private void OnTextBoxTextChanged(object sender, TextChangedEventArgs e)
    {
        Console.WriteLine($"Text Changed: [{textBox.Text}]");
    }

    private void OnAppIsFocusedChanged(object? sender, bool e)
    {
        if (e)
            UpdatePressedIndicators();
    }

    private void OnFocusGained(Control sender, FocusEngagedEventArgs args)
    {
        Console.WriteLine("Focus Gained");
    }

    private void OnFocusLost(Control sender, FocusDisengagedEventArgs args)
    {
        Console.WriteLine("Focus Lost");
    }

    private void UpdateFocusText(Control sender, FocusEngagedEventArgs args)
    {
        
    }

    bool AcceptInput(KeyRoutedEventArgs? e = null)
    {
        if (e is not null && e.Key is VirtualKey.Menu or VirtualKey.Control or VirtualKey.Shift)
            return false;

        if (XamlRoot is null)
            return false;

        return FocusManager.GetFocusedElement(XamlRoot) is TextBox t && t == textBox;
    }

    /*
#if WINDOWS
    protected override void OnCharacterReceived(CharacterReceivedRoutedEventArgs e)
    {
        if (AcceptInput())
        {
            var elapsed = DateTime.Now.Subtract(lastKeyDownTime).TotalMilliseconds;
            characterRecievedTextBlock.Text = $"CharacterReceived: [{e.Character}] elapsed[{elapsed}]";
            Console.WriteLine($"[{e.Character}] elapsed[{elapsed}]");
            e.Handled = true;
        }
        base.OnCharacterReceived(e);
    }
#else

#endif
        */


    DateTime lastKeyDownTime = DateTime.MinValue;

    protected override void OnKeyDown(KeyRoutedEventArgs e)
    {
        if (AcceptInput(e))
        {
            lastKeyDownTime = DateTime.Now;
            Console.WriteLine($"DOWN [{e.Key}]");
            //downDeviceId.Text = $"\tDeviceId:[{e.DeviceId}]";
            downKey.Text = $"\tKey:[{e.Key}]";
            //downRepeat.Text = $"\tRepeat:[{e.KeyStatus.RepeatCount}]";
            //downScan.Text = $"\tScan:[{e.KeyStatus.ScanCode}]";
            //downIsExtented.Text = $"\tIsExtended:[{e.KeyStatus.IsExtendedKey}]";
            //downIsMenuDown.Text = $"\tIsMenuKeyDown:[{e.KeyStatus.IsMenuKeyDown}]";
            downOriginalKey.Text = $"\tOriginalKey:[{e.OriginalKey}] {ModKeys()}";
            e.Handled = e.Key is VirtualKey.Tab or VirtualKey.Delete;
            UpdateFocusText(this, default);
        }
        UpdatePressedIndicators();
        base.OnKeyDown(e);
    }

    protected override void OnKeyUp(KeyRoutedEventArgs e)
    {
 
        if (AcceptInput(e))
        {
            Console.WriteLine($"UP [{e.Key}]");
            //upDeviceId.Text = $"\tDeviceId:[{e.DeviceId}]";
            upKey.Text = $"\tKey:[{e.Key}]";
            //upRepeat.Text = $"\tRepeat:[{e.KeyStatus.RepeatCount}]";
            //upScan.Text = $"\tScan:[{e.KeyStatus.ScanCode}]";
            //upIsExtented.Text = $"\tIsExtended:[{e.KeyStatus.IsExtendedKey}]";
            //upIsMenuDown.Text = $"\tIsMenuKeyDown:[{e.KeyStatus.IsMenuKeyDown}]";
            upOriginalKey.Text = $"\tOriginalKey:[{e.OriginalKey}] {ModKeys()}";
            e.Handled = e.Key is VirtualKey.Tab or VirtualKey.Delete;
            UpdateFocusText(this, default);
        }
        UpdatePressedIndicators();
        base.OnKeyUp(e);
    }

    void UpdatePressedIndicators()
    {
        IsMenuDown();
        IsControlDown();
        IsShiftDown();
        IsCapsLockEngaged();
        IsNumLockEngaged();
    }

    bool IsMenuDown()
        => WinUIKeyEngaged(VirtualKey.Menu, Windows.UI.Core.CoreVirtualKeyStates.Down); 

    bool IsControlDown()
        => WinUIKeyEngaged(VirtualKey.Control, Windows.UI.Core.CoreVirtualKeyStates.Down);

    bool IsShiftDown()
        => WinUIKeyEngaged(VirtualKey.Shift, Windows.UI.Core.CoreVirtualKeyStates.Down);    

    bool IsCapsLockEngaged()
        => WinUIKeyEngaged(VirtualKey.CapitalLock, Windows.UI.Core.CoreVirtualKeyStates.Locked);

    bool IsNumLockEngaged()
        => WinUIKeyEngaged(VirtualKey.NumberKeyLock, Windows.UI.Core.CoreVirtualKeyStates.Locked);

    VirtualKey[] modifierKeys = new[] { VirtualKey.Menu, VirtualKey.Control, VirtualKey.Shift};
    string ModKeys()
    {
        var result = "";
        foreach (var key in modifierKeys)
        {
   
            if (WinUIKeyEngaged(key, Windows.UI.Core.CoreVirtualKeyStates.Down))
                result += $"[{key}]";
        }
        return result;
    }


    Windows.UI.Core.CoreVirtualKeyStates WinUIKeyState(VirtualKey key)
        => Microsoft.UI.Xaml.Window.Current?.CoreWindow?.GetKeyState(key) ?? InputKeyboardSource.GetKeyStateForCurrentThread(key);


    bool WinUIKeyEngaged(VirtualKey key, Windows.UI.Core.CoreVirtualKeyStates state)
        => (WinUIKeyState(key) & state) != 0;

    bool WinUIKeyEngaged(VirtualKey key1, VirtualKey key2, Windows.UI.Core.CoreVirtualKeyStates state)
        => ((WinUIKeyState(key1) & state) | (WinUIKeyState(key2) & state)) != 0;

}
