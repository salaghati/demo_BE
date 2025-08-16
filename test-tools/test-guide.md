# 🧪 Hướng dẫn Test E-Commerce Project

## 📋 Tổng quan

Dự án cung cấp nhiều cách để test mà không cần Frontend phức tạp:

1. **Simple Frontend** - Giao diện web đơn giản
2. **WebSocket Test** - Test real-time notifications
3. **API Testing** - HTTP REST Client, Postman, curl
4. **Swagger UI** - Documentation và test trực tiếp

## 🚀 Bước 1: Khởi động hệ thống

### Cách 1: Khởi động development environment
```bash
# Khởi động dependencies (PostgreSQL, RabbitMQ, ElasticSearch)
./scripts/start-dev.sh

# Sau đó chạy từng service riêng (3 terminal)
# Terminal 1
cd src/ECommerceApp.ProductService && dotnet run

# Terminal 2  
cd src/ECommerceApp.OrderService && dotnet run

# Terminal 3
cd src/ECommerceApp.NotificationService && dotnet run
```

### Cách 2: Khởi động tất cả với Docker
```bash
# Khởi động toàn bộ hệ thống
./scripts/start-all.sh
# hoặc
docker-compose up --build
```

## 🌐 Bước 2: Test với Simple Frontend

### Mở giao diện test:
```bash
# Mở file trong browser
open test-tools/simple-frontend.html
# hoặc
python3 -m http.server 8000
# Sau đó truy cập: http://localhost:8000/test-tools/simple-frontend.html
```

### Tính năng có sẵn:
- ✅ Quản lý sản phẩm (CRUD)
- ✅ Tìm kiếm sản phẩm
- ✅ Tạo đơn hàng
- ✅ Cập nhật trạng thái đơn hàng
- ✅ Real-time notifications qua WebSocket

## 🔌 Bước 3: Test WebSocket Real-time

### Mở WebSocket tester:
```bash
open test-tools/websocket-test.html
```

### Cách test:
1. Nhấn "Kết nối" để kết nối WebSocket
2. Mở `simple-frontend.html` trong tab khác
3. Tạo sản phẩm/đơn hàng từ giao diện
4. Quan sát notifications real-time trong WebSocket tester
5. Hoặc dùng nút "Trigger Test" để tạo sự kiện ngay

## 📡 Bước 4: Test API với HTTP Clients

### Swagger UI (Tự động)
- Product Service: http://localhost:5001/swagger
- Order Service: http://localhost:5002/swagger  
- Notification Service: http://localhost:5003/swagger
- API Gateway: http://localhost:8080

### VS Code REST Client
1. Cài extension "REST Client"
2. Mở file `test-tools/api-test.http`
3. Click "Send Request" trên từng API call

### Postman
1. Import file `test-tools/postman-collection.json`
2. Set environment variables:
   - `baseUrl`: http://localhost:8080
   - `productService`: http://localhost:5001
   - `orderService`: http://localhost:5002
3. Chạy các test scenarios

### cURL Commands
```bash
# Lấy tất cả sản phẩm
curl -X GET "http://localhost:8080/api/products" -H "accept: application/json"

# Tạo sản phẩm mới
curl -X POST "http://localhost:8080/api/products" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Test Product",
    "description": "Sản phẩm test",
    "price": 199.99,
    "stockQuantity": 50,
    "category": "Test",
    "imageUrl": "/images/test.jpg"
  }'

# Tạo đơn hàng
curl -X POST "http://localhost:8080/api/orders" \
  -H "Content-Type: application/json" \
  -d '{
    "customerId": 1,
    "shippingAddress": "123 Test St, TP.HCM",
    "orderItems": [
      {"productId": 1, "quantity": 2}
    ]
  }'

# Cập nhật trạng thái đơn hàng
curl -X PUT "http://localhost:8080/api/orders/1/status" \
  -H "Content-Type: application/json" \
  -d '"Processing"'
```

## 🧪 Các Test Scenarios quan trọng

### 1. Test Complete Flow
```bash
# 1. Tạo sản phẩm
# 2. Tạo đơn hàng với sản phẩm đó
# 3. Cập nhật trạng thái đơn hàng
# 4. Quan sát notifications real-time
```

