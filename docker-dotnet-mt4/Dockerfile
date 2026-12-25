FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY bot.csproj wmt4api.dll Program.cs ./
RUN dotnet publish bot.csproj -c Release -o /app

FROM mcr.microsoft.com/dotnet/runtime:10.0
COPY --from=build /app /app
USER app
CMD ["dotnet", "/app/bot.dll"]
