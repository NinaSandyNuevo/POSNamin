INSERT INTO [dbo].[Users] (
Username,
Password,
Role)
VALUES ('Nina', 'Nuevo', 'Admin'),
    ('Bien', 'Bayarong', 'Admin'),
    ('Chichoy', 'Choychi', 'Cashier'),
    ('Jose', 'Mannuel', 'Cashier');

    -- 50 Records --
SET IDENTITY_INSERT Product ON;  
INSERT INTO [dbo].[Product] (ProductId, ProductName, Quantity, Amount)
VALUES
(1, 'Kopi Arabica', 10, 150.00),
(2, 'Kopi Robusta', 20, 120.00),
(3, 'Espresso', 15, 200.00),
(4, 'Cappuccino', 25, 250.00),
(5, 'Latte', 30, 300.00),
(6, 'Macchiato', 10, 220.00),
(7, 'Mocha', 18, 280.00),
(8, 'Americano', 12, 180.00),
(9, 'Flat White', 14, 230.00),
(10, 'Cold Brew', 16, 260.00),
(11, 'Affogato', 9, 270.00),
(12, 'Café au Lait', 11, 240.00),
(13, 'Irish Coffee', 5, 350.00),
(14, 'Vienna Coffee', 7, 300.00),
(15, 'Turkish Coffee', 8, 320.00),
(16, 'Iced Latte', 22, 280.00),
(17, 'Iced Mocha', 19, 290.00),
(18, 'Iced Americano', 21, 260.00),
(19, 'Café Bombón', 6, 310.00),
(20, 'Ristretto', 13, 270.00),
(21, 'Lungo', 15, 250.00),
(22, 'Cortado', 10, 230.00),
(23, 'Breve', 12, 260.00),
(24, 'Doppio', 14, 280.00),
(25, 'Red Eye', 9, 300.00),
(26, 'Black Eye', 10, 320.00),
(27, 'Flat Black', 11, 250.00),
(28, 'Nitro Cold Brew', 6, 400.00),
(29, 'Mazagran', 5, 350.00),
(30, 'Café Cubano', 8, 320.00),
(31, 'Café de Olla', 7, 330.00),
(32, 'Café Con Leche', 13, 240.00),
(33, 'Café Breve', 10, 270.00),
(34, 'White Coffee', 9, 260.00),
(35, 'Brown Sugar Latte', 20, 280.00),
(36, 'Vanilla Latte', 18, 300.00),
(37, 'Caramel Macchiato', 16, 320.00),
(38, 'Hazelnut Coffee', 12, 280.00),
(39, 'Pumpkin Spice Latte', 10, 350.00),
(40, 'French Vanilla Coffee', 15, 290.00),
(41, 'Maple Latte', 11, 310.00),
(42, 'Honey Almond Latte', 9, 330.00),
(43, 'Peppermint Mocha', 7, 340.00),
(44, 'Toffee Nut Latte', 5, 360.00),
(45, 'Gingerbread Latte', 6, 370.00),
(46, 'Coconut Milk Latte', 8, 300.00),
(47, 'Almond Milk Mocha', 10, 310.00),
(48, 'Oat Milk Cappuccino', 12, 320.00),
(49, 'Soy Milk Latte', 15, 280.00),
(50, 'Decaf Coffee', 20, 250.00);

INSERT INTO [dbo].[ProductDetails] (ProductId, Name)
VALUES 
(1, 'Kopi');