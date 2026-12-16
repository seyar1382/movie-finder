# MoTV - Movie and TV Show Finder

## 1. Description

MoTV is a cross-platform .NET MAUI application built with C# for discovering movies and TV shows. Powered by The Movie Database (TMDB), it lets users search titles, switch between movie and TV show results, and view posters, ratings, summaries, cast details, and UK streaming providers.

## 2. Purpose

The purpose of this program is to create a method to find new movies and TV shows and find information on the movies, such as ratings, a plot synopsis, who produced and directed it, the date it came out, the main actors in the movie or TV series, the movie poster, images and videos relating to the movie or TV series, and reviews.

## 3. Main Features

- Search and discover any movie.
- Search and discover TV Shows.
- Light mode and dark mode themes.
- Appealing UI and user interactions using hover effects.
- Complete responsiveness in desktops and tablets.
- Get a preview of the movie/tv show and data such as thumnail,
  title, rating, overview and streaming platforms.
- Access more information such as images and casts members about the
  individual movies/tv shows by clicking on them.

## 4. Technical Requirements

-

## 5. Installation Instructions

## 6. Running the Application

## 7. How to Use the Application

- Enter a title and click search:

  ![Movie Search Demo](demos/movie_search.gif)

- Select `TV Shows` tab to search for TV Shows:

  ![TV Shows Search Demo](demos/show_search.gif)

- Click on any movie card for more information about the movie:

  ![Info Page Demo](demos/info-page.gif)

## 8. Project Files

```text
movie-finder/
├── Src/
│   ├── Liibrary/            # File-handling utilities
│   └── Pages/               # Main, information, and credits pages
│       ├── Credit.xaml
│       ├── Credit.xaml.cs
│       ├── InfoPage.xaml
│       ├── InfoPage.xaml.cs
│       ├── MainPage.xaml
│       └── MainPage.xaml.cs
├── MovieFinder.Core/        # Shared search validation and type-selection logic
│   ├── SearchQueryValidator.cs
│   ├── SearchTypeSelector.cs
│   └── MovieFinder.Core.csproj
├── MovieFinder.Tests/       # MSTest unit tests
│   ├── SearchQueryValidatorTests.cs
│   ├── SearchTypeSelectorTests.cs
│   └── MovieFinder.Tests.csproj
├── App.xaml                 # Application-level resources
├── App.xaml.cs              # MAUI application startup
├── MauiProgram.cs           # MAUI host and dependency configuration
├── MovieFinder.csproj       # Main application project
├── global.json              # Required .NET SDK configuration
└── README.md                # Project documentation
```

## 9. Deployment

- The application is deployed on GitHub, and is accessible through the following link:
  ```text
  https://github.com/seyar1382/movie-finder
  ```

## 10. Limitations

- Layout issues in vertical mobile devices.
- No available info page for TV Shows due to time constraints.
- Poor performance on computers with low RAM.
- No search filter option.

## 11. Future Improvements

- Implementing the info page for TV shows.
- Implementing a search filter option based on release date or genre.
- Improving responsiveness for mobile devices.
- Enhancing performance by applying lazy loading.

## 12. Maintenance

- Fix bugs and implement reported features.
- Apply more automated testing to ensure the functionality of the application.
- Monitor the performance of the application.
- Apply regular updates and commit to GitHub.
