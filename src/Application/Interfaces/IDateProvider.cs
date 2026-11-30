namespace Application.Interfaces;

public interface IDateProvider
{
    DateOnly Today { get; }
}
