namespace MauiModalPopupIssue
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnOpenSecondWindow_Clicked(object? sender, EventArgs e)
        {
            var popupModal = new PopupPageModal(title: "Close", message: $"Do you want to save your changes?");
            await App.Current!.Windows[0].Navigation.PushModalAsync(popupModal, false);
        }
    }
}
