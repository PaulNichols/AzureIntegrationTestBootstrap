# Functions Container Hosting Example

This folder shows the minimal Dockerfile shape for running the sample Functions app in a container.

It is a hosting example, not an emulator.

Typical flow:

1. Publish the Functions app.
2. Copy the publish output into `published/`.
3. Build the image.
4. Run the container locally or in CI.

Example:

```powershell
dotnet publish ..\..\src\Bootstrap.Functions\Bootstrap.Functions\Bootstrap.Functions.csproj -c Release -o .\published
docker build -t bootstrap-functions .
docker run --rm -p 8080:80 bootstrap-functions
```
