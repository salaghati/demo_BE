#!/bin/bash

echo "🎯 INTERACTIVE DEMO SCRIPT"
echo "=========================="
echo ""

# Function to test API and show real-time notifications
test_create_product() {
    echo "📦 Testing CREATE Product (với real-time notification):"
    echo "-----------------------------------------------------"
    
    # Create new product
    PRODUCT_DATA='{
        "name": "Demo Product '$(date +%S)'",
        "description": "Product created for demo",
        "price": 199.99,
        "stockQuantity": 25,
        "category": "Demo",
        "imageUrl": "/images/demo.jpg"
    }'
    
    echo "Sending POST request to create product..."
    RESPONSE=$(curl -s -X POST http://localhost:8080/api/products \
        -H "Content-Type: application/json" \
        -d "$PRODUCT_DATA")
    
    echo "✅ Product created:"
    echo "$RESPONSE" | jq '.' 2>/dev/null || echo "$RESPONSE"
    echo ""
    echo "💡 Check WebSocket Test tool để thấy notification!"
    echo ""
}

test_update_product() {
    echo "📝 Testing UPDATE Product (low stock alert):"
    echo "--------------------------------------------"
    
    # Update product stock to trigger low stock alert
    UPDATE_DATA='{"stockQuantity": 5}'
    
    echo "Updating product stock to 5 (triggers low stock alert)..."
    RESPONSE=$(curl -s -X PUT http://localhost:8080/api/products/1 \
        -H "Content-Type: application/json" \
        -d "$UPDATE_DATA")
    
    echo "✅ Product updated:"
    echo "$RESPONSE" | jq '.stockQuantity' 2>/dev/null || echo "$RESPONSE"
    echo ""
    echo "⚠️  Check WebSocket Test tool để thấy Low Stock Alert!"
    echo ""
}

test_create_order() {
    echo "🛒 Testing CREATE Order:"
    echo "------------------------"
    
    ORDER_DATA='{
        "customerId": 1,
        "shippingAddress": "456 Nguyễn Huệ, Q1, TP.HCM",
        "orderItems": [
            {
                "productId": 2,
                "quantity": 1
            },
            {
                "productId": 4,
                "quantity": 2
            }
        ]
    }'
    
    echo "Creating new order..."
    RESPONSE=$(curl -s -X POST http://localhost:8080/api/orders \
        -H "Content-Type: application/json" \
        -d "$ORDER_DATA")
    
    echo "✅ Order created:"
    echo "$RESPONSE" | jq '.id, .totalAmount' 2>/dev/null || echo "$RESPONSE"
    echo ""
    echo "📱 Check WebSocket Test tool để thấy Order notification!"
    echo ""
}

show_apis() {
    echo "📋 Available APIs for testing:"
    echo "==============================="
    echo ""
    echo "🔍 Products:"
    echo "  GET    /api/products"
    echo "  GET    /api/products/{id}"
    echo "  POST   /api/products"
    echo "  PUT    /api/products/{id}"
    echo "  DELETE /api/products/{id}"
    echo "  GET    /api/products?search={term}"
    echo "  GET    /api/products?category={category}"
    echo ""
    echo "🛒 Orders:"
    echo "  GET    /api/orders"
    echo "  GET    /api/orders/{id}"
    echo "  POST   /api/orders"
    echo "  PUT    /api/orders/{id}/status"
    echo ""
    echo "❤️  Health:"
    echo "  GET    /health"
    echo ""
}

show_cv_tips() {
    echo "📝 TIPS CHO CV & INTERVIEW:"
    echo "============================"
    echo ""
    echo "✅ Technical Skills để highlight:"
    echo "  • ASP.NET Core, Entity Framework Core"
    echo "  • Clean Architecture, Microservices"
    echo "  • PostgreSQL, RabbitMQ, ElasticSearch"
    echo "  • Docker, GitHub Actions CI/CD"
    echo "  • WebSocket, RESTful APIs"
    echo "  • Repository Pattern, Dependency Injection"
    echo ""
    echo "✅ Achievements để mention:"
    echo "  • 47 C# files, 2000+ lines of code"
    echo "  • 3 microservices với independent deployment"
    echo "  • Real-time notifications system"
    echo "  • Comprehensive testing suite"
    echo "  • Production-ready Docker configuration"
    echo ""
    echo "✅ Demo highlights:"
    echo "  • Live CRUD operations"
    echo "  • Real-time WebSocket notifications"
    echo "  • Multiple testing approaches"
    echo "  • Professional code structure"
    echo ""
}

# Main menu
echo "Chọn demo muốn chạy:"
echo "1. Test CREATE Product (+ real-time notification)"
echo "2. Test UPDATE Product (+ low stock alert)"  
echo "3. Test CREATE Order (+ notification)"
echo "4. Show all APIs"
echo "5. CV & Interview tips"
echo "6. Exit"
echo ""

read -p "Nhập lựa chọn (1-6): " choice

case $choice in
    1)
        test_create_product
        ;;
    2)
        test_update_product
        ;;
    3)
        test_create_order
        ;;
    4)
        show_apis
        ;;
    5)
        show_cv_tips
        ;;
    6)
        echo "👋 Demo completed!"
        exit 0
        ;;
    *)
        echo "❌ Invalid choice"
        ;;
esac

echo ""
echo "🎯 Để chạy lại demo: ./demo-test.sh"
echo "📱 WebSocket Tool: test-tools/websocket-test.html"
echo "🌐 Simple Frontend: test-tools/simple-frontend.html"
