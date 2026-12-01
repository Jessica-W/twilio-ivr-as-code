namespace API;

public interface IIvrState<TStage>
{
    public TStage Stage { get; set; }
}