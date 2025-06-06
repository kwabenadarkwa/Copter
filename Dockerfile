# Use SDK image for building
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy the entire solution
COPY . .

# Override the RuntimeIdentifier in the project file to match the target platform
RUN dotnet publish "Copter/Copter.csproj" -c Release -o /app/publish \
    --runtime linux-arm64 \
    --self-contained true \
    -p:RuntimeIdentifier=linux-arm64

# Use runtime image
FROM mcr.microsoft.com/dotnet/runtime:9.0
WORKDIR /app

# Install Avalonia dependencies
RUN apt-get update && apt-get install -y --no-install-recommends \
    libx11-6 \
    libxcb1 \
    libxau6 \
    libxdmcp6 \
    libxext6 \
    libfontconfig1 \
    libgl1 \
    libegl1 \
    libglib2.0-0 \
    && rm -rf /var/lib/apt/lists/*

# Copy the build output
COPY --from=build /app/publish .

# Set the entry point
ENTRYPOINT ["./Copter"]
