CREATE TABLE [dbo].[Product]
(
    [ProductId] INT NOT NULL PRIMARY KEY IDENTITY(1,1),
    [ProductName] VARCHAR(30) NULL,
    [Quantity] INT NULL,
    [Amount] DECIMAL(15,2) NULL
);
