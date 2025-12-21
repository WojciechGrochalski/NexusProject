FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
User app
WORKDIR /app
EXPOSE 8080


FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["NexusProject.Api", "NexusProject.Api/" ]
COPY ["NexusProject.Logic", "NexusProject.Logic/" ]
COPY ["NexusProject.Repo", "NexusProject.Repo/" ]

RUN dotnet restore "NexusProject.Api/NexusProject.Api.csproj"

RUN dotnet build "NexusProject.Api/NexusProject.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "NexusProject.Api/NexusProject.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false


FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "NexusProject.Api.dll"]