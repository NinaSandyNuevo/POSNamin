CREATE TABLE [dbo].[ProductDetails]
(
    [Id] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [ProductId] INT NOT NULL,
    [Name] VARCHAR(100) NOT NULL,
    FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Product]([ProductId])
);