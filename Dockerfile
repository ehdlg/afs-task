FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY afs.sln ./
COPY afs.csproj ./
COPY afs.Tests/afs.Tests.csproj afs.Tests/
RUN dotnet restore

COPY . .
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "afs.dll"]
