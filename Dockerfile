# Use the .NET SDK image for building and publishing
FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src

# Copy the project file and restore dependencies
COPY ["VeriVoxApiGateway.csproj", "."]
RUN dotnet restore "./VeriVoxApiGateway.csproj"

# Copy the entire project and build
COPY . .
WORKDIR "/src/."
RUN dotnet build "VeriVoxApiGateway.csproj" -c Release -o /app/build

# Publish the application
FROM build AS publish
RUN dotnet publish "VeriVoxApiGateway.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Use the ASP.NET base image for runtime
FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS runtime
WORKDIR /app

# Install curl for debugging purposes (if needed)
RUN apt-get update && apt-get install -y curl

# Expose ports 80 and 443 for HTTP and HTTPS traffic
EXPOSE 80
EXPOSE 443

# Copy the published application into the runtime image
COPY --from=publish /app/publish .

# Copy your SSL certificate into the container
COPY ./cert/ApiGatewaySslCertificate.pfx /https/ApiGatewaySslCertificate.pfx

#Copy root certificate into the container
COPY ./cert/MyOrg-RootCA.crt /usr/local/share/ca-certificates/

# Update CA certificates
RUN update-ca-certificates

# Set environment variables for HTTPS
ENV ASPNETCORE_URLS=https://+:443;http://+:80
ENV ASPNETCORE_Kestrel__Certificates__Default__Password=password
ENV ASPNETCORE_Kestrel__Certificates__Default__Path=/https/ApiGatewaySslCertificate.pfx

# Set the entry point for the container
ENTRYPOINT ["dotnet", "VeriVoxApiGateway.dll"]
