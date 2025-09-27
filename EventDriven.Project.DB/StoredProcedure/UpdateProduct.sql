CREATE PROCEDURE [dbo].[UpdateProduct]
    @ProductId INT,  
    @ProductName VARCHAR(30) = NULL,  
    @Quantity INT = NULL,  
    @Amount DECIMAL(15,2) = NULL,  
    @DetailName VARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE [dbo].[Product]
        SET ProductName = ISNULL(@ProductName, ProductName),
            Quantity = ISNULL(@Quantity, Quantity),
            Amount = ISNULL(@Amount, Amount)
        WHERE ProductId = @ProductId;

        UPDATE [dbo].[ProductDetails]
        SET Name = ISNULL(@DetailName, Name)
        WHERE ProductId = @ProductId;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;

