using Microsoft.AspNetCore.Mvc;
using Twilio.AspNet.Common;
using Twilio.TwiML;
using Twilio.TwiML.Voice;

namespace API.Controllers;

[ApiController]
[Route("[controller]")]
public class IvrController : IvrBase<IvrController.IvrState, string>
{
    private static class Stages
    {
        public const string EntryPoint = "EntryPoint";
        public const string CatOrDog = "CatOrDog";
        public const string AskMouseOrApe = "AskMouseOrApe";
        public const string MouseOrApe = "MouseOrApe";
    }

    public class IvrState : IIvrState<string>
    {
        public string Stage { get; set; } = Stages.EntryPoint;
        public string FirstAnimal { get; set; } = "";
        public string SecondAnimal { get; set; } = "";
    }

    private readonly IvrFsm<IvrState> _fsm;

    public IvrController()
    {
        var stateFuncs = new Dictionary<string, Func<IvrState, VoiceRequest, TwiML[]>>
        {
            [Stages.EntryPoint] = (state, _) => ProcessEntryPoint(state),
            [Stages.CatOrDog] = ProcessCatOrDog,
            [Stages.AskMouseOrApe] = (state, _) => ProcessAskMouseOrApe(state),
            [Stages.MouseOrApe] = ProcessMouseOrApe
        };

        _fsm = new IvrFsm<IvrState>(stateFuncs);
    }

    protected override TwiML[] ProcessIvrRequest(VoiceRequest voiceRequest, IvrState state)
    {
        return _fsm.ProcessRequest(voiceRequest, state);
    }

    private static TwiML[] ProcessAskMouseOrApe(IvrState state)
    {
        var gather = new Gather(numDigits: 1, timeout: 10);
        gather.Nest(new Say("1 for mouse, 2 for ape", SayStandards.Voice, 1, SayStandards.Lang));
        state.Stage = Stages.MouseOrApe;

        return [gather];
    }
    
    private static TwiML[] ProcessMouseOrApe(IvrState state, VoiceRequest request)
    {
        switch (request.Digits)
        {
            case "1":
                state.SecondAnimal = "dog";
                
                return [
                    new Say("Squeek", SayStandards.Voice, 1, SayStandards.Lang)
                ];
            
            case "2":
                state.SecondAnimal = "ape";
                
                return [
                    new Say("", SayStandards.Voice, 1, SayStandards.Lang).Phoneme("ook", SsmlPhoneme.AlphabetEnum.Ipa, "/uːk/")
                ];
            
            default:
                state.Stage = Stages.AskMouseOrApe;
                return [new Say("Invalid option", SayStandards.Voice, 1, SayStandards.Lang)];
        }
    }

    private static TwiML[] ProcessCatOrDog(IvrState state, VoiceRequest request)
    {
        var twimlElements = new List<TwiML>();
        
        switch (request.Digits)
        {
            case "1":
                twimlElements.Add(new Say("woof", SayStandards.Voice, 1, SayStandards.Lang));
                twimlElements.Add(new Redirect());
                state.FirstAnimal = "dog";
                state.Stage = Stages.AskMouseOrApe;
                break;
                
            case "2":
                twimlElements.Add(new Say("meow", SayStandards.Voice, 1, SayStandards.Lang));
                twimlElements.Add(new Redirect());
                state.FirstAnimal = "cat";
                state.Stage = Stages.AskMouseOrApe;
                break;
                
            default:
                twimlElements.Add(new Say($"{request.Digits} was pressed", SayStandards.Voice, 1, SayStandards.Lang));
                break;
        }

        return twimlElements.ToArray();
    }

    private static TwiML[] ProcessEntryPoint(IvrState state)
    {
        var gather = new Gather(numDigits: 1, timeout: 10);
        gather.Nest(new Say("1 for dog, 2 for cat", SayStandards.Voice, 1, SayStandards.Lang));
        state.Stage = Stages.CatOrDog;

        return [gather];
    }
}