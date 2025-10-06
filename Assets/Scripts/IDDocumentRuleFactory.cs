using System.Collections.Generic;

public class IDDocumentRuleFactory
{
    private List<IRule> rules = new ();

    public IDDocumentRuleFactory(string expectedNationality)
    {
        //rules.Add(new NationalityRule(expectedNationality));
        //rules.Add(new IDNumberContainsRule(3));
        //add rules to list here
        //shuffle list
    }

    public IRule GetNextRule()
    {
        var rule = rules[rules.Count - 1];
        rules.Remove(rule);
        //get a rule from the shuffled list and remove it
        return rule;
    }

}
