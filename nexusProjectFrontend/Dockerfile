FROM node:20-slim AS builder

WORKDIR /app


COPY nexusProjectFrontend/package.json nexusProjectFrontend/package-lock.json ./

RUN npm ci --silent --no-audit

COPY ./nexusProjectFrontend/ .

RUN npm run build -- --configuration production


FROM nginx:alpine AS final


RUN rm -rf /usr/share/nginx/html/*

COPY --from=builder /app/dist/twoj-projekt-angulara /usr/share/nginx/html

EXPOSE 80

# Uruchom Nginx
CMD ["nginx", "-g", "daemon off;"]