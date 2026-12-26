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

public sealed partial class PasswordDialog : ContentDialog
{
    public PasswordDialog()
    {
        this.InitializeComponent();
        UpdateDialogState();
    }

    public string Password => PasswordInput.Password;

    private void OnPasswordChanged(object sender, RoutedEventArgs e) => UpdateDialogState();

    private void UpdateDialogState() => IsPrimaryButtonEnabled = !string.IsNullOrWhiteSpace(Password);
}

