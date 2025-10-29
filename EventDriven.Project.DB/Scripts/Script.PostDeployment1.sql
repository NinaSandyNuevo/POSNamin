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

-- CORE INTERNAL COMPONENTS (10)
('C001', 'Central Processing Unit (CPU)', 'Core Internal Component', 'TechCore Supplies', 10, 15000.00),
('C002', 'Motherboard', 'Core Internal Component', 'TechCore Supplies', 8, 12000.00),
('C003', 'Random Access Memory (RAM)', 'Core Internal Component', 'TechCore Supplies', 15, 4500.00),
('C004', 'Power Supply Unit (PSU)', 'Core Internal Component', 'TechCore Supplies', 12, 3500.00),
('C005', 'Graphics Processing Unit (GPU)', 'Core Internal Component', 'TechCore Supplies', 6, 25000.00),
('C006', 'Hard Disk Drive (HDD)', 'Core Internal Component', 'TechCore Supplies', 20, 3000.00),
('C007', 'Solid State Drive (SSD)', 'Core Internal Component', 'TechCore Supplies', 25, 4500.00),
('C008', 'Central Heat Sink', 'Core Internal Component', 'TechCore Supplies', 18, 1200.00),
('C009', 'Cooling Fan', 'Core Internal Component', 'TechCore Supplies', 30, 800.00),
('C010', 'CPU Socket', 'Core Internal Component', 'TechCore Supplies', 10, 700.00),

-- INPUT DEVICES (10)
('I011', 'Keyboard', 'Input Device', 'InputX Electronics', 25, 800.00),
('I012', 'Mouse', 'Input Device', 'InputX Electronics', 30, 600.00),
('I013', 'Microphone', 'Input Device', 'InputX Electronics', 20, 1000.00),
('I014', 'Scanner', 'Input Device', 'InputX Electronics', 10, 4500.00),
('I015', 'Webcam', 'Input Device', 'InputX Electronics', 18, 1500.00),
('I016', 'Joystick', 'Input Device', 'InputX Electronics', 8, 2000.00),
('I017', 'Graphics Tablet', 'Input Device', 'InputX Electronics', 6, 7000.00),
('I018', 'Barcode Reader', 'Input Device', 'InputX Electronics', 12, 1800.00),
('I019', 'Touchscreen', 'Input Device', 'InputX Electronics', 7, 12000.00),
('I020', 'Game Controller', 'Input Device', 'InputX Electronics', 10, 2500.00),

-- OUTPUT DEVICES (5)
('O021', 'Monitor', 'Output Device', 'OutputPro Tech', 15, 8000.00),
('O022', 'Printer', 'Output Device', 'OutputPro Tech', 10, 6000.00),
('O023', 'Speaker', 'Output Device', 'OutputPro Tech', 25, 2000.00),
('O024', 'Headphones', 'Output Device', 'OutputPro Tech', 20, 1500.00),
('O025', 'Projector', 'Output Device', 'OutputPro Tech', 5, 15000.00),

-- STORAGE AND EXPANSION COMPONENTS (10)
('S026', 'Optical Drive (CD/DVD/Blu-ray)', 'Storage & Expansion', 'CompParts Hub', 10, 2500.00),
('S027', 'Memory Card Reader', 'Storage & Expansion', 'CompParts Hub', 15, 1200.00),
('S028', 'USB Flash Drive', 'Storage & Expansion', 'CompParts Hub', 30, 600.00),
('S029', 'Network Interface Card (NIC)', 'Storage & Expansion', 'CompParts Hub', 12, 1800.00),
('S030', 'Sound Card', 'Storage & Expansion', 'CompParts Hub', 8, 2500.00),
('S031', 'Expansion Slot (PCI/PCIe)', 'Storage & Expansion', 'CompParts Hub', 10, 900.00),
('S032', 'CMOS Battery', 'Storage & Expansion', 'CompParts Hub', 20, 300.00),
('S033', 'BIOS/UEFI Chip', 'Storage & Expansion', 'CompParts Hub', 6, 1200.00),
('S034', 'SATA Cable', 'Storage & Expansion', 'CompParts Hub', 25, 250.00),
('S035', 'NVMe Connector', 'Storage & Expansion', 'CompParts Hub', 15, 800.00),

-- PERIPHERAL AND CONNECTIVITY COMPONENTS (10)
('P036', 'USB Port', 'Peripheral & Connectivity', 'LinkWare Tech', 20, 500.00),
('P037', 'HDMI Port', 'Peripheral & Connectivity', 'LinkWare Tech', 15, 800.00),
('P038', 'Ethernet Port', 'Peripheral & Connectivity', 'LinkWare Tech', 12, 700.00),
('P039', 'VGA Port', 'Peripheral & Connectivity', 'LinkWare Tech', 10, 600.00),
('P040', 'Audio Jack', 'Peripheral & Connectivity', 'LinkWare Tech', 25, 300.00),
('P041', 'Power Connector', 'Peripheral & Connectivity', 'LinkWare Tech', 18, 400.00),
('P042', 'Bluetooth Adapter', 'Peripheral & Connectivity', 'LinkWare Tech', 14, 900.00),
('P043', 'Wi-Fi Adapter', 'Peripheral & Connectivity', 'LinkWare Tech', 16, 1200.00),
('P044', 'Docking Station', 'Peripheral & Connectivity', 'LinkWare Tech', 8, 3500.00),
('P045', 'External Hard Drive', 'Peripheral & Connectivity', 'LinkWare Tech', 10, 6000.00),

-- CASING AND STRUCTURAL COMPONENTS (5)
('C046', 'Computer Case / Chassis', 'Casing & Structural', 'BuildPro Hardware', 10, 5000.00),
('C047', 'Side Panel', 'Casing & Structural', 'BuildPro Hardware', 12, 1200.00),
('C048', 'Dust Filter', 'Casing & Structural', 'BuildPro Hardware', 20, 400.00),
('C049', 'Front Panel (Power button, LEDs, ports)', 'Casing & Structural', 'BuildPro Hardware', 10, 800.00),
('C050', 'Motherboard Standoffs', 'Casing & Structural', 'BuildPro Hardware', 25, 200.00);
GO
