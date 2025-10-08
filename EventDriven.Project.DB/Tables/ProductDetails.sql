CREATE TABLE [dbo].[ProductDetails]
(
    [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [ProductId] VARCHAR(20) NOT NULL,
    [Category] VARCHAR(50) NOT NULL,
    [Supplier] VARCHAR(100) NOT NULL,
    [Name] VARCHAR(100) NOT NULL,
    FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Product]([ProductId])
);
GO