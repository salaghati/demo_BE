const express = require('express');
const cors = require('cors');
const http = require('http');
const WebSocket = require('ws');

const app = express();
const server = http.createServer(app);
const wss = new WebSocket.Server({ server, path: '/ws' });

app.use(cors());
app.use(express.json());

// Mock data
let products = [
    { id: 1, name: "iPhone 15", description: "Latest iPhone", price: 999.99, stockQuantity: 50, category: "Electronics", imageUrl: "/images/iphone15.jpg" },
    { id: 2, name: "Samsung Galaxy S24", description: "Latest Samsung phone", price: 899.99, stockQuantity: 30, category: "Electronics", imageUrl: "/images/galaxy-s24.jpg" },
    { id: 3, name: "MacBook Pro", description: "Apple laptop", price: 1999.99, stockQuantity: 20, category: "Electronics", imageUrl: "/images/macbook.jpg" },
    { id: 4, name: "Nike Air Max", description: "Running shoes", price: 129.99, stockQuantity: 100, category: "Fashion", imageUrl: "/images/nike-airmax.jpg" },
    { id: 5, name: "Coffee Maker", description: "Automatic coffee machine", price: 79.99, stockQuantity: 40, category: "Home", imageUrl: "/images/coffee-maker.jpg" }
];

let orders = [
    {
        id: 1,
        customerId: 1,
        orderDate: new Date().toISOString(),
        totalAmount: 1129.98,
        status: "Pending",
        shippingAddress: "123 Lê Lợi, Q1, TP.HCM",
        orderItems: [
            { id: 1, productId: 1, productName: "iPhone 15", quantity: 1, unitPrice: 999.99, totalPrice: 999.99 },
            { id: 2, productId: 4, productName: "Nike Air Max", quantity: 1, unitPrice: 129.99, totalPrice: 129.99 }
        ]
    }
];

let nextProductId = 6;
let nextOrderId = 2;

// WebSocket connections
const wsConnections = new Set();

wss.on('connection', (ws) => {
    console.log('🔌 New WebSocket connection');
    wsConnections.add(ws);
    
    ws.send(JSON.stringify({
        Type: "WelcomeMessage",
        Message: "🎉 Kết nối WebSocket thành công! Sẵn sàng nhận notifications."
    }));

    ws.on('close', () => {
        console.log('🔌 WebSocket disconnected');
        wsConnections.delete(ws);
    });
    
    ws.on('message', (data) => {
        try {
            const message = JSON.parse(data);
            if (message.type === 'ping') {
                ws.send(JSON.stringify({ type: 'pong', timestamp: Date.now() }));
            }
        } catch (e) {
            // Ignore invalid messages
        }
    });
});

// Broadcast to all WebSocket connections
function broadcast(message) {
    const messageStr = JSON.stringify(message);
    wsConnections.forEach(ws => {
        if (ws.readyState === WebSocket.OPEN) {
            ws.send(messageStr);
        }
    });
    console.log('📡 Broadcasted:', message.Type || 'Notification');
}

// Health check
app.get('/health', (req, res) => {
    res.json({ status: 'OK', time: new Date().toISOString() });
});

// Products endpoints
app.get('/api/products', (req, res) => {
    let result = [...products];
    
    if (req.query.search) {
        const search = req.query.search.toLowerCase();
        result = result.filter(p => 
            p.name.toLowerCase().includes(search) ||
            p.description.toLowerCase().includes(search) ||
            p.category.toLowerCase().includes(search)
        );
    }
    
    if (req.query.category) {
        result = result.filter(p => p.category === req.query.category);
    }
    
    res.json(result);
});

app.get('/api/products/:id', (req, res) => {
    const id = parseInt(req.params.id);
    const product = products.find(p => p.id === id);
    
    if (!product) {
        return res.status(404).json({ error: 'Product not found' });
    }
    
    res.json(product);
});

app.post('/api/products', (req, res) => {
    const newProduct = {
        id: nextProductId++,
        ...req.body,
        createdAt: new Date().toISOString(),
        updatedAt: new Date().toISOString()
    };
    
    products.push(newProduct);
    
    // Trigger notification
    broadcast({
        Type: "ProductCreated",
        ProductId: newProduct.id,
        ProductName: newProduct.name,
        Message: `📦 Sản phẩm mới "${newProduct.name}" đã được thêm vào hệ thống!`,
        Timestamp: new Date().toISOString()
    });
    
    res.status(201).json(newProduct);
});

app.put('/api/products/:id', (req, res) => {
    const id = parseInt(req.params.id);
    const productIndex = products.findIndex(p => p.id === id);
    
    if (productIndex === -1) {
        return res.status(404).json({ error: 'Product not found' });
    }
    
    products[productIndex] = {
        ...products[productIndex],
        ...req.body,
        updatedAt: new Date().toISOString()
    };
    
    const updatedProduct = products[productIndex];
    
    // Check for low stock alert
    if (updatedProduct.stockQuantity <= 10) {
        broadcast({
            Type: "LowStockAlert",
            ProductId: updatedProduct.id,
            ProductName: updatedProduct.name,
            CurrentStock: updatedProduct.stockQuantity,
            Message: `⚠️ Cảnh báo: Sản phẩm "${updatedProduct.name}" chỉ còn ${updatedProduct.stockQuantity} trong kho!`,
            Timestamp: new Date().toISOString()
        });
    }
    
    res.json(updatedProduct);
});

