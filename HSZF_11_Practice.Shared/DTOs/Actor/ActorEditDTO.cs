namespace HSZF_11_Practice.Shared.DTOs.Actor
{
    public class ActorEditDTO : ActorCreateDTO
    {
        public int Id { get; set; }

        public static ActorEditDTO CreateFrom(ActorCreateDTO dto)
        {
            return new ActorEditDTO
            {
                Name = dto.Name,
            };
        }
    }
}
