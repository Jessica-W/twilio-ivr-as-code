using Twilio.TwiML.Voice;

namespace API.Controllers;

public static class SayStandards
{
    public static readonly Say.VoiceEnum? Voice = Say.VoiceEnum.PollyAmyNeural;
    public static readonly Say.LanguageEnum? Lang = Say.LanguageEnum.EnGb;
}