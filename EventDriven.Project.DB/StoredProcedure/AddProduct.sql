CREATE PROCEDURE [dbo].[AddProduct]
    @ProductName VARCHAR(30),  
    @Quantity INT,  
    @Amount DECIMAL(15,2),  
    @DetailName VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO [dbo].[Product] (ProductName, Quantity, Amount)
    VALUES (@ProductName, @Quantity, @Amount);

    DECLARE @NewProductId INT = SCOPE_IDENTITY();

    INSERT INTO [dbo].[ProductDetails] (ProductId, Name)
    VALUES (@NewProductId, @DetailName);
END;
