CREATE PROCEDURE [dbo].[DeleteProduct]
    @ProductId VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM [dbo].[Product] WHERE ProductId = @ProductId;
END;
GO