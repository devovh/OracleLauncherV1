using Oracle_Launcher.Oracle;
using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using WebHandler;

namespace Oracle_Launcher.FrontPages.VotePageControls.Childs
{
    /// <summary>
    /// Interaction logic for VoteRow.xaml
    /// </summary>
    public partial class VoteRow : UserControl
    {
        public long pVoteSiteId;
        public string pVoteSiteName;
        public long pVoteCooldownSecLeft;
        public string pVoteImageUrl;
        public string pVoteLink;
        public long pVotePoints;

        private DispatcherTimer voteTimer = new DispatcherTimer();
        private DispatcherTimer clickTimer = new DispatcherTimer();

        TimeSpan m_vote_click_antispam_cd = TimeSpan.FromMilliseconds(0); // ms

        public VoteRow(long _voteSiteId, string _voteSiteName, long _voteCooldownSecLeft, string _voteImageUrl, string _voteLink, long _votePoints)
        {
            InitializeComponent();
            pVoteSiteId = _voteSiteId;
            pVoteSiteName = _voteSiteName;
            pVoteCooldownSecLeft = _voteCooldownSecLeft;
            pVoteImageUrl = _voteImageUrl;
            pVoteLink = _voteLink;
            pVotePoints = _votePoints;
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            VoteSiteName.Content = pVoteSiteName;

            StartVoteTimerCooldown();
            StartClickTimerCooldown();

            if (pVoteCooldownSecLeft != 0)
            {
                VoteImage.Cursor = Cursors.Arrow;
                VoteImage.Opacity = 0.5;
            }

            ToolHandler.SetImageSource(VoteImage, pVoteImageUrl, UriKind.Absolute);

            VoteImage.Tag = pVoteLink;

            VotePointsReward.Text = pVotePoints.ToString();

        }

        private void StartVoteTimerCooldown()
        {
            voteTimer.Interval = TimeSpan.FromSeconds(1); // tick every 1 sec
            voteTimer.Tick += VoteTimerTick;
            voteTimer.Start();
        }

        private void VoteTimerTick(object sender, EventArgs e)
        {
            VoteImageSpinner.Stop();

            if (pVoteCooldownSecLeft <= 0)
            {
                pVoteCooldownSecLeft = 0;

                VoteCooldown.Text = "READY";
                VoteCooldown.Foreground = ToolHandler.GetColorFromHex("#FF8F8F8F");

                VoteImage.IsEnabled = true;
                VoteImage.Opacity = 1;
            }
            else
            {
                pVoteCooldownSecLeft -= 1;

                TimeSpan time = TimeSpan.FromSeconds(pVoteCooldownSecLeft);

                VoteCooldown.Text = time.ToString(@"hh\:mm\:ss");
                VoteCooldown.Foreground = System.Windows.Media.Brushes.Red;

                VoteImage.IsEnabled = false;
                VoteImage.Opacity = 0.5;
            }
        }

        private void StartClickTimerCooldown()
        {
            clickTimer.Interval = TimeSpan.FromMilliseconds(100); // tick every 100ms
            clickTimer.Tick += ClickTimerTick;
            clickTimer.Start();
        }

        private void ClickTimerTick(object sender, EventArgs e)
        {
            if (m_vote_click_antispam_cd <= TimeSpan.FromMilliseconds(0))
            {
                m_vote_click_antispam_cd = TimeSpan.FromMilliseconds(0);
            }
            else
            {
                m_vote_click_antispam_cd -= TimeSpan.FromMilliseconds(100);
            }
        }

        private void VoteSiteName_Click(object sender, RoutedEventArgs e)
        {
            ToolHandler.CopyButtonTextToClipboard(sender as Button);
        }

        private async void VoteImage_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (m_vote_click_antispam_cd <= TimeSpan.FromMilliseconds(0))
            {
                m_vote_click_antispam_cd = TimeSpan.FromMilliseconds(3000); // -- antispam click

                try
                {
                    if (pVoteCooldownSecLeft <= 0)
                    {
                        Process.Start(VoteImage.Tag.ToString());

                        var voteResponse = AuthClass.VoteClickResponse.FromJson(await AuthClass.SelfVoteClick(OracleLauncher.LoginUsername, OracleLauncher.LoginPassword, pVoteSiteId.ToString()));

                        if (voteResponse.VoteRegistered)
                        {
                            SystemTray.oracleLauncher.votePage.LoadVotePage();
                            SystemTray.oracleLauncher.userPanel.UpdateAccountBalance();
                        }
                    }
                }
                catch (Exception ex)
                {
                    ExceptionHandler.AskToReport(ex, "VoteRow.xaml.cs", "VoteImage_MouseLeftButtonDown");
                }
            }
            else
            {
                MessageBox.Show("Please take it slowly..");
            }
        }
    }
}
