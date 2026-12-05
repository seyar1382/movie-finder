namespace MovieFinder.Src.Pages;

public partial class Credit : ContentPage
{
	public Credit()
	{
		InitializeComponent();
	}
	private void BackClick(object? sender, EventArgs e)
    {
        Navigation.PopModalAsync();
    }
}