# 🎯 E-Commerce Backend Developer Demo Project

## 📋 **Tổng quan**

E-Commerce Microservices Backend System được xây dựng với **ASP.NET Core** theo **Clean Architecture** và **Microservices Pattern**. Project này thể hiện đầy đủ kiến thức Backend Developer level Intern/Fresher với các công nghệ hiện đại.

## 🚀 **Technologies Stack**

- **ASP.NET Core 9.0** (C#) - Main framework
- **Entity Framework Core** - ORM cho database operations  
- **PostgreSQL** - Primary database
- **RabbitMQ** - Message Queue cho async communication
- **ElasticSearch** - Search engine
- **WebSocket** - Real-time notifications
- **Docker & Docker Compose** - Containerization
- **GitHub Actions** - CI/CD pipeline
- **Nginx** - API Gateway
- **Swagger/OpenAPI** - API documentation

## 🏗️ **Architecture**

### **Clean Architecture Layers:**
```
├── src/
│   ├── ECommerceApp.Core/           # Domain Layer
│   │   ├── Models/                  # Entities
│   │   ├── DTOs/                    # Data Transfer Objects
│   │   └── Interfaces/              # Repository & Service Interfaces
│   ├── ECommerceApp.Infrastructure/ # Infrastructure Layer
│   │   ├── Data/                    # DbContext
│   │   ├── Repositories/            # Repository Implementation
│   │   └── Services/                # External Services
│   ├── ECommerceApp.ProductService/ # Product Microservice
│   ├── ECommerceApp.OrderService/   # Order Microservice
│   └── ECommerceApp.NotificationService/ # Notification Microservice
```

### **Microservices:**
1. **Product Service** (Port 5001) - Product management
2. **Order Service** (Port 5002) - Order processing  
3. **Notification Service** (Port 5003) - Real-time notifications

## ⚡ **Quick Start**

### **1. Using Mock Server (Recommended for Demo)**
```bash
# Start Mock Server
cd mock-server && npm install && npm start

# Open test tools
open test-tools/simple-frontend.html
open test-tools/websocket-test.html

# Interactive testing
./demo-test.sh
```

### **2. Full Development Environment**
```bash
# Start dependencies (PostgreSQL, RabbitMQ, ElasticSearch)
docker-compose up -d

# Run microservices
cd src/ECommerceApp.ProductService && dotnet run &
cd src/ECommerceApp.OrderService && dotnet run &
cd src/ECommerceApp.NotificationService && dotnet run &
```

## 🧪 **Testing Tools**

Project cung cấp **5 comprehensive testing tools**:

1. **Simple Frontend** (`test-tools/simple-frontend.html`)
   - Modern UI for CRUD operations
   - Real-time notifications display
   - Product management & order creation

2. **WebSocket Test** (`test-tools/websocket-test.html`)
   - Real-time connection monitoring
   - Message history tracking
   - Connection statistics

3. **VS Code REST Client** (`test-tools/api-test.http`)
   - HTTP requests for VS Code
   - All API endpoints covered

4. **Postman Collection** (`test-tools/postman-collection.json`)
   - Complete API collection
   - Import ready for testing

5. **Interactive Script** (`demo-test.sh`)
   - Command-line testing
   - Real-time demo features

## 📊 **API Endpoints**

### **Products API**
- `GET /api/products` - Get all products
- `GET /api/products/{id}` - Get product by ID
- `POST /api/products` - Create new product
- `PUT /api/products/{id}` - Update product
- `DELETE /api/products/{id}` - Delete product
- `GET /api/products?search={term}` - Search products
- `GET /api/products?category={category}` - Filter by category

### **Orders API**
- `GET /api/orders` - Get all orders
- `GET /api/orders/{id}` - Get order by ID
- `POST /api/orders` - Create new order
- `PUT /api/orders/{id}/status` - Update order status

### **WebSocket**
- `ws://localhost:8080/ws` - Real-time notifications

## 🎯 **Key Features Demonstrated**

### **Backend Architecture:**
- ✅ Clean Architecture implementation
- ✅ Microservices Pattern
- ✅ Repository Pattern với Dependency Injection
- ✅ SOLID Principles

### **Database & ORM:**
- ✅ Entity Framework Core với Code-First
- ✅ PostgreSQL integration
- ✅ LINQ queries và DbContext management

### **Real-time & Async:**
- ✅ WebSocket real-time notifications
- ✅ RabbitMQ Message Queue
- ✅ Async/Await programming
- ✅ Event-driven architecture

### **DevOps & Deployment:**
- ✅ Docker containerization
- ✅ Docker Compose orchestration  
- ✅ GitHub Actions CI/CD
- ✅ Nginx API Gateway

### **Testing & Quality:**
- ✅ Multiple testing approaches
- ✅ Comprehensive API documentation
- ✅ Error handling & validation
- ✅ Mock data & scenarios

## 📈 **Project Statistics**

- **Files**: 47 C# files
- **Code**: 2000+ lines of code
- **Services**: 3 microservices
- **Technologies**: 10+ modern technologies
- **Tests**: 5 comprehensive testing tools

## 🎓 **Learning Outcomes**

Project này thể hiện kiến thức và kỹ năng:

1. **ASP.NET Core Development** - Modern web API development
2. **Database Design** - Entity modeling và relationship
3. **Architecture Patterns** - Clean Architecture, Microservices
4. **Real-time Programming** - WebSocket implementation
5. **Message Queue** - Async communication patterns
6. **DevOps Skills** - Docker, CI/CD, API Gateway
7. **Testing** - Multiple testing methodologies
8. **Professional Development** - Code structure, documentation

## 🚀 **Demo & Interview Ready**

Project hoàn toàn sẵn sàng để:
- ✅ Demo live trong interview
- ✅ Giải thích architecture và design decisions
- ✅ Showcase coding skills và best practices
- ✅ Thảo luận về scalability và performance

## 📱 **Contact**

Nếu có câu hỏi về project, vui lòng tạo issue hoặc liên hệ qua email.

---

**🎯 Perfect for Backend Developer position - Level Intern/Fresher to Junior**