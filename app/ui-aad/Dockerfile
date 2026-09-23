# FROM harbor.wistron.com/base_image/ng-cli-karma:15.2.7 AS build
FROM harbor.wistron.com/base_image/ng-cli-karma:16.1.0 AS build
# FROM harbor-k8s.wzs.wistron.com.cn/base_image/ng-cli-karma AS build
WORKDIR /app/ui-aad

COPY ./app/ui-aad ./

RUN if [ -f package-lock.json ]; then rm -r package-lock.json; fi && npm cache clean -f

RUN npm install --legacy-peer-deps --force

RUN ng build --configuration production

# 忽略 SSL 验证
# RUN npm cache clean --force
# RUN npm cache verify
# RUN npm config set strict-ssl false
# RUN set NODE_TLS_REJECT_UNAUTHORIZED=0
# RUN npm config set registry http://registry.npmjs.org/
# RUN npm install --legacy-peer-deps --force
# RUN ng config -g cli.warnings.versionMismatch false
# RUN ng build --configuration production

# 基於 nginx 發布成果
FROM harbor.wistron.com/base_image/nginx-unprivileged:1.27 AS base

MAINTAINER ML3320@wistron.com
ENV TZ=Asia/Shanghai
ENV LANG=en_US.UTF-8
COPY --from=build /app/ui-aad/dist/ui /usr/share/nginx/html/
EXPOSE 8080
CMD ["nginx", "-g", "daemon off;"]
