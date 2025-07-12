FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 5261

ENV ASPNETCORE_URLS=http://+:5261

USER app
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG configuration=Release
WORKDIR /src
COPY ["src/BlazorUI/BlazorUI.csproj", "src/BlazorUI/"]
RUN dotnet restore "src/BlazorUI/BlazorUI.csproj"
COPY . .
WORKDIR "/src/src/BlazorUI"
RUN dotnet build "BlazorUI.csproj" -c $configuration -o /app/build

FROM build AS publish
ARG configuration=Release
RUN dotnet publish "BlazorUI.csproj" -c $configuration -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "BlazorUI.dll"]
