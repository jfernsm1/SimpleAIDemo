using Microsoft.AspNetCore.Mvc;
using SimpleRAGChat.Services;

namespace SimpleRAGChat.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VectorTestController : ControllerBase
    {
        readonly RAGChatService<Guid> ragChat;
        public VectorTestController(RAGChatService<Guid> ragC)
        {
            this.ragChat = ragC;
        }
        [HttpGet("health")]
        public IActionResult GetHealth()
        {
            return Ok("VectorTestController is healthy");
        }

        [HttpGet("test")]
        public async Task<IActionResult> GetTest(string collectionName)
        {
            CancellationTokenSource callCancellationTokenSource = new();
            CancellationToken callCancellationToken = callCancellationTokenSource.Token;

            var ret = await ragChat.DoChatNow(collectionName, callCancellationToken);
            return Ok("VectorTestController test endpoint: " + ret);
        }


        [HttpGet("saveData")]
        public async Task<IActionResult> DoSaveData(string collectionName)
        {
            CancellationTokenSource callCancellationTokenSource = new();
            CancellationToken callCancellationToken = callCancellationTokenSource.Token;

            var ret = await ragChat.LoadDataNowAsync(callCancellationToken);
            return Ok("VectorTestController Load endpoint: " + ret);
        }
    }
}
