CREATE PROCEDURE [dbo].[UpdateProduct]
    @ProductId INT,
    @ProductName VARCHAR(30) = NULL,
    @Quantity INT = NULL,
    @Amount DECIMAL(15,2) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE [dbo].[Product]
    SET ProductName = ISNULL(@ProductName, ProductName),
        Quantity = ISNULL(@Quantity, Quantity),
        Amount = ISNULL(@Amount, Amount)
    WHERE ProductId = @ProductId;
END;
