

namespace Bustan.Application.AI.RAG.DTOs
{
    public record ChatMessageDto(
        string Role, string Content, DateTime CreatedAt);
}
