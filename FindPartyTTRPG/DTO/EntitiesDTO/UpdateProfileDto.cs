using FindPartyTTRPG.Data.Entities;

namespace FindPartyTTRPG.DTO.EntitiesDTO;

public record UpdateProfileDto(string? Description, List<Guid>? Tags);