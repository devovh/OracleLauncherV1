using Oracle_Launcher.GMPanelControls.Pages;
using Oracle_Launcher.Oracle;
using System;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using WebHandler;

namespace Oracle_Launcher.RedeemCode
{
    /// <summary>
    /// Interaction logic for RedeemPopup.xaml
    /// </summary>
    public partial class RedeemPopup : Window
    {
        public RedeemPopup()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            AnimHandler.FadeIn(SystemTray.oracleLauncher.OverlayBlur, 300);
            AnimHandler.FadeIn(this, 300);
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            AnimHandler.FadeOut(SystemTray.oracleLauncher.OverlayBlur, 300);
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void SearchBox_GotFocus(object sender, RoutedEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox.Text == "Promotional Code")
                textBox.Text = string.Empty;
        }

        private void SearchBox_LostFocus(object sender, RoutedEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (string.IsNullOrEmpty(textBox.Text))
                textBox.Text = "Promotional Code";
        }

        private async void BtnRedeem_Click(object sender, RoutedEventArgs e)
        {
            BtnRedeem.IsEnabled = false;
            tbRedeemStatus.Text = "Validating promotional code..";
            tbRedeemStatus.Foreground = ToolHandler.GetColorFromHex("#FFAFAFAF");
            AnimHandler.FadeIn(tbRedeemStatus, 500);
            await Task.Delay(2000);

            try
            {
                var redeemACode = PromotionalCodesClass.RedeemACode.FromJson(
                    await PromotionalCodesClass.GetRedeemACodeJson(
                        OracleLauncher.LoginUsername, OracleLauncher.LoginPassword, tboxCode.Text));
                if (redeemACode != null)
                {
                    // do something with the response
                    if (redeemACode.Redeemed)
                    {
                        tbRedeemStatus.Foreground = ToolHandler.GetColorFromHex("#FF00FF00");
                        tbRedeemStatus.Text = redeemACode.RespondeMsg;
                    }
                    else
                    {
                        tbRedeemStatus.Foreground = ToolHandler.GetColorFromHex("#FFFF0000");
                        tbRedeemStatus.Text = redeemACode.RespondeMsg;
                    }
                }
            }
            catch (Exception ex)
            {
                ExceptionHandler.AskToReport(ex, "RedeemPopup.xaml.cs", "BtnRedeem_Click");
            }
            finally
            {

                BtnRedeem.IsEnabled = true;
            }
        }
    }
}
