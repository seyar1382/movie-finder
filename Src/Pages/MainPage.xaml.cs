// using RestSharp;
using System.ComponentModel;
using MovieFinder.Src.Pages;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Layouts;
using MovieFinder.Core;
using TMDbLib.Client;
using System.Diagnostics;
using TMDbLib.Objects.Movies;


namespace MovieFinder;

public partial class MainPage : ContentPage
{
	private TMDbClient client;

	private int currentPage = 0;

	public MainPage()
	{
		InitializeComponent();

		client = new TMDbClient("96b0f176afcf825ea97b650615c47a02");

		motvLogo.Source = Application.Current?.RequestedTheme == AppTheme.Dark ? "motv.png" : "logo_light.svg";
	}

	async void OnScroll(object sender, ScrolledEventArgs e)
	{
		double localHight = movieResults.DesiredSize.Height;
		double currentHeight = e.ScrollY;

		if (currentHeight >= localHight - 20000)
		{
			string query = searchBar.Text;
			currentPage ++;
			if (searchTypeSelector.CurrentType == "Movies")
			{
				// Search for movies using the TMDb API
				var movies = await client.SearchMovieAsync(query, currentPage);

				foreach (var movie in movies?.Results ?? [])
				{

					cardCreation(movie, null);

				}
			}
			else
			{
				// search for TV shows using the TMDb API
				var shows = await client.SearchTvShowAsync(query, currentPage);
				foreach (var show in shows?.Results ?? [])
				{
					cardCreation(null, show);
				}
			}
		};
		

		Debug.WriteLine(e.ScrollY, localHight.ToString());
	}


	private async void OnSearchClicked(object? sender, EventArgs e)
	{


		movieResults.Children.Clear();

		currentPage = 1;
		

		string query = searchBar.Text;

		SearchQueryValidator.IsValid(query);

		// if (string.IsNullOrWhiteSpace(query))
		// 	return;

		try
		{

			if (searchTypeSelector.CurrentType == "Movies")
			{
				// Search for movies using the TMDb API
				var movies = await client.SearchMovieAsync(query);

				foreach (var movie in movies?.Results ?? [])
				{

					cardCreation(movie, null!);

				}
			}
			else
			{
				// search for TV shows using the TMDb API
				var shows = await client.SearchTvShowAsync(query);
				foreach (var show in shows?.Results ?? [])
				{
					cardCreation(null!, show);
				}
			}



		}
		catch (Exception ex)
		{
			Console.WriteLine($"ERROR: {ex.Message}");
		}
	}


	


	// going to be used to make a button?
	internal void buttonTemplate()
	{

	}

	// function used internally to load info page
	internal void infoPageLoad(TMDbLib.Objects.Search.SearchMovie movie)
	{
		Navigation.PushModalAsync(new MovieFinder.Src.Pages.InfoPage(movie, client));
	}
	internal void CreditPage(object sender, EventArgs e)
	{
		Navigation.PushModalAsync(new Credit());
	}

	// private string searchType = "Movies";
	private readonly SearchTypeSelector searchTypeSelector = new();

	private void OnShowsTabClicked(object sender, EventArgs e)
	{
		// searchType = "TV Shows";
		searchTypeSelector.SelectShows();
		showTab.BackgroundColor = (Color)Application.Current!.Resources["Secondary"];
		movieTab.BackgroundColor = (Color)Application.Current!.Resources["HoverDark"];
	}

	private void OnMoviesTabClicked(object sender, EventArgs e)
	{
		// searchType = "Movies";
		searchTypeSelector.SelectMovies();
		showTab.BackgroundColor = (Color)Application.Current!.Resources["HoverDark"];
		movieTab.BackgroundColor = (Color)Application.Current!.Resources["Secondary"];
	}




