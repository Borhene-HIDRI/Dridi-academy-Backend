namespace Backend.Responses
{
    public record GeneralResponse(
        bool IsSuccess, string Message = null!
        )
    {
    }
}
