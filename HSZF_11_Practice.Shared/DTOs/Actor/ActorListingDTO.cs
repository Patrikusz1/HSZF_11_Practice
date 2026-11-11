namespace HSZF_11_Practice.Shared.DTOs.Actor
{
    public class ActorListingDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public ActorListingDTO()
        {
        }

        public ActorListingDTO(int id, string name)
        {
            Id = id;
            Name = name;
        }
    }
}
