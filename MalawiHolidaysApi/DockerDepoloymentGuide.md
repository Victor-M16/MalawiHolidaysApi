# Docker Deployment Guide

## Quick Start with Docker

### Using Docker Compose (Recommended)

```bash
# Build and start the API
docker-compose up -d

# View logs
docker-compose logs -f

# Stop the API
docker-compose down
```

The API will be available at `http://localhost:8080`

### Using Docker Directly

```bash
# Build the image
docker build -t malawi-holidays-api .

# Run the container
docker run -d \
  -p 8080:8080 \
  -v $(pwd)/data:/app/data \
  --name malawi-holidays-api \
  malawi-holidays-api

# View logs
docker logs -f malawi-holidays-api

# Stop the container
docker stop malawi-holidays-api
docker rm malawi-holidays-api
```

## Production Deployment

### Environment Variables

```bash
docker run -d \
  -p 8080:8080 \
  -e ASPNETCORE_ENVIRONMENT=Production \
  -e ASPNETCORE_URLS=http://+:8080 \
  -v /var/app/data:/app/data \
  --name malawi-holidays-api \
  malawi-holidays-api
```

### Health Checks

The container includes a built-in health check:

```bash
# Check health status
docker inspect --format='{{.State.Health.Status}}' malawi-holidays-api
```

### Updating the Database

The database is persisted in a volume. To update holidays:

1. Stop the container
2. Modify the `holidays.db` file in the data volume
3. Restart the container

Or use the API endpoints to add temporary holidays (when implemented).

## Cloud Deployment Examples

### AWS ECS

```bash
# Build and push to ECR
aws ecr get-login-password --region us-east-1 | docker login --username AWS --password-stdin YOUR_ACCOUNT.dkr.ecr.us-east-1.amazonaws.com
docker tag malawi-holidays-api:latest YOUR_ACCOUNT.dkr.ecr.us-east-1.amazonaws.com/malawi-holidays-api:latest
docker push YOUR_ACCOUNT.dkr.ecr.us-east-1.amazonaws.com/malawi-holidays-api:latest
```

### Google Cloud Run

```bash
# Build and push to GCR
gcloud builds submit --tag gcr.io/YOUR_PROJECT/malawi-holidays-api
gcloud run deploy malawi-holidays-api \
  --image gcr.io/YOUR_PROJECT/malawi-holidays-api \
  --platform managed \
  --region us-central1 \
  --allow-unauthenticated
```

### Azure Container Apps

```bash
# Build and push to ACR
az acr build --registry YOUR_REGISTRY --image malawi-holidays-api:latest .
az containerapp create \
  --name malawi-holidays-api \
  --resource-group YOUR_RG \
  --image YOUR_REGISTRY.azurecr.io/malawi-holidays-api:latest \
  --target-port 8080 \
  --ingress external
```

### DigitalOcean App Platform

1. Connect your GitHub repository
2. Select Dockerfile as build method
3. Set port to 8080
4. Deploy

### Fly.io

```bash
# Install flyctl and login
flyctl launch

# Deploy
flyctl deploy
```

## Image Size Optimization

The multi-stage Dockerfile produces a ~200MB image:
- **Build stage:** Uses full SDK (~700MB)
- **Runtime stage:** Uses minimal ASP.NET runtime (~200MB)

To further optimize:

```dockerfile
# Add to final stage for even smaller image
FROM mcr.microsoft.com/dotnet/aspnet:8.0-alpine AS final
# ... rest of dockerfile
```

This reduces the image to ~100MB but requires Alpine-compatible dependencies.

## Security Best Practices

✅ **Non-root user** - Container runs as `appuser`  
✅ **Multi-stage build** - No build tools in final image  
✅ **Health checks** - Automatic container restart on failure  
✅ **Volume mounts** - Database persists outside container  
✅ **Minimal base image** - Only ASP.NET runtime included  

## Troubleshooting

### Container won't start

```bash
# Check logs
docker logs malawi-holidays-api

# Common issues:
# 1. Port already in use - change -p 8080:8080 to -p 8081:8080
# 2. Permission denied on volume - check folder permissions
```

### Database not persisting

```bash
# Verify volume mount
docker inspect malawi-holidays-api | grep Mounts -A 10

# Ensure volume path exists
mkdir -p ./data
```

### Health check failing

```bash
# Test health endpoint manually
curl http://localhost:8080/health

# Check if port is exposed
docker port malawi-holidays-api
```

## Local Development with Docker

For development with hot reload:

```yaml
# docker-compose.dev.yml
services:
  api:
    build:
      context: .
      dockerfile: Dockerfile.dev
    volumes:
      - ./src:/app/src
    environment:
      - ASPNETCORE_ENVIRONMENT=Development
      - DOTNET_USE_POLLING_FILE_WATCHER=true
```

Run with: `docker-compose -f docker-compose.dev.yml up`