app.delete('/api/products/:id', (req, res) => {
    const id = parseInt(req.params.id);
    const productIndex = products.findIndex(p => p.id === id);
    
    if (productIndex === -1) {
        return res.status(404).json({ error: 'Product not found' });
    }
    
    const deletedProduct = products[productIndex];
    products.splice(productIndex, 1);
    
    broadcast({
        Type: "ProductDeleted",
        ProductId: id,
        ProductName: deletedProduct.name,
        Message: `🗑️ Sản phẩm "${deletedProduct.name}" đã được xóa khỏi hệ thống.`,
        Timestamp: new Date().toISOString()
    });
    
    res.status(204).send();
});

app.get('/api/products/categories', (req, res) => {
    const categories = [...new Set(products.map(p => p.category))];
    res.json(categories);
});

// Orders endpoints
app.get('/api/orders', (req, res) => {
    let result = [...orders];
    
    if (req.query.customerId) {
        const customerId = parseInt(req.query.customerId);
        result = result.filter(o => o.customerId === customerId);
    }
    
    res.json(result);
});

app.get('/api/orders/:id', (req, res) => {
    const id = parseInt(req.params.id);
    const order = orders.find(o => o.id === id);
    
    if (!order) {
        return res.status(404).json({ error: 'Order not found' });
    }
    
    res.json(order);
});

app.post('/api/orders', (req, res) => {
    const { customerId, shippingAddress, orderItems } = req.body;
    
    // Calculate total and validate products
    let totalAmount = 0;
    const processedItems = [];
    
    for (const item of orderItems) {
        const product = products.find(p => p.id === item.productId);
        if (!product) {
            return res.status(400).json({ error: `Product with ID ${item.productId} not found` });
        }
        
        if (product.stockQuantity < item.quantity) {
            return res.status(400).json({ error: `Insufficient stock for product ${product.name}` });
        }
        
        const orderItem = {
            id: processedItems.length + 1,
            productId: item.productId,
            productName: product.name,
            quantity: item.quantity,
            unitPrice: product.price,
            totalPrice: item.quantity * product.price
        };
        
        processedItems.push(orderItem);
        totalAmount += orderItem.totalPrice;
        
        // Update stock
        product.stockQuantity -= item.quantity;
    }
    
    const newOrder = {
        id: nextOrderId++,
        customerId,
        orderDate: new Date().toISOString(),
        totalAmount,
        status: "Pending",
        shippingAddress,
        orderItems: processedItems
    };
    
    orders.push(newOrder);
    
    // Trigger notification
    broadcast({
        Type: "OrderCreated",
        OrderId: newOrder.id,
        CustomerId: customerId,
        TotalAmount: totalAmount,
        Message: `🛒 Đơn hàng #${newOrder.id} đã được tạo với tổng giá trị $${totalAmount.toFixed(2)}!`,
        Timestamp: new Date().toISOString()
    });
    
    res.status(201).json(newOrder);
});

app.put('/api/orders/:id/status', (req, res) => {
    const id = parseInt(req.params.id);
    const newStatus = req.body;
    
    const orderIndex = orders.findIndex(o => o.id === id);
    if (orderIndex === -1) {
        return res.status(404).json({ error: 'Order not found' });
    }
    
    orders[orderIndex].status = newStatus;
    const updatedOrder = orders[orderIndex];
    
    // Trigger notification
    broadcast({
        Type: "OrderStatusUpdate",
        OrderId: id,
        CustomerId: updatedOrder.customerId,
        Status: newStatus,
        Message: `📋 Trạng thái đơn hàng #${id} đã được cập nhật thành: ${newStatus}`,
        Timestamp: new Date().toISOString()
    });
    
    res.json(updatedOrder);
});

// Start server
const PORT = process.env.PORT || 8080;
server.listen(PORT, () => {
    console.log(`🚀 Mock E-Commerce Server đang chạy tại http://localhost:${PORT}`);
    console.log(`🔌 WebSocket server sẵn sàng tại ws://localhost:${PORT}/ws`);
    console.log(`📡 API Gateway simulation active`);
    console.log('');
    console.log('📋 Available endpoints:');
    console.log('  GET    /api/products');
    console.log('  POST   /api/products');
    console.log('  GET    /api/products/{id}');
    console.log('  PUT    /api/products/{id}');
    console.log('  DELETE /api/products/{id}');
    console.log('  GET    /api/orders');
    console.log('  POST   /api/orders');
    console.log('  PUT    /api/orders/{id}/status');
    console.log('  GET    /health');
    console.log('');
    console.log('🎯 Open test tools:');
    console.log('  Simple Frontend: test-tools/simple-frontend.html');
    console.log('  WebSocket Test:  test-tools/websocket-test.html');
});
