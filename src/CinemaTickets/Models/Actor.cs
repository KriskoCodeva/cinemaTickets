namespace cinemaTickets.Models
{
    public class Actor : Person
    {
        public List<ActorMovie> ActorsMovies { get; set; } = new();
    }
}
