-- Sample SQL: keywords, strings, numbers, comments.
CREATE TABLE Orders (
    OrderId     INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId  INT NOT NULL,
    OrderDate   DATETIME DEFAULT GETDATE(),
    Amount      DECIMAL(10, 2) NOT NULL,
    Notes       NVARCHAR(255) NULL
);

/* Aggregate revenue per customer for the current year,
   demonstrating block comments and folding. */
SELECT
    c.CustomerId,
    c.Name,
    COUNT(*)        AS OrderCount,
    SUM(o.Amount)   AS TotalRevenue
FROM Orders o
INNER JOIN Customers c ON c.CustomerId = o.CustomerId
WHERE o.OrderDate >= '2026-01-01'
  AND o.Amount > 0
GROUP BY c.CustomerId, c.Name
HAVING SUM(o.Amount) > 1000.00
ORDER BY TotalRevenue DESC;

UPDATE Orders
SET Notes = N'Reviewed'
WHERE OrderId IN (SELECT TOP 10 OrderId FROM Orders ORDER BY Amount DESC);
