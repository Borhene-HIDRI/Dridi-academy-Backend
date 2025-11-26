namespace Backend.Responses
{
    public record LoginResponse(
       bool IsSuccess, string Message = null!, string Token = null!)
    {
    }
}