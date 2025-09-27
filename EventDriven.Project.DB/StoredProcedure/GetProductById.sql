CREATE PROCEDURE [dbo].[GetProductById]
    @ProductId INT
AS
BEGIN
    SELECT 
        p.ProductId,
        p.ProductName,
        p.Quantity,
        p.Amount,
        pd.Id AS ProductDetailsId,
        pd.Name
    FROM 
        [dbo].[Product] AS p
    INNER JOIN 
        [dbo].[ProductDetails] AS pd ON p.ProductId = pd.ProductId
    WHERE 
        p.ProductId = @ProductId;
END;
