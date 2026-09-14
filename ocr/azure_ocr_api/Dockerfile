FROM harbor.wistron.com/base_image/aspnet:8.0-jammy AS base
WORKDIR /ocr
EXPOSE 80
EXPOSE 443

FROM harbor.wistron.com/base_image/dotnetsdk:8.0 AS build
WORKDIR /ocr/azure_ocr_api
COPY ./ocr/azure_ocr_api .
WORKDIR "/ocr/azure_ocr_api"

FROM build AS publish
RUN dotnet publish "azure_ocr_api.csproj" -c Release -o /ocr/publish -r linux-x64

FROM base AS final
WORKDIR /ocr
COPY --from=publish /ocr/publish .
MAINTAINER Oscar_zang@wistron.com
ENV ASPNETCORE_ENVIRONMENT=Development
ENV TZ=Asia/Shanghai
ENV LANG=en_US.UTF-8
ENV ASPNETCORE_URLS http://0.0.0.0:80
ENTRYPOINT ["dotnet", "azure_ocr_api.dll"]