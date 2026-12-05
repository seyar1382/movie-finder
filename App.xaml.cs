using MovieFinder.Src.Pages;
using Microsoft.Extensions.DependencyInjection;

namespace MovieFinder;

public partial class App : Application
{
	public App()
	{
		InitializeComponent();
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		return new Window(new MainPage());
	}
}