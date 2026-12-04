using System.ComponentModel.DataAnnotations;

namespace PanBilecik.Features.Events;

public class EventForm : IValidatableObject
{
    [Required(ErrorMessage = "Podaj nazwę wydarzenia.")]
    public string? Name { get; set; }

    [Required(ErrorMessage = "Podaj miejsce wydarzenia.")]
    public string? Place { get; set; }

    [Required(ErrorMessage = "Podaj datę wydarzenia.")]
    public DateTime? Date { get; set; }

    [Required(ErrorMessage = "Podaj cenę biletu.")]
    public decimal? Price { get; set; }

    [Required(ErrorMessage = "Podaj liczbę biletów.")]
    [Range(1, int.MaxValue, ErrorMessage = "Liczba biletów musi być większa od zera.")]
    public int? TicketCount { get; set; }

    public string? Description { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Date.HasValue && Date.Value < DateTime.Now)
        {
            yield return new ValidationResult(
                "Data wydarzenia nie może być w przeszłości.",
                new[] { nameof(Date) });
        }

        if (Price.HasValue && Price.Value < 0)
        {
            yield return new ValidationResult(
                "Cena nie może być ujemna.",
                new[] { nameof(Price) });
        }
    }
}
