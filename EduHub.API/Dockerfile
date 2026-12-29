# ── Giai đoạn 1: Build (chứa .NET 10 SDK) ──
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src

# Chép riêng .csproj trước để Docker cache bước dotnet restore
COPY ["EduHub.API/EduHub.API.csproj", "EduHub.API/"]
COPY ["EduHub.Application/EduHub.Application.csproj", "EduHub.Application/"]
COPY ["EduHub.Domain/EduHub.Domain.csproj", "EduHub.Domain/"]
COPY ["EduHub.Infrastructure/EduHub.Infrastructure.csproj", "EduHub.Infrastructure/"]
RUN dotnet restore "EduHub.API/EduHub.API.csproj"

# Chép mã nguồn từng project và publish bản Release
COPY EduHub.Domain/ EduHub.Domain/
COPY EduHub.Application/ EduHub.Application/
COPY EduHub.Infrastructure/ EduHub.Infrastructure/
COPY EduHub.API/ EduHub.API/
RUN dotnet publish "EduHub.API/EduHub.API.csproj" -c Release -o /app/publish --no-restore -p:DebugType=None -p:DebugSymbols=false

# ── Giai đoạn 2: Runtime (chỉ chứa ASP.NET Core runtime, nhẹ và ít bề mặt tấn công) ──
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS runtime
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "EduHub.API.dll"]
