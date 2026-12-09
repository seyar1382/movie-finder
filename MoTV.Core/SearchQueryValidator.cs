namespace MoTV.Core;

public static class SearchQueryValidator
{
  public static bool IsValid(string? query)
  {
    return !string.IsNullOrWhiteSpace(query);
  }
}