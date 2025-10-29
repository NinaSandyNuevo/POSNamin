CREATE TABLE [dbo].[SalesDetail] (
    [SalesDetailId] INT IDENTITY(1,1) PRIMARY KEY,
    [SalesId] INT NOT NULL,
    [ProductId] VARCHAR(20) NOT NULL,
    [Quantity] INT NOT NULL,
    [TotalPrice] DECIMAL(15,2) NOT NULL,
    FOREIGN KEY ([SalesId]) REFERENCES [Sales]([SalesId]),
    FOREIGN KEY ([ProductId]) REFERENCES [Product]([ProductId])
);
