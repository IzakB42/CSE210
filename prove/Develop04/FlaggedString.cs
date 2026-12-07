using System.Dynamic;

class FlaggedString
{
    private string _prompt;
    private bool _beenUsed;

    public FlaggedString(string prompt, bool hidden)
    {
        _prompt = prompt;
        _beenUsed = hidden;
    }
    public string GetPrompt()
    {
        return _prompt;
    }
    public void SetBeenUsed(bool hidden)
    {
        _beenUsed = hidden;
    }
    public bool GetBeenUsed()
    {
        return _beenUsed;
    }
}