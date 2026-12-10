using MovieFinder.Core;

namespace MovieFinder.Tests;

[TestClass]
public class SearchQueryValidatorTests
{
  [TestMethod]
  public void IsValid_ReturnsTrue_WhenQueryContainsText()
  {
    var result = SearchQueryValidator.IsValid("Batman");

    Assert.IsTrue(result);
  }
  [TestMethod]
  public void IsValid_ReturnsFalse_WhenQueryIsEmpty()
  {
    var result = SearchQueryValidator.IsValid("");

    Assert.IsFalse(result);
  }
}