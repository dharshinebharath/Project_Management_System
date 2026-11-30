# frontend/nginx.conf

[Open actual source](../../frontend/nginx.conf) · [Study index](../00_START_HERE.md)

## Purpose

Serve static frontend files and proxy API traffic.

## Dependencies, types and declarations

The /api/ location forwards traffic to api:8080. try_files falls back to index.html. client_max_body_size bounds upload size at the proxy.



## Connections and functions

The /api/ location forwards traffic to api:8080. try_files falls back to index.html. client_max_body_size bounds upload size at the proxy.

## Code walkthrough

### Implementation (lines 1–21)

The /api/ location forwards traffic to api:8080. try_files falls back to index.html. client_max_body_size bounds upload size at the proxy.

~~~conf
server {
    listen 80;
    server_name _;
    client_max_body_size 25m;
    root /usr/share/nginx/html;
    index index.html;

    location /api/ {
        proxy_pass http://api:8080;
        proxy_http_version 1.1;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
    }

    location / {
        try_files $uri $uri/ /index.html;
    }
}
~~~


## Practical example

Follow the relevant stage of the [demo project walkthrough](../11_End_to_End_Workflows.md) and locate the linked block.

## Viva practice

**Why use an index fallback?** It lets the client shell load on paths that have no static file.

## Revision

The /api/ location forwards traffic to api:8080. try_files falls back to index.html. client_max_body_size bounds upload size at the proxy.

[API reference](../08_API_Reference.md) · [Business rules](../12_Business_Logic.md)
