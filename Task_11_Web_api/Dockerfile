FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["Task_11_Web_api.csproj", "./"]
RUN dotnet restore "Task_11_Web_api.csproj"

COPY . .
RUN dotnet build "Task_11_Web_api.csproj" -c Release -o /app/build

# Run migrations here
RUN dotnet tool install --global dotnet-ef --version 9.0.11
ENV PATH="${PATH}:/root/.dotnet/tools"

# Publish
FROM build AS publish
# 1. Publish the main app
RUN dotnet publish "Task_11_Web_api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# 2. Add this step to create the migrations bundle
RUN dotnet ef migrations bundle --project "Task_11_Web_api.csproj" --output /app/publish/migrate

# Final runtime image
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

COPY --from=publish /app/publish .

COPY entrypoint.sh .
RUN chmod +x entrypoint.sh

EXPOSE 8080 8081
ENTRYPOINT ["./entrypoint.sh"]