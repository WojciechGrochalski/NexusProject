FROM node:20-slim AS builder

WORKDIR /app

ENV LANG="C.UTF-8" \
    LC_ALL="C.UTF-8"

COPY nexusProjectFrontend/package.json nexusProjectFrontend/package-lock.json ./

RUN npm ci --silent --no-audit

COPY ./nexusProjectFrontend/ .

RUN npm run build -- --configuration production


FROM nginx:alpine AS final


RUN rm -rf /usr/share/nginx/html/*

COPY --from=builder /app/dist/nexusProjectFrontend/browser /usr/share/nginx/html

RUN chown -R nginx:nginx /usr/share/nginx/html \
    && chmod -R 755 /usr/share/nginx/html

EXPOSE 80

# Uruchom Nginx
CMD ["nginx", "-g", "daemon off;"]