using MovieFinder.Core;
namespace MovieFinder.Tests;

[TestClass]
public class SearchTypeSelectorTests
{
	[TestMethod]
	public void SelectMovies_SetsCurrentTypeToMovies()
	{
		var selector = new SearchTypeSelector();

		selector.SelectMovies();

		Assert.AreEqual("Movies", selector.CurrentType);
	}
	[TestMethod]
	public void SelectShows_SetsCurrentTypeToTVShows()
	{
		var selector = new SearchTypeSelector();

		selector.SelectShows();

		Assert.AreEqual("TV Shows", selector.CurrentType);
	}
}
