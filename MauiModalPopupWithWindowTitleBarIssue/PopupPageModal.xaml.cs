using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace MauiModalPopupIssue;

public partial class PopupPageModal : ContentPage
{
    public bool? Result { get; private set; } = null;
    public string Title { get; private set; } = "";
    public string Message { get; private set; } = "";

    public PopupPageModal(string title, string message)
    {
        Title = title;
        Message = message;

        InitializeComponent();

        BindingContext = this;
    }

    private async void Yes_Clicked(object sender, EventArgs e)
	{
        Result = true;
        await Navigation.PopModalAsync();
    }

    private async void No_Clicked(object sender, EventArgs e)
    {
        Result = false;
        await Navigation.PopModalAsync();
    }

    private async void Cancel_Clicked(object sender, EventArgs e)
    {
        Result = null;
        await Navigation.PopModalAsync();
    }
}