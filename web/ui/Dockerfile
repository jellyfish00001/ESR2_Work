# FROM harbor.wistron.com/base_image/ng-cli-karma:15.2.7 AS build
FROM harbor.wistron.com/base_image/ng-cli-karma:20.3.3 AS build
# FROM harbor-k8s.wzs.wistron.com.cn/base_image/ng-cli-karma AS build
WORKDIR /web/ui
COPY ./web/ui .

RUN if [ -f package-lock.json ]; then rm -r package-lock.json; fi \
  && if [ -f yarn.lock ]; then rm -r yarn.lock; fi \
  && npm cache clean -f

# 添加重试机制
RUN npm i --legacy-peer-deps --verbose
# RUN npm i --legacy-peer-deps || npm i --legacy-peer-deps || npm i --legacy-peer-deps

RUN npm run build

FROM harbor.wistron.com/base_image/nginx-unprivileged:1.27 AS base

LABEL maintainer="MLH810@wistron.com"
ENV TZ=Asia/Shanghai
ENV LANG=en_US.UTF-8
COPY --from=build /web/ui/dist/angular /usr/share/nginx/html/
EXPOSE 8080
CMD ["nginx", "-g", "daemon off;"]
