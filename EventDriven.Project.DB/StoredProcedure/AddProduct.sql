CREATE PROCEDURE [dbo].[AddProduct]
    @ProductName VARCHAR(100),
    @Category VARCHAR(50),
    @Supplier VARCHAR(100),
    @Quantity INT,
    @Amount DECIMAL(15,2)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO [dbo].[Product] (ProductId, ProductName, Category, Supplier, Quantity, Amount)
    VALUES (CONVERT(VARCHAR(20), NEWID()), @ProductName, @Category, @Supplier, @Quantity, @Amount);
END;
GO