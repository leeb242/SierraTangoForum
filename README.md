# Sierra Tango Forum

A lightweight .NET 8 Razor Pages application built to demonstrate GET and POST methods of a REST API being utilised.

## Phase 1 Specification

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

### Running locally

Clone the repository:

```bash
git clone <github.com/leeb242/SierraTangoForum>
```

Open the solution in Visual Studio or navigate to the project folder and run:

```bash
dotnet restore
dotnet run
```

The application will then be available in your browser using the local URL shown in the console or Visual Studio.

## Live Demo

The application is deployed and can be accessed here:

<sierratangoforum.runasp.net>

## Notes

This project uses the JSONPlaceholder API for demonstration purposes. The API accepts create requests and returns a successful response but does not permanently store new posts. Because of this any posts created during testing will not appear in future GET requests.

## Project Structure

* `Pages/` - Razor Pages and page models
* `API/` - REST API client responsible for communicating with JSONPlaceholder
* `Components/` - Shared models used throughout the application

## Approach

The aim was to keep the application simple and easy to follow while following common ASP.NET Core practices. The REST API logic has been separated from the page model to keep responsibilities clear and make the code easier to maintain. The project focuses on readability over unnecessary complexity while still demonstrating asynchronous API calls, JSON deserialisation and Razor Pages model binding.