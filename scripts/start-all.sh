#!/bin/bash

# Start all services with Docker
echo "Starting complete E-Commerce system with Docker..."

# Build and start all services
docker-compose up --build

echo "✅ All services started!"
echo ""
echo "Services available at:"
echo "- API Gateway: http://localhost:8080"
echo "- Product Service: http://localhost:5001"
echo "- Order Service: http://localhost:5002"
echo "- Notification Service: http://localhost:5003"
echo "- RabbitMQ Management: http://localhost:15672"
echo "- ElasticSearch: http://localhost:9200"
echo "- Kibana: http://localhost:5601"
