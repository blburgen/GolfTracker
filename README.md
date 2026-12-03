# GolfTracker
When golfing you want to keep track of the scoring you do for each course.  This can be the standard 9- and 18-hole courses, but you want to also track your short courses or putting courses also.  This project aims to create a cross-platform app that can be used by a golfer to track their progress.


# Favorite Quote
Brady Burgener - "Believe you can and you're halfway there." — Theodore Roosevelt

Brandon Mount - "You may delay, but time will not." -- Benjamin Franklin 

Garrett Peterson - "We have come from God, and inevitably the myths woven by us will also refelct a splintered fragment of the true light, the eternal truth that is with God" -- J.R.R. Tolkien

Michael Akpan - “Great things are done by a series of small things brought together.” — Vincent van Gogh


## Prerequisites
* [.NET 10.0 SDK](https://microsoft.com)
* .NET MAUI workload (`dotnet workload install maui`)
* Platform-specific tools (Android SDK, Xcode, or Windows App SDK)

## Getting Started
1. Clone the repository and navigate into the project folder:
   ```bash
   cd GolfTracker
   ```
2. Create a `.env` file in the `GolfTracker` folder and add the required keys:
   ```env
   API_KEY=your_api_key_here
   ```
3. Restore dependencies and run the app:
   ```bash
   dotnet restore
   dotnet run
   ```
4. Select your target platform (`windows` or `android`) when prompted.

## Rebuilding from Scratch
Run a clean build if you pull new dependency updates, modify your `.env` file, or encounter cached build errors:
```bash
dotnet clean
dotnet restore
dotnet run
```

# To Test Locally in terminal
1. go into GolfTracker folder
2. make sure you have the .env file in the folder
3. dotnet run
4. choose your operating system (windows, android)
