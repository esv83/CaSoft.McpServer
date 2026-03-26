namespace CaSoft.StaffActivity.Domain.ValueObjects;

public record Periode
{
    public DateOnly DateFrom { get; }
    public DateOnly DateTo { get; }

    public Periode(DateOnly dateFrom, DateOnly dateTo)
    {
        if (dateFrom > dateTo)
            throw new ArgumentException(
                $"La date de debut ({dateFrom}) ne peut pas etre posterieure a la date de fin ({dateTo}).");

        DateFrom = dateFrom;
        DateTo = dateTo;
    }

    public int NombreJours => DateTo.DayNumber - DateFrom.DayNumber + 1;
}
