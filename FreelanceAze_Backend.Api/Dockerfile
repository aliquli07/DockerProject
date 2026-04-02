FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["FreelanceAze_Backend.sln", "./"]
COPY ["FreelanceAze_Backend.Api/FreelanceAze_Backend.Api.csproj", "FreelanceAze_Backend.Api/"]
COPY ["FreelanceAze_Backend.Application/FreelanceAze_Backend.Application.csproj", "FreelanceAze_Backend.Application/"]
COPY ["FreelanceAze_Backend.Domain/FreelanceAze_Backend.Domain.csproj", "FreelanceAze_Backend.Domain/"]
COPY ["FreelanceAze_Backend.Infrastructure/FreelanceAze_Backend.Infrastructure.csproj", "FreelanceAze_Backend.Infrastructure/"]
COPY ["FreelanceAze_Backend.Persistence/FreelanceAze_Backend.Persistence.csproj", "FreelanceAze_Backend.Persistence/"]
COPY ["FreelanceAze_Backend.Worker/FreelanceAze_Backend.Worker.csproj", "FreelanceAze_Backend.Worker/"]

RUN dotnet restore "FreelanceAze_Backend.Api/FreelanceAze_Backend.Api.csproj"

COPY . .
RUN dotnet publish "FreelanceAze_Backend.Api/FreelanceAze_Backend.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "FreelanceAze_Backend.Api.dll"]
