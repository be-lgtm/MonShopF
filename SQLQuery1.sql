-- Voir les 10 derniers ajouts au panier avec détails
SELECT TOP 10
    c.Id AS 'ID Panier',
    c.SessionId AS 'ID Session (Cookie)',
    p.Name AS 'Nom Produit',
    p.Price AS 'Prix',
    c.Quantity AS 'Quantité',
    (p.Price * c.Quantity) AS 'Total',
    c.AddedAt AS 'Date Ajout'
FROM dbo.CartItems c
INNER JOIN dbo.Products p ON c.ProductId = p.Id
ORDER BY c.AddedAt DESC