	// function used in the creation of creating the movie cards 
	internal async void cardCreation(TMDbLib.Objects.Search.SearchMovie movie, TMDbLib.Objects.Search.SearchTv show)
	{
		String titleName;
		String rating;
		String overview;
		String posterPath;

		if (movie != null)
		{
			titleName = movie.Title ?? "No title available.";
			rating = movie.VoteAverage.ToString("F1");
			overview = movie.Overview ?? "No overview available.";
			posterPath = movie.PosterPath!;
		}
		else
		{
			titleName = show.Name ?? "No title available.";
			rating = show.VoteAverage.ToString("F1");
			overview = show.Overview ?? "No overview available.";
			posterPath = show.PosterPath!;
		}




		Border informationCard = new Border();
		informationCard.Style = (Style)Application.Current!.Resources["InformationCard"];

		// sets the size the information cards, and taking the available space
		FlexLayout.SetBasis(informationCard, 600);
		FlexLayout.SetGrow(informationCard, 1);

		//defines all the text parts
		Label title = new Label()
		{
			Text = titleName,
			FontSize = 24
		};

		Label ratingLabel = new Label()
		{
			Text = rating
		};

		Label overviewLabel = new Label()
		{
			Text = overview,
			LineBreakMode = LineBreakMode.WordWrap,
			HorizontalOptions = LayoutOptions.Fill
		};

		Border imageBorder = new Border();
		imageBorder.Style = (Style)Application.Current.Resources["ImageBorder"];

		Image thumbnail = new Image()
		{
			// if the poster path is null, it will use a default image.
			Source = string.IsNullOrEmpty(posterPath) ? "placeholder_image.jpeg" : $"https://image.tmdb.org/t/p/w500{posterPath}",
			WidthRequest = 200,
			Aspect = Aspect.Fill
		};

		imageBorder.Content = thumbnail;

		//creates a vertical stack
		VerticalStackLayout movieDetails = new VerticalStackLayout();
		movieDetails.MaximumWidthRequest = 360; // do not touch this
		movieDetails.HorizontalOptions = LayoutOptions.Fill;

		//adds children to the verticall stack
		movieDetails.Children.Add(title);
		movieDetails.Children.Add(ratingLabel);
		movieDetails.Children.Add(overviewLabel);

		//initialize a Grid layout
		Grid content = new Grid
		{
			ColumnDefinitions =
			{
				new ColumnDefinition {Width = 220},
				new ColumnDefinition {Width = GridLength.Star}
			}
		};

		TapGestureRecognizer infoPage = new TapGestureRecognizer();


		infoPage.Tapped += (sender, e) =>
		{
			if (movie == null)
			{
				Debug.WriteLine($"Not implemented...");
			}
			else
			{
				infoPageLoad(movie!);
			}
			
		};


			


		// applying hover effect. the grid changes colour when the pointer hovers over it.
		PointerGestureRecognizer pointer = new PointerGestureRecognizer();
		pointer.PointerEntered += (sender, e) =>
		{
			// content.BackgroundColor = Color.FromArgb("#FF35213E");
			content.BackgroundColor =
				Application.Current.RequestedTheme == AppTheme.Dark
				? (Color)Application.Current.Resources["HoverDark"]
				: (Color)Application.Current.Resources["HoverLight"];
		};

		pointer.PointerExited += (sender, e) =>
		{
			// content.BackgroundColor = Color.FromArgb("#FF27192E");
			content.BackgroundColor =
				Application.Current.RequestedTheme == AppTheme.Dark
				? (Color)Application.Current.Resources["Gray600"]
				: (Color)Application.Current.Resources["CardLight"];
		};

		content.GestureRecognizers.Add(infoPage);
		content.GestureRecognizers.Add(pointer);

		try
		{
			var providers = await client.GetMovieWatchProvidersAsync(movie!.Id);
			var ukProviders = providers?.Results?["GB"];

			foreach (var provider in ukProviders?.Buy ?? [])
			{
				Label movieProvider = new Label()
				{
					Text = $"Streaming on: {provider.ProviderName}"
				};
				movieDetails.Children.Add(movieProvider);
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine($"Error finding the service: {ex.Message}");
		}

		//adds the thumbnail to the grid with details next to it
		content.Add(imageBorder, 0, 0);
		content.Add(movieDetails, 1, 0);

		informationCard.Content = content;

		//adds the information card on the movieresults flexlayout

		movieResults.Children.Add(informationCard);
	}

}
