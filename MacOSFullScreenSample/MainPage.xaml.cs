namespace MacOSFullScreenSample
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
#if MACCATALYST
            FullScreenHelper.ToggleFullScreen();
#else
            DisplayAlert("Info", "Full screen mode is not supported on this platform.", "OK");
#endif
        }
    }
}
