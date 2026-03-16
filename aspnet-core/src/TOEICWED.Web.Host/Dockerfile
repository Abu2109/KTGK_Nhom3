FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /src
COPY ["src/TOEICWED.Web.Host/TOEICWED.Web.Host.csproj", "src/TOEICWED.Web.Host/"]
COPY ["src/TOEICWED.Web.Core/TOEICWED.Web.Core.csproj", "src/TOEICWED.Web.Core/"]
COPY ["src/TOEICWED.Application/TOEICWED.Application.csproj", "src/TOEICWED.Application/"]
COPY ["src/TOEICWED.Core/TOEICWED.Core.csproj", "src/TOEICWED.Core/"]
COPY ["src/TOEICWED.EntityFrameworkCore/TOEICWED.EntityFrameworkCore.csproj", "src/TOEICWED.EntityFrameworkCore/"]
WORKDIR "/src/src/TOEICWED.Web.Host"
RUN dotnet restore 

WORKDIR /src
COPY ["src/TOEICWED.Web.Host", "src/TOEICWED.Web.Host"]
COPY ["src/TOEICWED.Web.Core", "src/TOEICWED.Web.Core"]
COPY ["src/TOEICWED.Application", "src/TOEICWED.Application"]
COPY ["src/TOEICWED.Core", "src/TOEICWED.Core"]
COPY ["src/TOEICWED.EntityFrameworkCore", "src/TOEICWED.EntityFrameworkCore"]
WORKDIR "/src/src/TOEICWED.Web.Host"
RUN dotnet publish -c Release -o /publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0
EXPOSE 80
WORKDIR /app
COPY --from=build /publish .
ENTRYPOINT ["dotnet", "TOEICWED.Web.Host.dll"]
