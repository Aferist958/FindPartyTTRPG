using FindPartyTTRPG.Data.Entities;

namespace FindPartyTTRPG.DTO.EntitiesDTO;

public record ProfileDto(Guid Id, string UserName, string Email, string Description, List<string> Tags, List<UserDto> Friends);