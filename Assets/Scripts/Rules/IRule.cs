using UnityEngine;

public interface IRule
{
    public bool Matches(object document);
    public string GetDescription();
    public string GetRuleError();
}
