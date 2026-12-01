using Microsoft.AspNetCore.Mvc;
using Twilio.AspNet.Common;
using Twilio.AspNet.Core;
using Twilio.TwiML;
using Twilio.TwiML.Voice;
using Task = System.Threading.Tasks.Task;

namespace API.Controllers;

public abstract class IvrBase<TState, TStage> : TwilioController
    where TState:IIvrState<TStage>, new()
    where TStage: IComparable
{
    private static readonly Dictionary<string, TState> CallStates = new();

    [HttpPost]
    public async Task<IActionResult> HandleIvr([FromForm] VoiceRequest voiceRequest)
    {
        var response = new VoiceResponse();
        var state = GetCallState(voiceRequest);
        var entryStage = state.Stage;

        for (;;)
        {
            var twimlElements = ProcessIvrRequest(voiceRequest, state);

            foreach (var twimlElement in twimlElements)
            {
                response.Append(twimlElement);
            }

            if (!WouldTerminateCall(twimlElements.LastOrDefault()) || entryStage.Equals(state.Stage))
            {
                break;
            }
        }

        await Task.CompletedTask;
        return TwiML(response);
    }

    protected abstract TwiML[] ProcessIvrRequest(VoiceRequest voiceRequest, TState state);

    protected static VoiceResponse HangUp()
    {
        return new VoiceResponse().Append(new Hangup());
    }
    
    private static TState GetCallState(VoiceRequest voiceRequest)
    {
        if (!CallStates.TryGetValue(voiceRequest.CallSid, out var state))
        {
            state = new TState();
            CallStates[voiceRequest.CallSid] = state;
        }

        return state;
    }
    
    private static bool WouldTerminateCall(TwiML? last)
    {
        return last switch
        {
            Gather => false,
            Twilio.TwiML.Messaging.Redirect => false,
            _ => true
        };
    }
}