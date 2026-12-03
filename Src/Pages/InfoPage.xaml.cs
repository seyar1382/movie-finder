using Microsoft.Maui.Layouts;
using TMDbLib;
using TMDbLib.Client;
using TMDbLib.Objects.Movies;
using Windows.Media.Capture.Core;
namespace MauiTest.Src.Pages;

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


		List<Cast> cast = movieCast.Result.Cast;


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
			Aspect = Aspect.Fill,
		};

		//sets title of page to the movie title
		Title.Text = movie.Title;

		//sets the description to collume 1 to be the description
		infoRows.Add(description,0,0);

		//sets the second colume to be an image
		infoRows.Add(movieImage,1,0);

		//adds the inforows grid to the info block grid on row 2
		informationBlock.Add(infoRows, 0, 1);

		informationBlock.Add(castVertical, 0, 2);
		foreach (var member in cast)
		{
			Grid card = CastMemberCard(member);
			FlexLayout.SetBasis(card, 300);
			FlexLayout.SetGrow(card, 1);
			castLayout.Add(card);
		}
		castVertical.Add(castLayout);

		//informationBlock.Add(castVertical, 0,2);



	}


	private Grid CastMemberCard(Cast member)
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

		Image charcterImage = new Image()
		{
			Source = string.IsNullOrEmpty(member.ProfilePath) ? "placeholder_image.jpeg" : $"https://image.tmdb.org/t/p/w500{member.ProfilePath}",
			WidthRequest = 50,
			Aspect = Aspect.Fill,
		};

		Label charcterName = new Label()
		{
			Text = string.IsNullOrEmpty(member.Character) ? "No charcter name found" : member.Character.ToString(),
		};

		Label actorName = new Label()
		{
			Text = string.IsNullOrEmpty(member.Name) ? "No actor name found" : member.Name.ToString(),
		};

		infoCast.Add(charcterImage, 0,0);
		infoCast.Add(charcterName, 1,0);
		infoCast.Add(actorName, 2,0);



		return infoCast;
	}



}