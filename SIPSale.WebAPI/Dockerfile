FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY SIPSale.WebAPI/SIPSale.WebAPI.csproj SIPSale.WebAPI/
COPY SIPSale.Application/SIPSale.Application.csproj SIPSale.Application/
COPY SIPSale.Domain/SIPSale.Domain.csproj SIPSale.Domain/
COPY SIPSale.Insfrastructure/SIPSale.Insfrastructure.csproj SIPSale.Insfrastructure/
RUN dotnet restore "SIPSale.WebAPI/SIPSale.WebAPI.csproj"
COPY . .
WORKDIR "/src/SIPSale.WebAPI"
RUN dotnet build "SIPSale.WebAPI.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "SIPSale.WebAPI.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SIPSale.WebAPI.dll"]
