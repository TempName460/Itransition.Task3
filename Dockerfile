FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY Itransition.Task3/*.csproj ./Itransition.Task3/
RUN dotnet restore ./Itransition.Task3/*.csproj

COPY . .
RUN dotnet publish ./Itransition.Task3/*.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:10000
EXPOSE 10000

ENTRYPOINT ["dotnet", "Itransition.Task3.dll"]
