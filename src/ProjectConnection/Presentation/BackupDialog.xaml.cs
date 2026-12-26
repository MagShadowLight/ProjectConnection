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

public sealed partial class BackupDialog : ContentDialog
{
    public BackupDialog()
    {
        this.InitializeComponent();
        this.UpdateDialogState();
    }

    public string Password => PasswordInput.Password;

    private void OnEncryptionChanged(object sender, RoutedEventArgs e)
    {
        if (EncryptCheckBox.IsChecked != false)
        {
            PasswordInput.Password = string.Empty;
            ConfirmPasswordInput.Password = string.Empty;
        }
        UpdateDialogState();
    }

    private void OnPasswordChanged(object sender, RoutedEventArgs e) => UpdateDialogState();
    
    private void UpdateDialogState()
    {
        var encrypt = EncryptCheckBox.IsChecked == true;
        var password = PasswordInput.Password;
        var confirmation = ConfirmPasswordInput.Password;
        var hasBothPassword =
            !string.IsNullOrEmpty(password) && 
            !string.IsNullOrEmpty(confirmation);
        var passwordsMatch = hasBothPassword && password.Equals(confirmation);
        
        PasswordPanel.Visibility = encrypt ? Visibility.Visible : Visibility.Collapsed;
        PasswordError.Visibility = encrypt && hasBothPassword && !passwordsMatch
            ? Visibility.Visible
            : Visibility.Collapsed;
        IsPrimaryButtonEnabled = encrypt && passwordsMatch;
    }
}

