# Stage 1: Build Angular
FROM node:20 AS build
WORKDIR /app
COPY package*.json ./
RUN npm install
COPY . .
RUN npx ng build --configuration $ANGULAR_CONFIG

# Stage 2: Serve with Nginx
FROM nginx:alpine
# Copy the built Angular app from Stage 1
COPY --from=build /app/dist/frontend/browser /usr/share/nginx/html
EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]
