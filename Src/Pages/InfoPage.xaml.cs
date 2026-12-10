using Microsoft.Maui.Layouts;
using Microsoft.VisualBasic;
using TMDbLib;
using TMDbLib.Client;
using TMDbLib.Objects.Movies;
using TMDbLib.Objects.Collections;
using System.Diagnostics;
using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Views;
using TMDbLib.Objects.General;
namespace MovieFinder.Src.Pages;

public partial class InfoPage : ContentPage
{
	public InfoPage(TMDbLib.Objects.Search.SearchMovie movie, TMDbClient client)
	{
		InitializeComponent();

		InfoPageBuilderMovie(movie, client);
	}

	private void BackClick(object? sender, EventArgs e)
	{
		Navigation.PopModalAsync();
	}

	private void InfoPageBuilderMovie(TMDbLib.Objects.Search.SearchMovie movie, TMDbClient client)
	{

		Task<Credits?> movieCast = client.GetMovieCreditsAsync(movie.Id);


		List<Cast> cast = movieCast.Result?.Cast!;


		//List<TMDbLib.Objects.General.Crew>? crew =  movieCast.Result.Crew;

		FlexLayout castLayout = new FlexLayout();
		castLayout.Wrap = FlexWrap.Wrap;

		VerticalStackLayout castVertical = new VerticalStackLayout();

		Grid infoRows = new Grid
		{
			ColumnDefinitions =
			{
				new ColumnDefinition {},
				new ColumnDefinition {Width = 250}
			}
		};


		//gets the description of the film
		Label description = new Label()
		{
			Text = string.IsNullOrEmpty(movie.Overview) ? "No description found" : movie.Overview.ToString(),
		};

		//sets image to the movie one or uses a placeholder if not found
		Image movieImage = new Image()
		{
			Source = string.IsNullOrEmpty(movie.PosterPath) ? "placeholder_image.jpeg" : $"https://image.tmdb.org/t/p/w500{movie.PosterPath}",
			WidthRequest = 200,
			Aspect = Aspect.AspectFit,
		};

		//sets title of page to the movie title
		Title.Text = movie.Title;

		//sets the description to collume 1 to be the description
		infoRows.Add(description, 0, 0);

		//sets the second colume to be an image
		infoRows.Add(movieImage, 1, 0);

		//adds the inforows grid to the info block grid on row 2
		informationBlock.Add(infoRows, 0, 1);

		informationBlock.Add(GetMovieImages(movie, client), 0, 2);

		//informationBlock.Add(GetMovieVideos(movie,client),0,3);

		informationBlock.Add(castVertical, 0, 4);




		foreach (var member in cast)
		{
			Border card = CastMemberCard(member);
			FlexLayout.SetBasis(card, 300);
			FlexLayout.SetGrow(card, 1);
			castLayout.Add(card);
		}
		castVertical.Add(castLayout);

		//informationBlock.Add(castVertical, 0,2);



	}

	private Border GetMovieImages(TMDbLib.Objects.Search.SearchMovie movie, TMDbClient client)
	{

		Border informationCard = new Border();
		informationCard.Style = (Style)Application.Current!.Resources["InformationCard"];

		Border imageBorder = new Border();
		imageBorder.Style = (Style)Application.Current.Resources["ImageBorder"];

		HorizontalStackLayout imageView = new HorizontalStackLayout();

		ScrollView imageScroll = new ScrollView()
		{
			Orientation = ScrollOrientation.Horizontal,
			Content = imageView,
			HorizontalScrollBarVisibility = ScrollBarVisibility.Never
		};

		var images = client.GetMovieImagesAsync(movie.Id);

		images.Wait();

		var backdropImages = images.Result!.Backdrops;

		foreach (var backdrop in backdropImages!)
		{

			Image image = new Image()
			{
				Source = string.IsNullOrEmpty(backdrop.FilePath) ? "placeholder_image.jpeg" : $"https://image.tmdb.org/t/p/w500{backdrop.FilePath}",
				WidthRequest = 400,
				Aspect = Aspect.AspectFit,
			};

			imageView.Add(image);
		}


		informationCard.Content = imageScroll;

		return informationCard;
	}


	// need to setup stuff for osx and android
	private Border GetMovieVideos(TMDbLib.Objects.Search.SearchMovie movie, TMDbClient client)
	{

		Border informationCard = new Border();
		informationCard.Style = (Style)Application.Current!.Resources["InformationCard"];

		Border imageBorder = new Border();
		imageBorder.Style = (Style)Application.Current.Resources["ImageBorder"];

		HorizontalStackLayout imageView = new HorizontalStackLayout();

		ScrollView imageScroll = new ScrollView()
		{
			Orientation = ScrollOrientation.Horizontal,
			Content = imageView
		};

		var videos = client.GetMovieVideosAsync(movie.Id);

		//videos.Wait();


		var movieVideo = videos.Result?.Results;

		foreach (var video in movieVideo!)
		{
			Debug.WriteLine($"https://www.youtube.com/watch?v={video.Key}");

			MediaElement image = new MediaElement()
			{
				Source = $"https://www.youtube.com/{video.Key}",
				WidthRequest = 600,
				HeightRequest = 300,
				Aspect = Aspect.AspectFit,
			};

			imageView.Add(image);
		}


		informationCard.Content = imageScroll;

		return informationCard;
	}

	private Border CastMemberCard(Cast member)
	{


		Grid infoCast = new Grid
		{
			ColumnDefinitions =
			{
				new ColumnDefinition {Width = 100},
				new ColumnDefinition {Width = 100},
				new ColumnDefinition {Width = 100},
			}
		};

		Border informationCard = new Border();
		informationCard.Style = (Style)Application.Current!.Resources["InformationCard"];

		Image charcterImage = new Image()
		{
			Source = string.IsNullOrEmpty(member.ProfilePath) ? "placeholder_image.jpeg" : $"https://image.tmdb.org/t/p/w500{member.ProfilePath}",
			WidthRequest = 100,
			Aspect = Aspect.AspectFit,
		};

		Label charcterName = new Label()
		{
			Text = string.IsNullOrEmpty(member.Character) ? "No charcter name found" : member.Character.ToString(),
		};

		Label actorName = new Label()
		{
			Text = string.IsNullOrEmpty(member.Name) ? "No actor name found" : member.Name.ToString(),
		};

		infoCast.Add(charcterImage, 0, 0);
		infoCast.Add(charcterName, 1, 0);
		infoCast.Add(actorName, 2, 0);

		informationCard.Content = infoCast;


		return informationCard;
	}



}