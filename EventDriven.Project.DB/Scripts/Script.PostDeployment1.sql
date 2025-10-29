INSERT INTO [dbo].[Users] (Username, Password, Role)
VALUES 
('Nina', 'Nuevo', 'Admin'),
('admin', 'admin', 'Admin'),
('Bien', 'Bayarong', 'Admin'),
('Chichoy', 'Choychi', 'Cashier'),
('Jose', 'Mannuel', 'Cashier');
GO

-- 50 Records
INSERT INTO [dbo].[Product] (ProductId, ProductName, Category, Supplier, Quantity, Amount)
VALUES

-- CORE INTERNAL COMPONENTS (10)
('A83F1B', 'Central Processing Unit (CPU)', 'Core Internal Component', 'TechCore Supplies', 10, 15000.00),
('F2B9C3', 'Motherboard', 'Core Internal Component', 'TechCore Supplies', 8, 12000.00),
('1E7C5A', 'Random Access Memory (RAM)', 'Core Internal Component', 'TechCore Supplies', 15, 4500.00),
('4A1C6E', 'Power Supply Unit (PSU)', 'Core Internal Component', 'TechCore Supplies', 12, 3500.00),
('8D2B3F', 'Graphics Processing Unit (GPU)', 'Core Internal Component', 'TechCore Supplies', 6, 25000.00),
('2A7F8B', 'Hard Disk Drive (HDD)', 'Core Internal Component', 'TechCore Supplies', 20, 3000.00),
('5F8E9A', 'Solid State Drive (SSD)', 'Core Internal Component', 'TechCore Supplies', 25, 4500.00),
('7B1C3D', 'Central Heat Sink', 'Core Internal Component', 'TechCore Supplies', 18, 1200.00),
('C2D4E6', 'Cooling Fan', 'Core Internal Component', 'TechCore Supplies', 30, 800.00),
('6E4B2F', 'CPU Socket', 'Core Internal Component', 'TechCore Supplies', 10, 700.00),

-- INPUT DEVICES (10)
('9A3F7B', 'Keyboard', 'Input Device', 'InputX Electronics', 25, 800.00),
('3B8E1C', 'Mouse', 'Input Device', 'InputX Electronics', 30, 600.00),
('1D4C2A', 'Microphone', 'Input Device', 'InputX Electronics', 20, 1000.00),
('8E2F3B', 'Scanner', 'Input Device', 'InputX Electronics', 10, 4500.00),
('2B9E4A', 'Webcam', 'Input Device', 'InputX Electronics', 18, 1500.00),
('4F7D9C', 'Joystick', 'Input Device', 'InputX Electronics', 8, 2000.00),
('7E6A3B', 'Graphics Tablet', 'Input Device', 'InputX Electronics', 6, 7000.00),
('6C3B8E', 'Barcode Reader', 'Input Device', 'InputX Electronics', 12, 1800.00),
('9F1A5B', 'Touchscreen', 'Input Device', 'InputX Electronics', 7, 12000.00),
('5E2D7A', 'Game Controller', 'Input Device', 'InputX Electronics', 10, 2500.00),

-- OUTPUT DEVICES (5)
('AB12C3', 'Monitor', 'Output Device', 'OutputPro Tech', 15, 8000.00),
('D4E5F6', 'Printer', 'Output Device', 'OutputPro Tech', 10, 6000.00),
('7C8B9A', 'Speaker', 'Output Device', 'OutputPro Tech', 25, 2000.00),
('6B7D8C', 'Headphones', 'Output Device', 'OutputPro Tech', 20, 1500.00),
('8F9E0D', 'Projector', 'Output Device', 'OutputPro Tech', 5, 15000.00),

-- STORAGE AND EXPANSION COMPONENTS (10)
('0A1B2C', 'Optical Drive (CD/DVD/Blu-ray)', 'Storage & Expansion', 'CompParts Hub', 10, 2500.00),
('3D4E5F', 'Memory Card Reader', 'Storage & Expansion', 'CompParts Hub', 15, 1200.00),
('1A2B3C', 'USB Flash Drive', 'Storage & Expansion', 'CompParts Hub', 30, 600.00),
('4C5D6E', 'Network Interface Card (NIC)', 'Storage & Expansion', 'CompParts Hub', 12, 1800.00),
('9F8E7D', 'Sound Card', 'Storage & Expansion', 'CompParts Hub', 8, 2500.00),
('2E3F4G', 'Expansion Slot (PCI/PCIe)', 'Storage & Expansion', 'CompParts Hub', 10, 900.00),
('5H6I7J', 'CMOS Battery', 'Storage & Expansion', 'CompParts Hub', 20, 300.00),
('8K9L0M', 'BIOS/UEFI Chip', 'Storage & Expansion', 'CompParts Hub', 6, 1200.00),
('1N2O3P', 'SATA Cable', 'Storage & Expansion', 'CompParts Hub', 25, 250.00),
('4Q5R6S', 'NVMe Connector', 'Storage & Expansion', 'CompParts Hub', 15, 800.00),

-- PERIPHERAL AND CONNECTIVITY COMPONENTS (10)
('Z1X2C3', 'USB Port', 'Peripheral & Connectivity', 'LinkWare Tech', 20, 500.00),
('V4B5N6', 'HDMI Port', 'Peripheral & Connectivity', 'LinkWare Tech', 15, 800.00),
('M7J8K9', 'Ethernet Port', 'Peripheral & Connectivity', 'LinkWare Tech', 12, 700.00),
('L0P1O2', 'VGA Port', 'Peripheral & Connectivity', 'LinkWare Tech', 10, 600.00),
('Q3W4E5', 'Audio Jack', 'Peripheral & Connectivity', 'LinkWare Tech', 25, 300.00),
('R6T7Y8', 'Power Connector', 'Peripheral & Connectivity', 'LinkWare Tech', 18, 400.00),
('U9I0O1', 'Bluetooth Adapter', 'Peripheral & Connectivity', 'LinkWare Tech', 14, 900.00),
('P2A3S4', 'Wi-Fi Adapter', 'Peripheral & Connectivity', 'LinkWare Tech', 16, 1200.00),
('D5F6G7', 'Docking Station', 'Peripheral & Connectivity', 'LinkWare Tech', 8, 3500.00),
('H8J9K0', 'External Hard Drive', 'Peripheral & Connectivity', 'LinkWare Tech', 10, 6000.00),

-- CASING AND STRUCTURAL COMPONENTS (5)
('L1Z2X3', 'Computer Case / Chassis', 'Casing & Structural', 'BuildPro Hardware', 10, 5000.00),
('C4V5B6', 'Side Panel', 'Casing & Structural', 'BuildPro Hardware', 12, 1200.00),
('N7M8Q9', 'Dust Filter', 'Casing & Structural', 'BuildPro Hardware', 20, 400.00),
('W0E1R2', 'Front Panel (Power button, LEDs, ports)', 'Casing & Structural', 'BuildPro Hardware', 10, 800.00),
('T3Y4U5', 'Motherboard Standoffs', 'Casing & Structural', 'BuildPro Hardware', 25, 200.00);
GO

INSERT INTO [dbo].[ProductDetails] (ProductId, Category, Supplier, Name)
VALUES ('A83F1B', 'Core Internal Component', 'TechCore Supplies', 'Central Processing Unit (CPU)');
GO