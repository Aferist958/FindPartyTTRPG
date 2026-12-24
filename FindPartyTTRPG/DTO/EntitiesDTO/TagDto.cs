using FindPartyTTRPG.Data.Entities;

namespace FindPartyTTRPG.DTO.EntitiesDTO;

public record TagDto(string Name, List<User> Users);