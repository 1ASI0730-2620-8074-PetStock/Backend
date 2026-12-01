using PetStock.API.Sales.Domain.Model.Aggregates;
using PetStock.API.Sales.Domain.Model.Commands;
using Xunit;

namespace PetStock.API.Tests.Unit.Sales;

public class SaleTests
{
    [Fact]
    public void Constructor_NoItems_ThrowsArgumentException()
    {
        // Arrange
        var command = new CreateSaleCommand(
            UserId: 1,
            CustomerId: null,
            PaymentMethod: "Cash",
            Items: new List<CreateSaleItemCommand>());

        // Act
        var act = () => new Sale(command);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void AddItem_InvalidQuantity_ThrowsArgumentException()
    {
        // Arrange
        var command = new CreateSaleCommand(
            UserId: 1,
            CustomerId: null,
            PaymentMethod: "Cash",
            Items: new List<CreateSaleItemCommand> { new(ProductId: 1, Quantity: 2, UnitPrice: 10m) });
        var sale = new Sale(command);

        // Act
        var act = () => sale.AddItem(productId: 2, quantity: 0, unitPrice: 5m);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void AddItem_ValidData_UpdatesTotalAmount()
    {
        // Arrange
        var command = new CreateSaleCommand(
            UserId: 1,
            CustomerId: null,
            PaymentMethod: "Cash",
            Items: new List<CreateSaleItemCommand> { new(ProductId: 1, Quantity: 2, UnitPrice: 10m) });
        var sale = new Sale(command);

        // Act
        sale.AddItem(productId: 2, quantity: 3, unitPrice: 5m);

        // Assert
        Assert.Equal(35m, sale.TotalAmount); // 2*10 + 3*5
    }
}