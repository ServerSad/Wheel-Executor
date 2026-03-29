#nullable disable
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Animation;

namespace WheelExec
{
    public partial class SplashWindow : Window
    {
        public SplashWindow() => InitializeComponent();

        private async void Window_Loaded(object s, RoutedEventArgs e)
        {
            SettingsManager.Load();
            HotkeyManager.Load();
            WheelConfig.Load();

            var cfg = WheelConfig.Current;
            if (cfg.Theme == "Custom" && cfg.CustomThemePalette?.Length >= 14)
                ThemeManager.ApplyCustomPalette(cfg.CustomThemePalette);
            else
                ThemeManager.Apply(cfg.Theme switch
                {
                    "Purple"      => AppTheme.Purple,
                    "Crimson"     => AppTheme.Crimson,
                    "WhitePurple" => AppTheme.WhitePurple,
                    _             => AppTheme.Dark,
                });
            ThemeApplicator.ApplyToApp();

            var spin = new DoubleAnimation(0, 360, TimeSpan.FromSeconds(1.8)) { RepeatBehavior = RepeatBehavior.Forever };
            WheelRot.BeginAnimation(System.Windows.Media.RotateTransform.AngleProperty, spin);

            await Task.Delay(150); Fade(TitleLbl, 350);
            await Task.Delay(200); Fade(CreditLbl, 350); Fade(LoadTxt, 350);
            await Task.Delay(250);

            var barAnim = new DoubleAnimation(0, 328, TimeSpan.FromMilliseconds(1600));
            barAnim.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut };
            LoadBar.BeginAnimation(WidthProperty, barAnim);

            LoadTxt.Text = "Starting server\u2026";
            _ = Task.Run(async () => { try { await Cosmic.Initialize(); await Cosmic.WaitForReady(); } catch { } });
            await Task.Delay(550); LoadTxt.Text = "Loading workspace\u2026";
            await Task.Delay(400); LoadTxt.Text = "Almost ready\u2026";
            await Task.Delay(400); LoadTxt.Text = "Done!";
            await Task.Delay(350);

            var fo = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(280));
            fo.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn };
            fo.Completed += (_, _) =>
            {
                var home          = new HomeWindow();
                var editor        = new EditorWindow();
                var hub           = new HubWindow();
                var settings      = new SettingsFloatWindow();
                var clientManager = new ClientManagerWindow();

                WindowManager.Init(home, editor, hub, settings, clientManager);

                var sidebar = new SidebarWindow();
                sidebar.Show();

                home.AnimateShow();
                Application.Current.MainWindow = home;
                Close();
            };
            BeginAnimation(OpacityProperty, fo);
        }

        private static void Fade(UIElement el, int ms)
        {
            var a = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(ms));
            a.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
            el.BeginAnimation(OpacityProperty, a);
        }
    }
}
