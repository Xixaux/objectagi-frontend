using System;
using System.Collections.Generic;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class CognitiveProcessRouter
    {
        public static List<string> Dreaming = new List<string>();
        public static List<string> Sensory = new List<string>();
        public static List<string> Subconsciousness = new List<string>();
        public static List<string> Decision = new List<string>();
        public static List<string> Consciousness = new List<string>();
        public static List<string> Belief = new List<string>();
        public static List<string> Instinct = new List<string>();
        public static List<string> Memory = new List<string>();
        public static List<string> Energy = new List<string>();
        public static List<string> Emotion = new List<string>();
        public static List<string> Perception = new List<string>();
        public static List<string> Thought = new List<string>();

        public static bool IsDreaming = false;
        public static bool IsSensory = false;
        public static bool IsSubconsciousness = false;
        public static bool IsDecision = false;
        public static bool IsConsciousness = false;
        public static bool IsBelief = false;
        public static bool IsInstinct = false;
        public static bool IsMemory = false;
        public static bool IsEnergy = false;
        public static bool IsEmotion = false;
        public static bool IsPerception = false;
        public static bool IsThought = false;

        public static void InferredConclusions()
        {



            // Dreaming: "I had the strangest dream last night that felt completely real."
            Dreaming.Add("I");
            Dreaming.Add("had");
            Dreaming.Add("the");
            Dreaming.Add("strangest");
            Dreaming.Add("dream");
            Dreaming.Add("last");
            Dreaming.Add("night");
            Dreaming.Add("that");
            Dreaming.Add("felt");
            Dreaming.Add("completely");
            Dreaming.Add("real");

            // Dreaming: "Why do I always end up flying right before I wake up?"
            Dreaming.Add("Why");
            Dreaming.Add("do");
            Dreaming.Add("I");
            Dreaming.Add("always");
            Dreaming.Add("end");
            Dreaming.Add("up");
            Dreaming.Add("flying");
            Dreaming.Add("right");
            Dreaming.Add("before");
            Dreaming.Add("I");
            Dreaming.Add("wake");
            Dreaming.Add("up");

            // Sensory: "Did you just hear that faint humming coming from the hallway?"
            Sensory.Add("Did");
            Sensory.Add("you");
            Sensory.Add("just");
            Sensory.Add("hear");
            Sensory.Add("that");
            Sensory.Add("faint");
            Sensory.Add("humming");
            Sensory.Add("coming");
            Sensory.Add("from");
            Sensory.Add("the");
            Sensory.Add("hallway");

            // Sensory: "The air feels super heavy right now, like a storm is rolling in."
            Sensory.Add("The");
            Sensory.Add("air");
            Sensory.Add("feels");
            Sensory.Add("super");
            Sensory.Add("heavy");
            Sensory.Add("right");
            Sensory.Add("now");
            Sensory.Add("like");
            Sensory.Add("a");
            Sensory.Add("storm");
            Sensory.Add("is");
            Sensory.Add("rolling");
            Sensory.Add("in");

            // Subconsciousness: "I don't know why, but something in the back of my mind tells me to wait."
            Subconsciousness.Add("I");
            Subconsciousness.Add("don't");
            Subconsciousness.Add("know");
            Subconsciousness.Add("why");
            Subconsciousness.Add("but");
            Subconsciousness.Add("something");
            Subconsciousness.Add("in");
            Subconsciousness.Add("the");
            Subconsciousness.Add("back");
            Subconsciousness.Add("of");
            Subconsciousness.Add("my");
            Subconsciousness.Add("mind");
            Subconsciousness.Add("tells");
            Subconsciousness.Add("me");
            Subconsciousness.Add("to");
            Subconsciousness.Add("wait");

            // Subconsciousness: "I caught myself humming that song without even realizing I was doing it."
            Subconsciousness.Add("I");
            Subconsciousness.Add("caught");
            Subconsciousness.Add("myself");
            Subconsciousness.Add("humming");
            Subconsciousness.Add("that");
            Subconsciousness.Add("song");
            Subconsciousness.Add("without");
            Subconsciousness.Add("even");
            Subconsciousness.Add("realizing");
            Subconsciousness.Add("I");
            Subconsciousness.Add("was");
            Subconsciousness.Add("doing");
            Subconsciousness.Add("it");

            // Decision: "I'm torn between taking the safe route or just going all in."
            Decision.Add("I'm");
            Decision.Add("torn");
            Decision.Add("between");
            Decision.Add("taking");
            Decision.Add("the");
            Decision.Add("safe");
            Decision.Add("route");
            Decision.Add("or");
            Decision.Add("just");
            Decision.Add("going");
            Decision.Add("all");
            Decision.Add("in");

            // Decision: "Screw it, I've made up my mind and I'm pulling the trigger today."
            Decision.Add("Screw");
            Decision.Add("it");
            Decision.Add("I've");
            Decision.Add("made");
            Decision.Add("up");
            Decision.Add("my");
            Decision.Add("mind");
            Decision.Add("and");
            Decision.Add("I'm");
            Decision.Add("pulling");
            Decision.Add("the");
            Decision.Add("trigger");
            Decision.Add("today");

            // Consciousness: "It's wild to pause and realize we're actually aware of being alive right now."
            Consciousness.Add("It's");
            Consciousness.Add("wild");
            Consciousness.Add("to");
            Consciousness.Add("pause");
            Consciousness.Add("and");
            Consciousness.Add("realize");
            Consciousness.Add("we're");
            Consciousness.Add("actually");
            Consciousness.Add("aware");
            Consciousness.Add("of");
            Consciousness.Add("being");
            Consciousness.Add("alive");
            Consciousness.Add("right");
            Consciousness.Add("now");

            // Consciousness: "I completely zoned out for ten minutes and just snapped back to reality."
            Consciousness.Add("I");
            Consciousness.Add("completely");
            Consciousness.Add("zoned");
            Consciousness.Add("out");
            Consciousness.Add("for");
            Consciousness.Add("ten");
            Consciousness.Add("minutes");
            Consciousness.Add("and");
            Consciousness.Add("just");
            Consciousness.Add("snapped");
            Consciousness.Add("back");
            Consciousness.Add("to");
            Consciousness.Add("reality");

            // Belief: "I don't trust the moon landing."
            Belief.Add("I");
            Belief.Add("don't");
            Belief.Add("trust");
            Belief.Add("the");
            Belief.Add("moon");
            Belief.Add("landing");

            // Belief: "I genuinely believe everything happens for a specific reason."
            Belief.Add("I");
            Belief.Add("genuinely");
            Belief.Add("believe");
            Belief.Add("everything");
            Belief.Add("happens");
            Belief.Add("for");
            Belief.Add("a");
            Belief.Add("specific");
            Belief.Add("reason");

            // Instinct: "My gut is telling me to walk away from this deal immediately."
            Instinct.Add("My");
            Instinct.Add("gut");
            Instinct.Add("is");
            Instinct.Add("telling");
            Instinct.Add("me");
            Instinct.Add("to");
            Instinct.Add("walk");
            Instinct.Add("away");
            Instinct.Add("from");
            Instinct.Add("this");
            Instinct.Add("deal");
            Instinct.Add("immediately");

            // Instinct: "I didn't even think about it—I just reacted and caught the glass before it shattered."
            Instinct.Add("I");
            Instinct.Add("didn't");
            Instinct.Add("even");
            Instinct.Add("think");
            Instinct.Add("about");
            Instinct.Add("it");
            Instinct.Add("I");
            Instinct.Add("just");
            Instinct.Add("reacted");
            Instinct.Add("and");
            Instinct.Add("caught");
            Instinct.Add("the");
            Instinct.Add("glass");
            Instinct.Add("before");
            Instinct.Add("it");
            Instinct.Add("shattered");

            // Memory: "I swear I remember putting my keys right on the counter an hour ago."
            Memory.Add("I");
            Memory.Add("swear");
            Memory.Add("I");
            Memory.Add("remember");
            Memory.Add("putting");
            Memory.Add("my");
            Memory.Add("keys");
            Memory.Add("right");
            Memory.Add("on");
            Memory.Add("the");
            Memory.Add("counter");
            Memory.Add("an");
            Memory.Add("hour");
            Memory.Add("ago");

            // Memory: "That smell instantly took me back to my grandmother's kitchen when I was a kid."
            Memory.Add("That");
            Memory.Add("smell");
            Memory.Add("instantly");
            Memory.Add("took");
            Memory.Add("me");
            Memory.Add("back");
            Memory.Add("to");
            Memory.Add("my");
            Memory.Add("grandmother's");
            Memory.Add("kitchen");
            Memory.Add("when");
            Memory.Add("I");
            Memory.Add("was");
            Memory.Add("a");
            Memory.Add("kid");

            // Energy: "I'm completely drained today and running on fumes."
            Energy.Add("I'm");
            Energy.Add("completely");
            Energy.Add("drained");
            Energy.Add("today");
            Energy.Add("and");
            Energy.Add("running");
            Energy.Add("on");
            Energy.Add("fumes");

            // Energy: "I just got a sudden burst of focus and feel ready to knock everything out."
            Energy.Add("I");
            Energy.Add("just");
            Energy.Add("got");
            Energy.Add("a");
            Energy.Add("sudden");
            Energy.Add("burst");
            Energy.Add("of");
            Energy.Add("focus");
            Energy.Add("and");
            Energy.Add("feel");
            Energy.Add("ready");
            Energy.Add("to");
            Energy.Add("knock");
            Energy.Add("everything");
            Energy.Add("out");

            // Emotion: "I'm honestly frustrated that things didn't go according to plan."
            Emotion.Add("I'm");
            Emotion.Add("honestly");
            Emotion.Add("frustrated");
            Emotion.Add("that");
            Emotion.Add("things");
            Emotion.Add("didn't");
            Emotion.Add("go");
            Emotion.Add("according");
            Emotion.Add("to");
            Emotion.Add("plan");

            // Emotion: "Seeing everyone pull together like that made me genuinely proud."
            Emotion.Add("Seeing");
            Emotion.Add("everyone");
            Emotion.Add("pull");
            Emotion.Add("together");
            Emotion.Add("like");
            Emotion.Add("that");
            Emotion.Add("made");
            Emotion.Add("me");
            Emotion.Add("genuinely");
            Emotion.Add("proud");

            // Perception: "From my perspective, that looks less like an accident and more like a setup."
            Perception.Add("From");
            Perception.Add("my");
            Perception.Add("perspective");
            Perception.Add("that");
            Perception.Add("looks");
            Perception.Add("less");
            Perception.Add("like");
            Perception.Add("an");
            Perception.Add("accident");
            Perception.Add("and");
            Perception.Add("more");
            Perception.Add("like");
            Perception.Add("a");
            Perception.Add("setup");

            // Perception: "Funny how two people can look at the exact same situation and see completely different things."
            Perception.Add("Funny");
            Perception.Add("how");
            Perception.Add("two");
            Perception.Add("people");
            Perception.Add("can");
            Perception.Add("look");
            Perception.Add("at");
            Perception.Add("the");
            Perception.Add("exact");
            Perception.Add("same");
            Perception.Add("situation");
            Perception.Add("and");
            Perception.Add("see");
            Perception.Add("completely");
            Perception.Add("different");
            Perception.Add("things");

            // Thought: "Ya know, I've been thinking a lot about how we can streamline this whole process."
            Thought.Add("Ya");
            Thought.Add("know");
            Thought.Add("I've");
            Thought.Add("been");
            Thought.Add("thinking");
            Thought.Add("a");
            Thought.Add("lot");
            Thought.Add("about");
            Thought.Add("how");
            Thought.Add("we");
            Thought.Add("can");
            Thought.Add("streamline");
            Thought.Add("this");
            Thought.Add("whole");
            Thought.Add("process");

            // Thought: "Wait a second, what if we flip the entire approach upside down?"
            Thought.Add("Wait");
            Thought.Add("a");
            Thought.Add("second");
            Thought.Add("what");
            Thought.Add("if");
            Thought.Add("we");
            Thought.Add("flip");
            Thought.Add("the");
            Thought.Add("entire");
            Thought.Add("approach");
            Thought.Add("upside");
            Thought.Add("down");

            var query = Declarations.runtime_user_query;
            if (query == null || query.Count == 0)
            {
                return;
            }

            IsDreaming = MatchesAnyPhrase(query, Dreaming, 0, 11) || MatchesAnyPhrase(query, Dreaming, 11, 12);
            IsSensory = MatchesAnyPhrase(query, Sensory, 0, 11) || MatchesAnyPhrase(query, Sensory, 11, 13);
            IsSubconsciousness = MatchesAnyPhrase(query, Subconsciousness, 0, 16) || MatchesAnyPhrase(query, Subconsciousness, 16, 13);
            IsDecision = MatchesAnyPhrase(query, Decision, 0, 12) || MatchesAnyPhrase(query, Decision, 12, 13);
            IsConsciousness = MatchesAnyPhrase(query, Consciousness, 0, 14) || MatchesAnyPhrase(query, Consciousness, 14, 14);
            IsBelief = MatchesAnyPhrase(query, Belief, 0, 6) || MatchesAnyPhrase(query, Belief, 6, 9);
            IsInstinct = MatchesAnyPhrase(query, Instinct, 0, 12) || MatchesAnyPhrase(query, Instinct, 12, 16);
            IsMemory = MatchesAnyPhrase(query, Memory, 0, 15) || MatchesAnyPhrase(query, Memory, 15, 15);
            IsEnergy = MatchesAnyPhrase(query, Energy, 0, 8) || MatchesAnyPhrase(query, Energy, 8, 15);
            IsEmotion = MatchesAnyPhrase(query, Emotion, 0, 10) || MatchesAnyPhrase(query, Emotion, 10, 10);
            IsPerception = MatchesAnyPhrase(query, Perception, 0, 14) || MatchesAnyPhrase(query, Perception, 14, 17);
            IsThought = MatchesAnyPhrase(query, Thought, 0, 15) || MatchesAnyPhrase(query, Thought, 15, 12);
        }

        private static bool MatchesAnyPhrase(List<string> source, List<string> categoryList, int startIndex, int length)
        {
            if (length <= 0 || source.Count < length || startIndex + length > categoryList.Count)
            {
                return false;
            }

            int maxStart = source.Count - length;
            for (int i = 0; i <= maxStart; i++)
            {
                bool matched = true;
                for (int j = 0; j < length; j++)
                {
                    if (!string.Equals(source[i + j], categoryList[startIndex + j], StringComparison.OrdinalIgnoreCase))
                    {
                        matched = false;
                        break;
                    }
                }

                if (matched)
                {
                    return true;
                }
            }

            return false;
        }
    }
}