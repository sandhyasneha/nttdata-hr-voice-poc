using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Threading.Tasks;

public class VoiceBot
{
    private readonly ILogger _logger;

    public VoiceBot(ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger<VoiceBot>();
    }

    [Function("VoiceBot")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData req,
        FunctionContext executionContext)
    {
        _logger.LogInformation("VoiceBot function triggered.");

        var formData = await req.ReadFormAsync();
        string speechResult = formData["SpeechResult"];
        string caller = formData["From"];

        _logger.LogInformation($"Received call from: {caller}, SpeechResult: {speechResult}");

        var response = req.CreateResponse(HttpStatusCode.OK);
        response.Headers.Add("Content-Type", "application/xml");

        string twiml = $"<Response><Say>Hello! You said: {speechResult}</Say></Response>";
        await response.WriteStringAsync(twiml);

        return response;
    }
}
