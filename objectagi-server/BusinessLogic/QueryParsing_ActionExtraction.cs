namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class QueryParsing_ActionExtraction
    {
        public static Dictionary<string, List<int>> ActionWordsFound { get; set; } = new Dictionary<string, List<int>>();    public void DescriptionOfPhysicalAction()
    {
        ActionWordsFound.Clear();

        if (Declarations.runtime_user_query == null || Declarations.runtime_user_query.Count == 0)
        {
            return;
        }

        if (Declarations.runtime_query_action_objects == null || Declarations.runtime_query_action_objects.Count == 0)
        {
            return;
        }

        var actionSet = new HashSet<string>(Declarations.runtime_query_action_objects, StringComparer.OrdinalIgnoreCase);

        for (int i = 0; i < Declarations.runtime_user_query.Count; i++)
        {
            string word = Declarations.runtime_user_query[i]?.Trim();

            if (string.IsNullOrWhiteSpace(word))
                continue;

            if (actionSet.Contains(word))
            {
                if (!ActionWordsFound.ContainsKey(word))
                {
                    ActionWordsFound[word] = new List<int>();
                }

                ActionWordsFound[word].Add(i);
            }
        }
    }
}}

