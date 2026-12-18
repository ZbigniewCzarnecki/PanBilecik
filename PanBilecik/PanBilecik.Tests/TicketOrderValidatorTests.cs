using Xunit;
using PanBilecik;

namespace PanBilecik.Tests;

public class TicketOrderValidatorTests
{
    [Fact]
    public void CanPurchaseTickets_ReturnsTrue_WhenRequestIsValid()
    {
        var result = TicketOrderValidator.CanPurchaseTickets(requestedTickets: 3, availableTickets: 10);
        Assert.True(result);
    }

    [Fact]
    public void CanPurchaseTickets_ReturnsFalse_WhenRequestedIsZeroOrNegative()
    {
        Assert.False(TicketOrderValidator.CanPurchaseTickets(0, 10));
        Assert.False(TicketOrderValidator.CanPurchaseTickets(-2, 10));
    }

    [Fact]
    public void CanPurchaseTickets_ReturnsFalse_WhenExceedsMaxLimit()
    {
        var result = TicketOrderValidator.CanPurchaseTickets(requestedTickets: 7, availableTickets: 20);
        Assert.False(result);
    }

    [Fact]
    public void CanPurchaseTickets_ReturnsFalse_WhenExceedsAvailableTickets()
    {
        var result = TicketOrderValidator.CanPurchaseTickets(requestedTickets: 5, availableTickets: 4);
        Assert.False(result);
    }
}
