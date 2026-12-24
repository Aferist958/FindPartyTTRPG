using FindPartyTTRPG.Data.Entities;

namespace FindPartyTTRPG.DTO.EntitiesDTO;

public record TagDTO(string Name, List<User> Users);