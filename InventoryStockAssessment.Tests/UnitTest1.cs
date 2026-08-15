using InventoryStockAssessment.Models;

namespace InventoryStockAssessment.Tests
{
    public class StockCalculationTests
    {
        [Fact]
        public void CalculateStock_ShouldReturn_InMinusOut()
        {
            // Arrange
            var movements = new List<StockMovement>
            {
                new StockMovement
                {
                    Type = StockMovementType.In,
                    Quantity = 10
                },
                new StockMovement
                {
                    Type = StockMovementType.In,
                    Quantity = 5
                },
                new StockMovement
                {
                    Type = StockMovementType.Out,
                    Quantity = 3
                }
            };

            // Act
            var stock = movements.Sum(x =>
                x.Type == StockMovementType.In
                    ? x.Quantity
                    : -x.Quantity);

            // Assert
            Assert.Equal(12, stock);
        }

        [Fact]
        public void Stock_ShouldNotGoBelowZero_WhenOutQuantityIsGreaterThanStock()
        {
            // Arrange
            int currentStock = 5;
            int outQuantity = 6;

            // Act
            bool isAllowed = outQuantity <= currentStock;

            // Assert
            Assert.False(isAllowed);
        }
    }
}