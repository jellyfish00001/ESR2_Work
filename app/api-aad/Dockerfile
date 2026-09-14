FROM harbor.wistron.com/base_image/aspnet:8.0-jammy AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM harbor.wistron.com/base_image/dotnetsdk:8.0 AS build
WORKDIR /app/api-aad
COPY ./app/api-aad .
WORKDIR "/app/api-aad"

FROM build AS publish
RUN dotnet publish "./src/ERSAPP.API/ERSAPP.API.csproj" -c Release -o /app/publish -r linux-x64

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
MAINTAINER Lyon_Li@wistron.com
ENV ASPNETCORE_ENVIRONMENT=Development
ENV TZ=Asia/Shanghai
ENV LANG=en_US.UTF-8
ENV ASPNETCORE_URLS http://0.0.0.0:80
ENTRYPOINT ["dotnet", "ERSAPP.API.dll"]