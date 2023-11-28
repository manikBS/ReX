FROM mcr.microsoft.com/dotnet/aspnet:6.0-focal AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:6.0-focal AS build
WORKDIR /src
COPY ["ReXReportBuilder/ReXReportBuilder.csproj", "ReXReportBuilder/"]
RUN dotnet restore "ReXReportBuilder/ReXReportBuilder.csproj"
COPY . .
WORKDIR "/src/ReXReportBuilder"
RUN dotnet build "ReXReportBuilder.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "ReXReportBuilder.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ReXReportBuilder.dll"]
