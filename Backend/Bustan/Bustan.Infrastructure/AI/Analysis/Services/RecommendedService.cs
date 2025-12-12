//using Bustan.Application.Interfaces.IServices;
//using FluentValidation;
//using MediatR;
//using Microsoft.AspNetCore.Mvc;

//[ApiController]
//[Route("api/ai/chat")]
//public class AiChatController : ControllerBase
//{
//    private readonly ISender _sender;

//    public AiChatController(ISender sender)
//    {
//        _sender = sender;
//    }
//    [HttpPost]
//    public async Task<IActionResult> SendMessage(
//        [FromBody] SendMessageRequest request)
//    {
//        var result = await _sender.Send(
//            new SendMessageQuery(request.UserId, request.Message));
//        return Ok(result);
//    }
//}
//public class SendMessageRequest
//{
//    public string UserId { get; set; }
//    public string Message { get; set; }
//}

//public record SendMessageQuery
//    (string UserId, string Message) : IRequest<string>;

//public class SendMessageQueryHandler 
//    : IRequestHandler<SendMessageQuery, string>
//{
//    private readonly IChatService _chatService;
//    public SendMessageQueryHandler(IChatService chatService)
//    {
//        _chatService = chatService;
//    }
//    public async Task<string> Handle(
//        SendMessageQuery request, CancellationToken token)
//    {
//        return await _chatService
//            .ProcessUserMessage(request.UserId, request.Message);
//    }
//}
//public class SendMessageValidator 
//    : AbstractValidator<SendMessageQuery>
//{
//    public SendMessageValidator()
//    {
//        RuleFor(x => x.UserId).NotEmpty();
//        RuleFor(x => x.Message)
//        .NotEmpty()
//        .MinimumLength(3)
//        .WithMessage("Message must be at least 3 characters.");
//    }
//}
//public interface IChatService
//{
//    Task<string> ProcessUserMessage(string userId, string message);
//}
//public interface IChromaService
//{
//    Task<List<(string text, float score)>> SearchProducts(string query);
//}
//public interface IProductSyncService
//{
//    Task SyncProductsToChroma();
//}

//public class GeminiChatService : IChatService
//{
//    public async Task<string> ProcessUserMessage(
//        string userId, string message)
//    {
//        // TODO: Call Gemini Flash 2.0
//        // TODO: Pull conversation history
//        // TODO: Ask clarifying questions
//        // TODO: Decide if user intent is "recommendation"
//        // TODO: If yes -> query Chroma

//        return "AI response here";
//    }
//}
//public class ChromaService : IChromaService
//{
//    public async Task<List<(string text, float score)>> SearchProducts(
//        string query)
//    {
//        // TODO: Call Chroma Semantic Search
//        return new();
//    }
//}
//public class ProductSyncService : IProductSyncService
//{
//    public async Task SyncProductsToChroma()
//    {
//        // 1. Read the products from DB
//        // 2. Generate embeddings
//        // 3. Store them in Chroma collection
//    }
//}
//public class Product
//{
//    public int Id { get; set; }
//    public string Name { get; set; }
//    public string Description { get; set; }
//    public decimal Price { get; set; }
//    public bool InStock { get; set; }
//}
//public class GeminiSettings
//{
//    public string ApiKey { get; set; }
//    public string Model { get; set; } = "gemini-2.0-flash";
//}