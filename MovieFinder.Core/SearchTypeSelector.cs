namespace MovieFinder.Core;

public class SearchTypeSelector
{
  public string CurrentType { get; private set; } = "Movies";

  public void SelectMovies()
  {
    CurrentType = "Movies";
  }

  public void SelectShows()
  {
    CurrentType = "TV Shows";
  }
}
