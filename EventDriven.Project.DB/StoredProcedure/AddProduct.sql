CREATE PROCEDURE [dbo].[AddProduct]
    @ProductName VARCHAR(30),
    @Quantity INT,
    @Amount DECIMAL(15,2)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO [dbo].[Product] (ProductName, Quantity, Amount)
    VALUES (@ProductName, @Quantity, @Amount);
END;
