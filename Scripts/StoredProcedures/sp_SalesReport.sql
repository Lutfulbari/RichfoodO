-- Example stored procedure to get sales report by date range
CREATE PROCEDURE sp_SalesReport
    @FromDate DATE,
    @ToDate DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT CAST(o.CreatedAt AS DATE) AS [Date], SUM(oi.Quantity * oi.UnitPrice) AS TotalSales
    FROM Orders o
    JOIN OrderItems oi ON o.Id = oi.OrderId
    WHERE CAST(o.CreatedAt AS DATE) BETWEEN @FromDate AND @ToDate
    GROUP BY CAST(o.CreatedAt AS DATE)
    ORDER BY CAST(o.CreatedAt AS DATE);
END
GO
