# Deployment

Build the Blazor WebAssembly project and publish to a static hosting environment (Azure Static Web Apps, S3 + CloudFront, Netlify, etc.).

Example publish command:

    dotnet publish -c Release -o ./publish

Consider enabling trimming and testing the app after publish; trimming can reduce size but may remove required code if not configured correctly.
