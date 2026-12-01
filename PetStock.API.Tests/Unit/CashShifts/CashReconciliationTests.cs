using PetStock.API.CashShifts.Domain.Model.Aggregates;
using PetStock.API.CashShifts.Domain.Model.Commands;
using Xunit;

namespace PetStock.API.Tests.Unit.CashShifts;

public class CashReconciliationTests
{
    [Fact]
    public void Constructor_ActualGreaterThanExpected_DifferenceIsPositive()
    {
        // Arrange
        var command = new CreateCashReconciliationCommand(CashShiftId: 1, ExpectedAmount: 100m, ActualAmount: 120m);

        // Act
        var reconciliation = new CashReconciliation(command);

        // Assert
        Assert.Equal(20m, reconciliation.Difference);
    }

    [Fact]
    public void Constructor_ActualLessThanExpected_DifferenceIsNegative()
    {
        // Arrange
        var command = new CreateCashReconciliationCommand(CashShiftId: 1, ExpectedAmount: 100m, ActualAmount: 90m);

        // Act
        var reconciliation = new CashReconciliation(command);

        // Assert
        Assert.Equal(-10m, reconciliation.Difference);
    }
}