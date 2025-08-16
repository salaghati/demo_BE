#!/bin/bash

echo "🧪 E-Commerce Quick Test Setup"
echo "=============================="

# Check if services are running
echo "🔍 Checking services status..."

check_service() {
    local url=$1
    local name=$2
    
    if curl -s "$url" > /dev/null 2>&1; then
        echo "✅ $name is running"
        return 0
    else
        echo "❌ $name is not running"
        return 1
    fi
}

# Check all services
services_ok=true

if ! check_service "http://localhost:8080/health" "API Gateway"; then
    services_ok=false
fi

if ! check_service "http://localhost:5001/api/products" "Product Service"; then
    services_ok=false
fi

if ! check_service "http://localhost:5002/api/orders" "Order Service"; then
    services_ok=false
fi

if ! check_service "http://localhost:5003" "Notification Service"; then
    services_ok=false
fi

if [ "$services_ok" = false ]; then
    echo ""
    echo "❌ Some services are not running!"
    echo "Please start the services first:"
    echo "  ./scripts/start-dev.sh  (for development)"
    echo "  ./scripts/start-all.sh  (for Docker)"
    exit 1
fi

echo ""
echo "✅ All services are running!"
echo ""

# Create test data
echo "📦 Creating test data..."

# Create test products
echo "Creating test products..."
curl -s -X POST "http://localhost:8080/api/products" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Test iPhone 15",
    "description": "iPhone test cho demo",
    "price": 999.99,
    "stockQuantity": 50,
    "category": "Electronics",
    "imageUrl": "/images/iphone15.jpg"
  }' | jq '.name' 2>/dev/null || echo "iPhone 15 created"

curl -s -X POST "http://localhost:8080/api/products" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Test MacBook Pro",
    "description": "MacBook test cho demo",
    "price": 1999.99,
    "stockQuantity": 20,
    "category": "Electronics",
    "imageUrl": "/images/macbook.jpg"
  }' | jq '.name' 2>/dev/null || echo "MacBook Pro created"

curl -s -X POST "http://localhost:8080/api/products" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Test Low Stock Item",
    "description": "Sản phẩm test cảnh báo hết hàng",
    "price": 199.99,
    "stockQuantity": 5,
    "category": "Test",
    "imageUrl": "/images/test.jpg"
  }' | jq '.name' 2>/dev/null || echo "Low stock item created"

echo "✅ Test products created!"

# Create test order
echo "Creating test order..."
curl -s -X POST "http://localhost:8080/api/orders" \
  -H "Content-Type: application/json" \
  -d '{
    "customerId": 1,
    "shippingAddress": "123 Test Street, TP.HCM",
    "orderItems": [
      {
        "productId": 1,
        "quantity": 2
      }
    ]
  }' | jq '.id' 2>/dev/null || echo "Test order created"

echo "✅ Test order created!"

# Test low stock alert
echo "Triggering low stock alert..."
curl -s -X PUT "http://localhost:8080/api/products/3" \
  -H "Content-Type: application/json" \
  -d '{
    "stockQuantity": 3
  }' > /dev/null

echo "✅ Low stock alert triggered!"

echo ""
echo "🎉 Quick test setup completed!"
echo ""
echo "📱 Test Tools Available:"
echo "----------------------"
echo "1. Simple Frontend:"
echo "   open test-tools/simple-frontend.html"
echo ""
echo "2. WebSocket Test:"
echo "   open test-tools/websocket-test.html"
echo ""
echo "3. API Documentation:"
echo "   open http://localhost:5001/swagger (Product Service)"
echo "   open http://localhost:5002/swagger (Order Service)"
echo "   open http://localhost:5003/swagger (Notification Service)"
echo ""
echo "4. Service URLs:"
echo "   API Gateway: http://localhost:8080"
echo "   RabbitMQ UI: http://localhost:15672 (guest/guest)"
echo "   ElasticSearch: http://localhost:9200"
echo "   Kibana: http://localhost:5601"
echo ""
echo "5. Test with curl:"
echo "   curl http://localhost:8080/api/products"
echo "   curl http://localhost:8080/api/orders"
echo ""
echo "📖 Full test guide: test-tools/test-guide.md"
echo ""
echo "🚀 Ready for demo!"
