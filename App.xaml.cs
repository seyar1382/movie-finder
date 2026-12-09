using MoTV.Src.Pages;
using Microsoft.Extensions.DependencyInjection;

namespace MoTV;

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