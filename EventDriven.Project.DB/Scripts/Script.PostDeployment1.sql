INSERT INTO [dbo].[Users] (Username, Password, Role)
VALUES 
('Nina', 'Nuevo', 'Admin'),
('admin', 'admin', 'Admin'),
('Bien', 'Bayarong', 'Admin'),
('Chichoy', 'Choychi', 'Cashier'),
('Jose', 'Mannuel', 'Cashier');
GO

    -- 50 Records --
INSERT INTO [dbo].[Product] (ProductId, ProductName, Category, Supplier, Quantity, Amount)
VALUES
-- COFFEE (20)
('A83F1B', 'Kopi Arabica', 'Coffee', 'Brew & Beans Co.', 10, 150.00),
('F2B9C3', 'Kopi Robusta', 'Coffee', 'Brew & Beans Co.', 20, 120.00),
('1E7C5A', 'Espresso', 'Coffee', 'Brew & Beans Co.', 15, 200.00),
('4A1C6E', 'Cappuccino', 'Coffee', 'Brew & Beans Co.', 25, 250.00),
('8D2B3F', 'Latte', 'Coffee', 'Brew & Beans Co.', 30, 300.00),
('2A7F8B', 'Macchiato', 'Coffee', 'Brew & Beans Co.', 10, 220.00),
('5F8E9A', 'Mocha', 'Coffee', 'Brew & Beans Co.', 18, 280.00),
('7B1C3D', 'Americano', 'Coffee', 'Brew & Beans Co.', 12, 180.00),
('C2D4E6', 'Flat White', 'Coffee', 'Brew & Beans Co.', 14, 230.00),
('6E4B2F', 'Cold Brew', 'Coffee', 'Brew & Beans Co.', 16, 260.00),
('9A3F7B', 'Affogato', 'Coffee', 'Brew & Beans Co.', 9, 270.00),
('3B8E1C', 'Café au Lait', 'Coffee', 'Brew & Beans Co.', 11, 240.00),
('1D4C2A', 'Iced Latte', 'Coffee', 'Brew & Beans Co.', 22, 280.00),
('8E2F3B', 'Iced Mocha', 'Coffee', 'Brew & Beans Co.', 19, 290.00),
('2B9E4A', 'Iced Americano', 'Coffee', 'Brew & Beans Co.', 21, 260.00),
('4F7D9C', 'Nitro Cold Brew', 'Coffee', 'Brew & Beans Co.', 6, 400.00),
('7E6A3B', 'Vanilla Latte', 'Coffee', 'Brew & Beans Co.', 18, 300.00),
('6C3B8E', 'Caramel Macchiato', 'Coffee', 'Brew & Beans Co.', 16, 320.00),
('9F1A5B', 'Hazelnut Coffee', 'Coffee', 'Brew & Beans Co.', 12, 280.00),
('5E2D7A', 'Decaf Coffee', 'Coffee', 'Brew & Beans Co.', 20, 250.00),

-- MILK TEA (15)
('AB12C3', 'Classic Milk Tea', 'Milk Tea', 'Milky Swirl Corp.', 20, 120.00),
('D4E5F6', 'Wintermelon Milk Tea', 'Milk Tea', 'Milky Swirl Corp.', 25, 130.00),
('7C8B9A', 'Okinawa Milk Tea', 'Milk Tea', 'Milky Swirl Corp.', 22, 140.00),
('6B7D8C', 'Hokkaido Milk Tea', 'Milk Tea', 'Milky Swirl Corp.', 18, 145.00),
('8F9E0D', 'Taro Milk Tea', 'Milk Tea', 'Milky Swirl Corp.', 16, 150.00),
('0A1B2C', 'Matcha Milk Tea', 'Milk Tea', 'Milky Swirl Corp.', 14, 155.00),
('3D4E5F', 'Chocolate Milk Tea', 'Milk Tea', 'Milky Swirl Corp.', 19, 160.00),
('1A2B3C', 'Brown Sugar Milk Tea', 'Milk Tea', 'Milky Swirl Corp.', 21, 165.00),
('4C5D6E', 'Thai Milk Tea', 'Milk Tea', 'Milky Swirl Corp.', 17, 150.00),
('9F8E7D', 'Strawberry Milk Tea', 'Milk Tea', 'Milky Swirl Corp.', 15, 155.00),
('2E3F4G', 'Cheesecake Milk Tea', 'Milk Tea', 'Milky Swirl Corp.', 12, 170.00),
('5H6I7J', 'Oreo Milk Tea', 'Milk Tea', 'Milky Swirl Corp.', 13, 175.00),
('8K9L0M', 'Caramel Milk Tea', 'Milk Tea', 'Milky Swirl Corp.', 18, 160.00),
('1N2O3P', 'Honey Milk Tea', 'Milk Tea', 'Milky Swirl Corp.', 20, 150.00),
('4Q5R6S', 'Coffee Milk Tea', 'Milk Tea', 'Milky Swirl Corp.', 15, 170.00),

-- FOOD (15)
('Z1X2C3', 'Ham and Cheese Sandwich', 'Food', 'SnackHub Foods', 25, 90.00),
('V4B5N6', 'Tuna Sandwich', 'Food', 'SnackHub Foods', 20, 95.00),
('M7J8K9', 'Clubhouse Sandwich', 'Food', 'SnackHub Foods', 15, 120.00),
('L0P1O2', 'Chicken Burger', 'Food', 'SnackHub Foods', 30, 130.00),
('Q3W4E5', 'Beef Burger', 'Food', 'SnackHub Foods', 28, 150.00),
('R6T7Y8', 'Fries', 'Food', 'SnackHub Foods', 40, 80.00),
('U9I0O1', 'Cheesy Fries', 'Food', 'SnackHub Foods', 35, 90.00),
('P2A3S4', 'Onion Rings', 'Food', 'SnackHub Foods', 25, 85.00),
('D5F6G7', 'Chicken Nuggets', 'Food', 'SnackHub Foods', 22, 110.00),
('H8J9K0', 'Waffles', 'Food', 'SnackHub Foods', 20, 100.00),
('L1Z2X3', 'Pancakes', 'Food', 'SnackHub Foods', 18, 105.00),
('C4V5B6', 'Spaghetti', 'Food', 'SnackHub Foods', 15, 120.00),
('N7M8Q9', 'Carbonara', 'Food', 'SnackHub Foods', 12, 130.00),
('W0E1R2', 'Baked Mac', 'Food', 'SnackHub Foods', 10, 140.00),
('T3Y4U5', 'Hotdog Sandwich', 'Food', 'SnackHub Foods', 30, 85.00);
GO

INSERT INTO [dbo].[ProductDetails] (ProductId, Category, Supplier, Name)
VALUES ('A83F1B', 'Coffee', 'Brew & Beans Co.', 'Kopi');
GO