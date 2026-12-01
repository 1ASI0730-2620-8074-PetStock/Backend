using PetStock.API.CashShifts.Domain.Model.Aggregates;
using PetStock.API.CashShifts.Domain.Model.Commands;
using Xunit;

namespace PetStock.API.Tests.Unit.CashShifts;

public class CashShiftTests
{
    [Fact]
    public void Constructor_NegativeOpeningAmount_ThrowsArgumentException()
    {
        // Arrange
        var command = new CreateCashShiftCommand(UserId: 1, OpeningAmount: -10m);

        // Act
        var act = () => new CashShift(command);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Close_ValidAmount_RegistersClosingAmount()
    {
        // Arrange
        var command = new CreateCashShiftCommand(UserId: 1, OpeningAmount: 100m);
        var shift = new CashShift(command);

        // Act
        shift.Close(150m);

        // Assert
        Assert.Equal(150m, shift.ClosingAmount);
        Assert.Equal("Closed", shift.Status);
    }

    [Fact]
    public void Close_AlreadyClosed_ThrowsInvalidOperationException()
    {
        // Arrange
        var command = new CreateCashShiftCommand(UserId: 1, OpeningAmount: 100m);
        var shift = new CashShift(command);
        shift.Close(150m);

        // Act
        var act = () => shift.Close(150m);

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }
}