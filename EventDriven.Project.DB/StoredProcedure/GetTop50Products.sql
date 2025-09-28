CREATE PROCEDURE [dbo].[GetTop50Products]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 50 ProductId, ProductName, Quantity, Amount
    FROM [dbo].[Product]
    ORDER BY ProductId DESC;
END;
