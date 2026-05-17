FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY apps/api/GiaSach.slnx apps/api/
COPY apps/api/Directory.Build.props apps/api/
COPY apps/api/src/GiaSach.Api/GiaSach.Api.csproj apps/api/src/GiaSach.Api/
COPY apps/api/src/GiaSach.Application/GiaSach.Application.csproj apps/api/src/GiaSach.Application/
COPY apps/api/src/GiaSach.Domain/GiaSach.Domain.csproj apps/api/src/GiaSach.Domain/
COPY apps/api/src/GiaSach.Infrastructure/GiaSach.Infrastructure.csproj apps/api/src/GiaSach.Infrastructure/
RUN dotnet restore apps/api/GiaSach.slnx

COPY apps/api apps/api
RUN dotnet publish apps/api/src/GiaSach.Api/GiaSach.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "GiaSach.Api.dll"]
