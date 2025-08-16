#!/bin/bash

# Start development environment
echo "Starting E-Commerce Development Environment..."

# Start dependencies
echo "Starting dependencies (PostgreSQL, RabbitMQ, ElasticSearch)..."
docker-compose up -d postgres rabbitmq elasticsearch kibana

# Wait for services to be ready
echo "Waiting for services to be ready..."
sleep 30

# Run database migrations
echo "Running database migrations..."
cd src/ECommerceApp.Infrastructure
dotnet ef database update --startup-project ../ECommerceApp.ProductService
cd ../..

echo "✅ Development environment ready!"
echo ""
echo "Services available at:"
echo "- PostgreSQL: localhost:5432"
echo "- RabbitMQ: localhost:5672 (Management: http://localhost:15672)"
echo "- ElasticSearch: http://localhost:9200"
echo "- Kibana: http://localhost:5601"
echo ""
echo "To start the microservices, run:"
echo "  cd src/ECommerceApp.ProductService && dotnet run"
echo "  cd src/ECommerceApp.OrderService && dotnet run"
echo "  cd src/ECommerceApp.NotificationService && dotnet run"
