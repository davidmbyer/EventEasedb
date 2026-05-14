# EventEase

EventEase is a simple Blazor WebAssembly demo app for browsing events and registering attendance.

This repository is a small demo and includes in-memory services for sessions and attendance meant for local development only.

Features
- Browse events
- Event details
- Register for events with client-side validation
- In-memory attendance tracking
- Simple session token stored in localStorage (demo only)

Getting started
1. Install .NET 10 SDK
2. Open the solution in Visual Studio 2026
3. Build and run the Blazor WebAssembly app

Production notes
- Replace in-memory stores with a server-side implementation and persistent database
- Replace demo session handling with proper authentication (Identity/JWT)
- Test trimmed publish builds if PublishTrimmed is enabled

License
MIT
