namespace cinemaTickets.Models
{
    // Everything that has an Id can be used with EntityService<T>.
    public interface IEntity
    {
        int Id { get; set; }
    }
}
