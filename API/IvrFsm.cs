using Twilio.AspNet.Common;
using Twilio.TwiML;

namespace API;

public class IvrFsm<TState> where TState:IIvrState<string>
{
    private readonly Dictionary<string, Func<TState, VoiceRequest, TwiML[]>> _states;

    public IvrFsm(Dictionary<string, Func<TState, VoiceRequest, TwiML[]>> states)
    {
        _states = states;
    }

    public TwiML[] ProcessRequest(VoiceRequest voiceRequest, TState state)
    {
        return _states.TryGetValue(state.Stage, out var func)
            ? func(state, voiceRequest)
            : [];
    }
}