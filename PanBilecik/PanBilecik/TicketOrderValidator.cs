namespace PanBilecik;

/// Walidator zamówienia biletów realizujący kryteria akceptacji dla H4b.
public static class TicketOrderValidator
{
    public const int MaxTicketsPerOrder = 6;

    public static bool CanPurchaseTickets(int requestedTickets, int availableTickets)
    {
        if (requestedTickets <= 0)
            return false;

        if (requestedTickets > MaxTicketsPerOrder)
            return false;

        if (requestedTickets > availableTickets)
            return false;

        return true;
    }
}
