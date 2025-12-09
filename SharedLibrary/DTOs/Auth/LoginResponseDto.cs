namespace SharedLibrary.DTOs.Auth
{
    public record LoginResponseDto(string Token, DateTime Expires, UserInfoDto UserInfo);
}
