# Sierra Tango Forum

A lightweight .NET 8 Razor Pages application built to demonstrate GET and POST methods of a REST API being utilised.

## Phase 1 Requirements

* Retrieve posts from the JSONPlaceholder REST API
* Display posts in a responsive Bootstrap layout
* Create new posts using a REST API POST request
* Posts ordered by newest first (ID Descending)

## Technologies

* .NET 8
* ASP.NET Core Razor Pages
* Bootstrap 5
* C#
* JSON

## Running the project

### Prerequisites

* .NET 8 SDK
* Visual Studio (recommended) or alternative IDE which supports .NET 8 development

### Local Setup

Clone the repository by running the below bash command within your preferred Git client or CLI:

```
git clone https://www.github.com/leeb242/SierraTangoForum
```

Next, open the solution within Visual Studio or navigate to the project folder in the File Explorer and run the below commands in the CLI:

```
dotnet restore
dotnet run
```

The application will then be available in your browser using the local URL shown in the console or Visual Studio.

## Live Demo

The application is hosted [here](http://sierratangoforum.runasp.net) using MonsterASP - a GitHub workflow was used to publish the app to allow it to be hosted there.

## Notes

This project uses the JSONPlaceholder API for demonstration purposes. The API accepts create requests and returns a successful response but does not permanently store new posts. Because of this, any posts created during testing will not appear in future GET requests.

## Project Structure

* `Pages/` - Razor Pages and page models
* `API/` - REST API client responsible for communicating with JSONPlaceholder
* `Components/` - Shared models used throughout the application

## Approach

The aim was to keep the application simple and easy to follow while following common practices. The REST API logic has been separated from the page model to keep responsibilities clear and make the code easier to maintain.

## Phase 2 Requirements

* Apply validation rules to the input fields (e.g. checking for empty inputs, restrict 'User ID' field to either create new ID or list existing)
* Include API support for PUT and DELETE methods
* Clear fields after successful form submission

## Future Improvements
* Set up pagination to make navigation of posts easier
* Display either a 'Success', 'Warning' or 'Error' message based upon HTTP response status code
* Improve the 'Card' element used to display a post by showing a profile picture placeholder, randomly generated username and post count
* Use dependency injection to improve the realibility of the API HTTP client
