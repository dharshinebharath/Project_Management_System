# frontend/Dockerfile

[Open actual source](../../frontend/Dockerfile) · [Study index](../00_START_HERE.md)

## Purpose

Build static assets and serve them with nginx in a smaller runtime stage.

## Dependencies, types and declarations

The build installs dependencies with the lockfile and runs the Vite build. The runtime serves dist and uses the provided nginx configuration.



## Connections and functions

The build installs dependencies with the lockfile and runs the Vite build. The runtime serves dist and uses the provided nginx configuration.

## Code walkthrough

### Implementation (lines 1–12)

The build installs dependencies with the lockfile and runs the Vite build. The runtime serves dist and uses the provided nginx configuration.

~~~
FROM node:22-alpine AS build
WORKDIR /app
COPY frontend/package*.json ./
RUN npm ci
COPY frontend/ ./
RUN npm run build

FROM nginx:alpine
COPY frontend/nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /app/dist /usr/share/nginx/html
EXPOSE 80
~~~


## Practical example

Follow the relevant stage of the [demo project walkthrough](../11_End_to_End_Workflows.md) and locate the linked block.

## Viva practice

**Does React execute in nginx?** nginx serves files; the browser executes the JavaScript.

## Revision

The build installs dependencies with the lockfile and runs the Vite build. The runtime serves dist and uses the provided nginx configuration.

[API reference](../08_API_Reference.md) · [Business rules](../12_Business_Logic.md)
