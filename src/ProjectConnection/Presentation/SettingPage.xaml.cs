using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;


namespace ProjectConnection.Presentation;


public sealed partial class SettingPage : Page
{
    public SettingPage()
    {
        this.InitializeComponent();
        Loaded += OnLoaded;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        var app = (ProjectConnection.App)Application.Current;
        app.SetBackupProtectionDialogXamlRoot(XamlRoot!);
        app.SetPasswordDialogXamlRoot(XamlRoot!);
        app.SetConfirmationDialogXamlRoot(XamlRoot!);
    }
}

