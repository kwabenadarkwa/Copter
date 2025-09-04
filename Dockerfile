FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy the entire solution
COPY . .

RUN dotnet add Copter/Copter.csproj package SkiaSharp --version 3.116.1
RUN dotnet add Copter/Copter.csproj package SkiaSharp.NativeAssets.Linux --version 3.116.1

# Build and publish
RUN dotnet publish "Copter/Copter.csproj" -c Release -o /app/publish \
    --runtime linux-arm64 \
    --self-contained true \
    -p:RuntimeIdentifier=linux-arm64

# Prepare native libraries
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS native-libs
WORKDIR /native-libs
RUN apt-get update && apt-get install -y unzip wget
RUN wget -q https://www.nuget.org/api/v2/package/SkiaSharp.NativeAssets.Linux/3.116.1 -O skiasharp.nupkg
RUN unzip skiasharp.nupkg -d ./skiasharp

# Final runtime image
FROM mcr.microsoft.com/dotnet/runtime:9.0
WORKDIR /app

# Install Avalonia dependencies (X11 and rendering libraries)
RUN apt-get update && apt-get install -y --no-install-recommends \
    libx11-6 \
    libxcb1 \
    libxau6 \
    libxdmcp6 \
    libxext6 \
    libice6 \
    libsm6 \
    libxt6 \
    libxcursor1 \
    libxfixes3 \
    libxi6 \
    libxinerama1 \
    libxrandr2 \
    libxrender1 \
    libfontconfig1 \
    libgl1 \
    libegl1 \
    libglib2.0-0 \
    libwayland-client0 \
    libwayland-cursor0 \
    libwayland-egl1 \
    && rm -rf /var/lib/apt/lists/*

# Copy the native SkiaSharp library from preparation stage
COPY --from=native-libs /native-libs/skiasharp/runtimes/linux-arm64/native/libSkiaSharp.so /usr/lib/
RUN chmod +x /usr/lib/libSkiaSharp.so
RUN ln -sf /usr/lib/libSkiaSharp.so /usr/lib/libSkiaSharp.so.116

# Copy the built application
COPY --from=build /app/publish .

# Set up environment variables
ENV LD_LIBRARY_PATH=/usr/lib:/app
ENV SKIASHARP_LIBRARYPATH=/usr/lib

# Start the application
ENTRYPOINT ["./Copter"]