### 2. Test Low Stock Alert
```bash
# 1. Tạo sản phẩm với stock > 10
# 2. Cập nhật stock <= 10
# 3. Quan sát low stock alert qua WebSocket
```

### 3. Test Search Functionality
```bash
# 1. Tạo nhiều sản phẩm với tên khác nhau
# 2. Test search API
# 3. Test ElasticSearch integration
```

### 4. Test Error Handling
```bash
# 1. Tạo đơn hàng với product không tồn tại
# 2. Tạo sản phẩm với dữ liệu invalid
# 3. Test với stock không đủ
```

## 🔍 Debugging & Monitoring

### Service URLs:
- **API Gateway**: http://localhost:8080
- **Product Service**: http://localhost:5001
- **Order Service**: http://localhost:5002
- **Notification Service**: http://localhost:5003
- **RabbitMQ Management**: http://localhost:15672 (guest/guest)
- **ElasticSearch**: http://localhost:9200
- **Kibana**: http://localhost:5601

### Log Monitoring:
```bash
# Xem logs của services
docker-compose logs -f product-service
docker-compose logs -f order-service
docker-compose logs -f notification-service

# Xem logs realtime
docker-compose logs -f
```

### Database Access:
```bash
# Kết nối PostgreSQL
docker exec -it ecommerce_postgres psql -U postgres -d ecommerce_db

# Xem tables
\dt

# Xem data
SELECT * FROM "Products";
SELECT * FROM "Orders";
```

## 📊 Performance Testing

### Test với nhiều requests:
```bash
# Cài đặt Apache Bench
brew install httpie

# Test performance
ab -n 100 -c 10 http://localhost:8080/api/products

# Hoặc dùng HTTPie
http GET localhost:8080/api/products
```

## 🐛 Troubleshooting

### Lỗi thường gặp:

1. **Services không start được**
   ```bash
   # Kiểm tra ports
   lsof -i :5001,5002,5003,8080
   
   # Kill processes nếu cần
   kill -9 <PID>
   ```

2. **Database connection lỗi**
   ```bash
   # Kiểm tra PostgreSQL
   docker ps | grep postgres
   
   # Restart PostgreSQL
   docker-compose restart postgres
   ```

3. **WebSocket không kết nối được**
   ```bash
   # Kiểm tra Notification Service
   curl http://localhost:5003/health
   
   # Restart service
   docker-compose restart notification-service
   ```

4. **Message Queue không hoạt động**
   ```bash
   # Kiểm tra RabbitMQ
   curl http://localhost:15672
   
   # Restart RabbitMQ
   docker-compose restart rabbitmq
   ```

## 🎯 Demo Scenarios cho Interview

### Scenario 1: Basic CRUD
1. Show Swagger documentation
2. Demonstrate product CRUD operations
3. Show data persistence in database

### Scenario 2: Microservices Communication
1. Create product via Product Service
2. Create order via Order Service
3. Show how services communicate

### Scenario 3: Real-time Features
1. Open WebSocket tester
2. Create/update orders
3. Show real-time notifications

### Scenario 4: Search & Performance
1. Create multiple products
2. Demonstrate search functionality
3. Show ElasticSearch integration

### Scenario 5: Error Handling
1. Test with invalid data
2. Show proper error responses
3. Demonstrate graceful degradation

## 📱 Quick Test Commands

```bash
# Health check tất cả services
curl http://localhost:8080/health
curl http://localhost:5001/api/products | head
curl http://localhost:5002/api/orders | head

# Tạo test data nhanh
curl -X POST "http://localhost:8080/api/products" \
  -H "Content-Type: application/json" \
  -d '{"name":"Quick Test","description":"Test","price":99.99,"stockQuantity":10,"category":"Test","imageUrl":"/test.jpg"}'

# WebSocket test nhanh
# Mở websocket-test.html và nhấn "Kết nối"
```

Với tất cả những tools này, bạn có thể demo project một cách hoàn chỉnh và chuyên nghiệp! 🚀
