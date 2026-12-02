using PetStock.API.Inventory.Domain.Model.Aggregates;
using PetStock.API.Inventory.Domain.Model.Commands;
using Xunit;

namespace PetStock.API.Tests.Unit.Inventory;

public class ProductStockTests
{
    [Fact]
    public void Constructor_NegativeCurrentStock_ThrowsArgumentException()
    {
        // Arrange
        var command = new CreateProductStockCommand(ProductId: 1, CurrentStock: -1, MinimumStock: 5);

        // Act
        var act = () => new ProductStock(command);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Constructor_NegativeMinimumStock_ThrowsArgumentException()
    {
        // Arrange
        var command = new CreateProductStockCommand(ProductId: 1, CurrentStock: 10, MinimumStock: -5);

        // Act
        var act = () => new ProductStock(command);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Decrease_QuantityGreaterThanStock_ThrowsInvalidOperationException()
    {
        // Arrange
        var command = new CreateProductStockCommand(ProductId: 1, CurrentStock: 5, MinimumStock: 2);
        var stock = new ProductStock(command);

        // Act
        var act = () => stock.Decrease(10);

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }

    [Fact]
    public void Increase_ValidQuantity_AddsToCurrentStock()
    {
        // Arrange
        var command = new CreateProductStockCommand(ProductId: 1, CurrentStock: 5, MinimumStock: 2);
        var stock = new ProductStock(command);

        // Act
        stock.Increase(10);

        // Assert
        Assert.Equal(15, stock.CurrentStock);
    }

    [Fact]
    public void IsLowStock_CurrentStockBelowOrEqualMinimum_ReturnsTrue()
    {
        // Arrange
        var command = new CreateProductStockCommand(ProductId: 1, CurrentStock: 2, MinimumStock: 2);
        var stock = new ProductStock(command);

        // Act
        var result = stock.IsLowStock;

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsLowStock_CurrentStockAboveMinimum_ReturnsFalse()
    {
        // Arrange
        var command = new CreateProductStockCommand(ProductId: 1, CurrentStock: 10, MinimumStock: 2);
        var stock = new ProductStock(command);

        // Act
        var result = stock.IsLowStock;

        // Assert
        Assert.False(result);
    }
}