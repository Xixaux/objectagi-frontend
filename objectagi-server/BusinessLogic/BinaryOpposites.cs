namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class BinaryOpposites
    {
        // Private mutable list — no readonly anywhere
        public static List<(string Thesis, string Antithesis)> Pairs { get; set; } = new()
        {
                ("up", "down"),
                ("hot", "cold"),
                ("fast", "slow"),
                ("light", "dark"),
                ("true", "false"),
                ("existence", "void"),
                ("loud", "quiet"),
                ("none", "all"),
                ("add", "remove"),
                ("equal", "inequal"),
                ("first", "last"),
                ("minimum", "maximum"),
                ("real", "fake"),
                ("throw", "catch"),
                ("near", "far"),
                ("finite", "infinite"),
                ("odd", "even"),
                ("slave", "master"),
                ("over", "under"),
                ("increase", "decrease"),
                ("increment", "decrement"),
                ("begin", "end"),
                ("before", "after"),
                ("previous", "next"),
                ("same", "different"),
                ("identity", "anonymity"),
                ("positivity", "negativity"),
                ("merge", "separate"),
                ("start", "stop"),
                ("child", "parent"),
                ("small", "large"),
                ("live", "die"),
                ("fact", "fiction"),
                ("with", "without"),
                ("group", "single"),
                ("off", "on"),
                ("short", "tall"),
                ("early", "late"),
                ("single", "multiple"),
                ("vague", "specific"),
                ("loss", "gain"),
                ("direct", "indirect"),
                ("dominant", "recessive"),
                ("line", "segment"),
                ("value", "worth"),
                ("new", "old"),
                ("necessary", "unnecessary"),
                ("friend", "enemy"),
                ("major", "minor"),
                ("sometimes", "never"),
                ("some", "none"),
                ("match", "mismatch"),
                ("left", "right"),
                ("create", "destroy"),
                ("beginning", "end"),
                ("filled", "empty"),
                ("forward", "backward"),
                ("order", "chaos"),
                ("several", "few"),
                ("toward", "away"),
                ("nothing", "everything"),
                ("public", "private"),
                ("perfect", "flawed"),
                ("inside", "outside"),
                ("accept", "reject"),
                ("include", "exclude"),
                ("connect", "disconnect"),
                ("immediate", "delayed"),
                ("success", "fail"),
                ("lead", "follow"),
                ("less", "more"),
                ("big", "little"),
                ("lose", "win"),
                ("possible", "impossible"),
                ("join", "disjoin"),
                ("select", "deselect"),
                ("in", "out"),
                ("against", "for"),
                ("hold", "drop"),
                ("complete", "incomplete"),
                ("base", "derived"),
                ("presence", "absence"),
                ("vertical", "horizontal"),
                ("top", "bottom"),
                ("best", "worst"),
                ("come", "go"),
                ("black", "white"),
                ("opposite", "same"),
                ("yes", "no"),
                ("approve", "disapprove"),
                ("front", "back"),
                ("positive", "negative"),
                ("able", "unable"),
                ("broken", "fixed"),
                ("dimensional", "flat"),
                ("moving", "still"),
                ("push", "pull"),
                ("subtraction", "addition"),
                ("above", "below"),
                ("imperfection", "perfection"),
                ("weak", "strong"),
                ("lower", "higher"),
                ("impossibility", "possibility"),
                ("close", "shut"),
                ("absolute", "variable"),
                ("behind", "infront"),
                ("better", "worstthan"),
                ("active", "inactive"),
                ("affect", "unaffect"),
                ("this", "that"),
                ("high", "low"),
                ("arrive", "leave"),
                ("delete", "add"),
                ("show", "hide"),
                ("dependant", "independant"),
                ("present", "absent"),
                ("cause", "effect"),
                ("find", "lose"),
                ("fix", "break"),
                ("whole", "partial"),
                ("further", "nearer"),
                ("here", "there"),
                ("never", "always"),
                ("symmetry", "asymetrical"),
                ("completion", "incompletion"),
                ("invincibility", "imperviousness"),
                ("balance", "impalance"),
                ("within", "beyond"),
                ("natural", "unnatural"),
                ("normal", "irregular"),
                ("growth", "decay"),
                ("polarity", "middle"),
                ("simple", "complex"),
                ("maybe", "definite"),
                ("directly", "indirectly"),
                ("compare", "contrast"),
                ("neither", "either"),
                ("apart", "together"),
                ("association", "disassociation"),
                ("stay", "go"),
                ("basic", "advanced"),
                ("difference", "same"),
                ("open", "closed"),
                ("lift", "drag"),
                ("problem", "solution"),
                ("appear", "disappear"),
                ("give", "take"),
                ("transform", "preserve"),
                ("reflect", "deflect"),
                ("replace", "keep"),
                ("reverse", "forward"),
                ("unique", "similar"),
                ("full", "empty"),
                ("certain", "uncertain"),
                ("common", "uncommon"),
                ("limit", "unlimit"),
                ("entire", "partial"),
                ("acceleration", "deacceleration"),
                ("reflection", "deflection"),
                ("anything", "something"),
                ("strong", "weak"),
                ("enter", "exit"),
                ("greater", "lesser"),
                ("clear", "unclear"),
                ("represent", "misrepresent"),
                ("leader", "follower"),
                ("equate", "unequate"),
                ("most", "least"),
                ("often", "rarely"),
                ("important", "unimportant"),
                ("require", "optional"),
                ("control", "chaos"),
                ("decline", "keep"),
                ("now", "later"),
                ("any", "some"),
                ("send", "receive"),
                ("allow", "disallow"),
                ("form", "formless"),
                ("thin", "thick"),
                ("likely", "unlikely"),
                ("arrival", "departure"),
                ("long", "short"),
                ("center", "outer"),
                ("fat", "skinny")

        };

        public bool FoundBinaryPair { get; private set; } = false;
        public int FoundPairIndex { get; private set; } = -1;
        public string FoundPairDescription { get; private set; } = "(none found)";
        public string ComparedWords { get; private set; } = "(no comparison made)";

      public void BinaryIndex()
        {
            // Reset results
            FoundBinaryPair = false;
            FoundPairIndex = -1;
            FoundPairDescription = "(none found)";
            ComparedWords = "(no comparison made)";

            var operators = QueryParsing_WordObjectRelationships.or_comparison_operators;

            if (operators == null || operators.Count < 2)
            {
                ComparedWords = "(fewer than 2 words available)";
                return;
            }

            string left  = (operators[0] ?? "").Trim();
            string right = (operators[1] ?? "").Trim();

            if (string.IsNullOrEmpty(left) || string.IsNullOrEmpty(right))
            {
                ComparedWords = $"(invalid: '{left}' or '{right}')";
                return;
            }

            ComparedWords = $"{left} or {right}";

            for (int i = 0; i < Pairs.Count; i++)
            {
                var (thesis, antithesis) = Pairs[i];

                // Forward: thesis or antithesis
                if (string.Equals(left, thesis, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(right, antithesis, StringComparison.OrdinalIgnoreCase))
                {
                    FoundBinaryPair = true;
                    FoundPairIndex = i;
                    FoundPairDescription = $"{thesis} ↔ {antithesis}";
                    return;
                }

                // Reverse: antithesis or thesis
                if (string.Equals(left, antithesis, StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(right, thesis, StringComparison.OrdinalIgnoreCase))
                {
                    FoundBinaryPair = true;
                    FoundPairIndex = i;
                    FoundPairDescription = $"{antithesis} ↔ {thesis} (reversed order)";
                    return;
                }
            }

            // No match
            FoundPairDescription = "(no matching opposite pair)";
        }
    }
}