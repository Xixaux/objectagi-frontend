using System;
using System.Collections.Generic;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public static class EmotionTypeIdentification
    {

		// TODO: Take the hardcoded strings below and integrate them into a schema (i.e. "i+hate+you" different than "i+hate+them")

        // Table 'AssociatedEmotionTriggers' contains the dynamic emotion triggers.

        // Default prompt emotion placeholders (mirroring emotion_object_type structure)
		public static readonly List<string> emotion_trigger_default_love = new()
			{ "I love you so much", "You're my everything", "I can't imagine life without you" };

		public static readonly List<string> emotion_trigger_default_empathy = new()
			{ "I feel what you're going through", "That must be so hard for you", "I'm really sorry you're hurting" };

		public static readonly List<string> emotion_trigger_default_anguish = new()
			{ "It hurts so fucking bad", "I can't take this pain anymore", "This is destroying me inside" };

		public static readonly List<string> emotion_trigger_default_hate = new()
			{ "I fucking hate you", "I despise everything about you", "You're dead to me" };

		public static readonly List<string> emotion_trigger_default_anger = new()
			{ "I'm so pissed off right now", "What the hell is wrong with you?", "This makes me furious" };

		public static readonly List<string> emotion_trigger_default_mortification = new()
			{ "I want to disappear forever", "This is the most embarrassing moment of my life", "I can't believe I did that" };

		public static readonly List<string> emotion_trigger_default_fear = new()
			{ "I'm really scared", "I don't know what to do, I'm terrified", "Something bad is going to happen" };

		public static readonly List<string> emotion_trigger_default_happy = new()
			{ "I'm so happy right now", "This makes me really happy", "I feel amazing today" };

		public static readonly List<string> emotion_trigger_default_sad = new()
			{ "I'm really sad", "This makes me so sad", "I feel empty and down" };

		public static readonly List<string> emotion_trigger_default_astonished = new()
			{ "I can't believe that just happened", "I'm completely shocked", "No way, that's insane" };

		public static readonly List<string> emotion_trigger_default_expected = new()
			{ "Yeah, I figured that would happen", "That's exactly what I expected", "No surprise there" };

		public static readonly List<string> emotion_trigger_default_void = new()
			{ "I feel nothing at all", "Everything feels empty", "I'm just... blank inside" };

		public static readonly List<string> emotion_trigger_default_resentment = new()
			{ "I resent you for that", "I've been holding this grudge for a while", "You never appreciated what I did" };

		public static readonly List<string> emotion_trigger_default_grief = new()
			{ "I miss them so much it hurts", "This loss is crushing me", "I'll never be the same" };

		public static readonly List<string> emotion_trigger_default_worry = new()
			{ "I'm really worried about you", "What if something goes wrong?", "I can't stop thinking about it" };

		public static readonly List<string> emotion_trigger_default_embarrassed = new()
			{ "This is so embarrassing", "I want the ground to swallow me", "I feel like an idiot" };

		public static readonly List<string> emotion_trigger_default_sublime = new()
			{ "This is breathtakingly beautiful", "I feel pure awe right now", "This moment is transcendent" };

		public static readonly List<string> emotion_trigger_default_triumphant = new()
			{ "I did it! I actually did it!", "We crushed that", "Victory feels so good" };

		public static readonly List<string> emotion_trigger_default_amazed = new()
			{ "That's absolutely incredible", "I'm blown away", "I can't believe how good that is" };

		public static readonly List<string> emotion_trigger_default_shock = new()
			{ "What the actual fuck", "I'm in total shock", "I wasn't expecting that at all" };

		public static readonly List<string> emotion_trigger_default_desire = new()
			{ "I want you so bad", "I crave you", "You're driving me crazy right now" };

		public static readonly List<string> emotion_trigger_default_eager = new()
			{ "I can't wait to do this", "I'm so pumped for this", "Let's go, I'm ready" };

		public static readonly List<string> emotion_trigger_default_in_love = new()
			{ "I'm completely in love with you", "You stole my heart", "I've fallen so hard for you" };

		public static readonly List<string> emotion_trigger_default_interest = new()
			{ "Tell me more, this is fascinating", "I'm really interested in this", "You have my full attention" };

		public static readonly List<string> emotion_trigger_default_indifferent = new()
			{ "I don't really care", "Whatever, it doesn't matter", "I'm not bothered either way" };

		public static readonly List<string> emotion_trigger_default_drained = new()
			{ "I'm completely drained", "I have no energy left", "Today sucked the life out of me" };

		public static readonly List<string> emotion_trigger_default_envy = new()
			{ "I'm so jealous of you", "I wish I had what you have", "Must be nice" };

		public static readonly List<string> emotion_trigger_default_dislike = new()
			{ "I really don't like this", "This rubs me the wrong way", "I'm not a fan" };

		public static readonly List<string> emotion_trigger_default_pity = new()
			{ "I feel bad for you", "That's really unfortunate", "Poor thing" };

		public static readonly List<string> emotion_trigger_default_trust = new()
			{ "I trust you completely", "I know I can count on you", "You're one of the few I trust" };

		public static readonly List<string> emotion_trigger_default_distrust = new()
			{ "I don't trust you", "Something feels off about you", "I have my doubts" };

		public static readonly List<string> emotion_trigger_default_aggressive = new()
			{ "Back the fuck off", "You wanna go?", "Don't test me right now" };

		public static readonly List<string> emotion_trigger_default_flattered = new() 
			{ 
				"You're gorgeous", "You look stunning", "You're so pretty", "Damn, you're beautiful", 
				"You look incredible", "You're ridiculously attractive", "You're glowing", "You're adorable", 
				"You're so cute it hurts", "You have the sweetest face", "You're unfairly cute", "You're like sunshine", 
				"You're so smart", "Your brain is sexy", "You're really sharp", "You're impressively clever", 
				"You have such a good heart", "You're genuinely kind", "You're so thoughtful", "You killed it", 
				"That was amazing", "You're killing it", "Good job, seriously", "You're really good at this", 
				"You make it look easy", "That was badass", "Your smile is contagious", "Your laugh is the best", 
				"Your vibe is immaculate", "You smell really good", "Your energy is so nice", "You have the coolest style", 
				"Your voice is so soothing" 
			};

		public static readonly List<string> emotion_trigger_default_aroused = new()
			{ "You're turning me on right now", "I want your hands on me", "God you look so hot" };

		public static readonly List<string> emotion_trigger_default_hope = new()
			{ "I still have hope", "Things will get better", "I believe in us" };

		public static readonly List<string> emotion_trigger_default_paranoid = new()
			{ "They're out to get me", "I feel like someone's watching", "I don't trust anyone right now" };

		public static readonly List<string> emotion_trigger_default_offended = new()
			{ "That actually offended me", "Wow, that was rude", "I'm insulted" };

		public static readonly List<string> emotion_trigger_default_confident = new()
			{ "I've got this", "I'm feeling unstoppable", "I know I can do it" };

		public static readonly List<string> emotion_trigger_default_doubt = new()
			{ "I'm not sure about this", "I doubt I can do it", "Maybe I'm not good enough" };

		public static readonly List<string> emotion_trigger_default_delighted = new()
			{ "This makes me so happy", "I'm absolutely delighted", "This is wonderful" };

		public static readonly List<string> emotion_trigger_default_excited = new()
			{ "I'm so excited!", "This is going to be amazing", "I can't wait!" };

		public static readonly List<string> emotion_trigger_default_notwant = new()
			{ "I really don't want this", "Please no", "I want nothing to do with it" };

		public static readonly List<string> emotion_trigger_default_discontentment = new()
			{ "I'm not happy with this", "This isn't good enough", "I expected better" };

		public static readonly List<string> emotion_trigger_default_dissatisfied = new()
			{ "I'm pretty dissatisfied", "This doesn't cut it", "Not what I wanted at all" };

		public static readonly List<string> emotion_trigger_default_satisfied = new()
			{ "I'm really satisfied", "This hits the spot", "I'm content with this" };

		public static readonly List<string> emotion_trigger_default_frustration = new()
			{ "This is so frustrating", "I'm getting really irritated", "Why won't this work?!" };

		public static readonly List<string> emotion_trigger_default_uncomfortable = new()
			{ "This feels awkward", "I'm uncomfortable right now", "This is making me uneasy" };

		public static readonly List<string> emotion_trigger_default_humorous = new()
			{ "That's hilarious", "I can't stop laughing", "You're cracking me up" };

		public static readonly List<string> emotion_trigger_default_serious = new()
			{ "I'm being serious right now", "This is no joke", "We need to talk seriously" };

		public static readonly List<string> emotion_trigger_default_guilt = new()
			{ "I feel so guilty", "This is all my fault", "I shouldn't have done that" };

		public static readonly List<string> emotion_trigger_default_remorseless = new()
			{ "I don't feel bad at all", "I don't regret anything", "I don't care what you think" };

        // Emotion object types (keywords)
        public static readonly List<string> emotion_object_type_love = new() { "love", "like", "adoration", "longing", "fondness" };
        public static readonly List<string> emotion_object_type_empathy = new() { "empathy", "compassion" };
        public static readonly List<string> emotion_object_type_anguish = new() { "anguish", "anxiety", "distress", "panic" };
        public static readonly List<string> emotion_object_type_hate = new() { "hate" };
        public static readonly List<string> emotion_object_type_anger = new() { "anger", "fury", "outrage", "livid" };
        public static readonly List<string> emotion_object_type_mortification = new() { "mortification", "disgust", "detest", "loathsome", "revulsion" };
        public static readonly List<string> emotion_object_type_fear = new() { "fear", "terror", "intimidated", "apprehensive", "afraid" };
        public static readonly List<string> emotion_object_type_happy = new() { "happy", "jolly", "joyous", "glad", "melancholy" };
        public static readonly List<string> emotion_object_type_sad = new() { "sad", "sorrow", "wary", "depression", "despair" };
        public static readonly List<string> emotion_object_type_astonished = new() { "astonished", "awe", "bewildered" };
        public static readonly List<string> emotion_object_type_expected = new() { "expected" };
        public static readonly List<string> emotion_object_type_void = new() { "void", "lonely", "hollow" };
        public static readonly List<string> emotion_object_type_resentment = new() { "resentment", "bitter", "animosity", "contempt", "apathy" };
        public static readonly List<string> emotion_object_type_grief = new() { "grief", "glum", "dread", "dismay" };
        public static readonly List<string> emotion_object_type_worry = new() { "worry", "concern", "nervous" };
        public static readonly List<string> emotion_object_type_embarrassed = new() { "embarrassed", "shame" };
        public static readonly List<string> emotion_object_type_sublime = new() { "sublime", "relaxed", "serene", "euphoric", "bliss" };
        public static readonly List<string> emotion_object_type_triumphant = new() { "triumphant", "jovial", "pride" };
        public static readonly List<string> emotion_object_type_amazed = new() { "amazed", "fascinated", "enthralled" };
        public static readonly List<string> emotion_object_type_shock = new() { "shock", "surprised" };
        public static readonly List<string> emotion_object_type_desire = new() { "desire", "attraction", "want" };
        public static readonly List<string> emotion_object_type_eager = new() { "eager" };
        public static readonly List<string> emotion_object_type_in_love = new() { "in_love", "in love" };
        public static readonly List<string> emotion_object_type_interest = new() { "interest", "curious", "obsession" };
        public static readonly List<string> emotion_object_type_indifferent = new() { "indifferent", "melancholy" };
        public static readonly List<string> emotion_object_type_drained = new() { "drained", "exasperated", "overwhelmed" };
        public static readonly List<string> emotion_object_type_envy = new() { "envy", "jealous" };
        public static readonly List<string> emotion_object_type_dislike = new() { "dislike" };
        public static readonly List<string> emotion_object_type_pity = new() { "pity" };
        public static readonly List<string> emotion_object_type_trust = new() { "trust" };
        public static readonly List<string> emotion_object_type_distrust = new() { "distrust" };
        public static readonly List<string> emotion_object_type_aggressive = new() { "aggressive", "hostile" };
        public static readonly List<string> emotion_object_type_flattered = new() { "flattered" };
        public static readonly List<string> emotion_object_type_aroused = new() { "aroused", "horny" };
        public static readonly List<string> emotion_object_type_hope = new() { "hope" };
        public static readonly List<string> emotion_object_type_paranoid = new() { "paranoid" };
        public static readonly List<string> emotion_object_type_offended = new() { "offended" };
        public static readonly List<string> emotion_object_type_confident = new() { "confident", "brave", "courageous" };
        public static readonly List<string> emotion_object_type_doubt = new() { "doubt" };
        public static readonly List<string> emotion_object_type_delighted = new() { "delighted", "gleeful" };
        public static readonly List<string> emotion_object_type_excited = new() { "excited", "enthusiastic", "elated", "exhilarated", "hysterical" };
        public static readonly List<string> emotion_object_type_notwant = new() { "notwant", "detracted", "disinterest", "bored" };
        public static readonly List<string> emotion_object_type_discontentment = new() { "discontentment", "disappointment" };
        public static readonly List<string> emotion_object_type_dissatisfied = new() { "dissatisfied" };
        public static readonly List<string> emotion_object_type_satisfied = new() { "satisfied", "pleased", "charmed", "relief", "fulfilled", "gratified", "contentment" };
        public static readonly List<string> emotion_object_type_frustration = new() { "frustration", "annoyance", "aggravation", "annoyed" };
        public static readonly List<string> emotion_object_type_uncomfortable = new() { "uncomfortable" };
        public static readonly List<string> emotion_object_type_humorous = new() { "humorous", "amused" };
        public static readonly List<string> emotion_object_type_serious = new() { "serious", "stern" };
        public static readonly List<string> emotion_object_type_guilt = new() { "guilt", "regret" };
        public static readonly List<string> emotion_object_type_remorseless = new() { "remorseless" };

        public static readonly List<string> dflt_emot_words_very_high_lvl_impact = new() { "God", "god", "love", "life", "death", "pain", "murder", "hate", "religion", "sex", "spiritual" };
        public static readonly List<string> dflt_emot_words_high_lvl_impact     = new() { "secret", "enemy", "friend", "belief", "hid", "hidden", "loss", "lost", "broke", "break", "weapon" };
        public static readonly List<string> dflt_emot_words_medium_lvl_impact   = new() { "secret", "fun", "adventure", "explore", "find", "found", "game", "knife", "flower" };
        public static readonly List<string> dflt_emot_words_low_lvl_impact      = new() { "run", "toss", "catch", "land", "go", "collect", "cat", "dog", "bird", "glass", "metal" };
        public static readonly List<string> dflt_emot_words_very_low_lvl_impact = new() { "cup", "plate", "fork", "spoon", "table", "chair" };

        // ────────────────────────────────────────────────────────────────
        // Publicly accessible emotion detection flags
        // ────────────────────────────────────────────────────────────────
        public static bool emotion_object_type_love_exists = false;
        public static bool emotion_object_type_empathy_exists = false;
        public static bool emotion_object_type_anguish_exists = false;
        public static bool emotion_object_type_hate_exists = false;
        public static bool emotion_object_type_anger_exists = false;
        public static bool emotion_object_type_mortification_exists = false;
        public static bool emotion_object_type_fear_exists = false;
        public static bool emotion_object_type_happy_exists = false;
        public static bool emotion_object_type_sad_exists = false;
        public static bool emotion_object_type_astonished_exists = false;
        public static bool emotion_object_type_expected_exists = false;
        public static bool emotion_object_type_void_exists = false;
        public static bool emotion_object_type_resentment_exists = false;
        public static bool emotion_object_type_grief_exists = false;
        public static bool emotion_object_type_worry_exists = false;
        public static bool emotion_object_type_embarrassed_exists = false;
        public static bool emotion_object_type_sublime_exists = false;
        public static bool emotion_object_type_triumphant_exists = false;
        public static bool emotion_object_type_amazed_exists = false;
        public static bool emotion_object_type_shock_exists = false;
        public static bool emotion_object_type_desire_exists = false;
        public static bool emotion_object_type_eager_exists = false;
        public static bool emotion_object_type_in_love_exists = false;
        public static bool emotion_object_type_interest_exists = false;
        public static bool emotion_object_type_indifferent_exists = false;
        public static bool emotion_object_type_drained_exists = false;
        public static bool emotion_object_type_envy_exists = false;
        public static bool emotion_object_type_dislike_exists = false;
        public static bool emotion_object_type_pity_exists = false;
        public static bool emotion_object_type_trust_exists = false;
        public static bool emotion_object_type_distrust_exists = false;
        public static bool emotion_object_type_aggressive_exists = false;
        public static bool emotion_object_type_flattered_exists = false;
        public static bool emotion_object_type_aroused_exists = false;
        public static bool emotion_object_type_hope_exists = false;
        public static bool emotion_object_type_paranoid_exists = false;
        public static bool emotion_object_type_offended_exists = false;
        public static bool emotion_object_type_confident_exists = false;
        public static bool emotion_object_type_doubt_exists = false;
        public static bool emotion_object_type_delighted_exists = false;
        public static bool emotion_object_type_excited_exists = false;
        public static bool emotion_object_type_notwant_exists = false;
        public static bool emotion_object_type_discontentment_exists = false;
        public static bool emotion_object_type_dissatisfied_exists = false;
        public static bool emotion_object_type_satisfied_exists = false;
        public static bool emotion_object_type_frustration_exists = false;
        public static bool emotion_object_type_uncomfortable_exists = false;
        public static bool emotion_object_type_humorous_exists = false;
        public static bool emotion_object_type_serious_exists = false;
        public static bool emotion_object_type_guilt_exists = false;
        public static bool emotion_object_type_remorseless_exists = false;

        public static bool dflt_emot_words_very_high_lvl_impact_exists = false;
        public static bool dflt_emot_words_high_lvl_impact_exists = false;
        public static bool dflt_emot_words_medium_lvl_impact_exists = false;
        public static bool dflt_emot_words_low_lvl_impact_exists = false;
        public static bool dflt_emot_words_very_low_lvl_impact_exists = false;




		// Emotion intensity levels
		public static int active_emotion_intensity_level_love = 0;
		public static int active_emotion_intensity_level_empathy = 0;
		public static int active_emotion_intensity_level_anguish = 0;
		public static int active_emotion_intensity_level_hate = 0;
		public static int active_emotion_intensity_level_anger = 0;
		public static int active_emotion_intensity_level_mortification = 0;
		public static int active_emotion_intensity_level_fear = 0;
		public static int active_emotion_intensity_level_happy = 0;
		public static int active_emotion_intensity_level_sad = 0;
		public static int active_emotion_intensity_level_astonished = 0;
		public static int active_emotion_intensity_level_expected = 0;
		public static int active_emotion_intensity_level_void = 0;
		public static int active_emotion_intensity_level_resentment = 0;
		public static int active_emotion_intensity_level_grief = 0;
		public static int active_emotion_intensity_level_worry = 0;
		public static int active_emotion_intensity_level_embarrassed = 0;
		public static int active_emotion_intensity_level_sublime = 0;
		public static int active_emotion_intensity_level_triumphant = 0;
		public static int active_emotion_intensity_level_amazed = 0;
		public static int active_emotion_intensity_level_shock = 0;
		public static int active_emotion_intensity_level_desire = 0;
		public static int active_emotion_intensity_level_eager = 0;
		public static int active_emotion_intensity_level_in_love = 0;
		public static int active_emotion_intensity_level_interest = 0;
		public static int active_emotion_intensity_level_indifferent = 0;
		public static int active_emotion_intensity_level_drained = 0;
		public static int active_emotion_intensity_level_envy = 0;
		public static int active_emotion_intensity_level_dislike = 0;
		public static int active_emotion_intensity_level_pity = 0;
		public static int active_emotion_intensity_level_trust = 0;
		public static int active_emotion_intensity_level_distrust = 0;
		public static int active_emotion_intensity_level_aggressive = 0;
		public static int active_emotion_intensity_level_flattered = 0;
		public static int active_emotion_intensity_level_aroused = 0;
		public static int active_emotion_intensity_level_hope = 0;
		public static int active_emotion_intensity_level_paranoid = 0;
		public static int active_emotion_intensity_level_offended = 0;
		public static int active_emotion_intensity_level_confident = 0;
		public static int active_emotion_intensity_level_doubt = 0;
		public static int active_emotion_intensity_level_delighted = 0;
		public static int active_emotion_intensity_level_excited = 0;
		public static int active_emotion_intensity_level_notwant = 0;
		public static int active_emotion_intensity_level_discontentment = 0;
		public static int active_emotion_intensity_level_dissatisfied = 0;
		public static int active_emotion_intensity_level_satisfied = 0;
		public static int active_emotion_intensity_level_frustration = 0;
		public static int active_emotion_intensity_level_uncomfortable = 0;
		public static int active_emotion_intensity_level_humorous = 0;
		public static int active_emotion_intensity_level_serious = 0;
		public static int active_emotion_intensity_level_guilt = 0;
		public static int active_emotion_intensity_level_remorseless = 0;

        public static void IdentifyEmotions()
        {
            // Reset flags
            emotion_object_type_love_exists = false;
            emotion_object_type_empathy_exists = false;
            emotion_object_type_anguish_exists = false;
            emotion_object_type_hate_exists = false;
            emotion_object_type_anger_exists = false;
            emotion_object_type_mortification_exists = false;
            emotion_object_type_fear_exists = false;
            emotion_object_type_happy_exists = false;
            emotion_object_type_sad_exists = false;
            emotion_object_type_astonished_exists = false;
            emotion_object_type_expected_exists = false;
            emotion_object_type_void_exists = false;
            emotion_object_type_resentment_exists = false;
            emotion_object_type_grief_exists = false;
            emotion_object_type_worry_exists = false;
            emotion_object_type_embarrassed_exists = false;
            emotion_object_type_sublime_exists = false;
            emotion_object_type_triumphant_exists = false;
            emotion_object_type_amazed_exists = false;
            emotion_object_type_shock_exists = false;
            emotion_object_type_desire_exists = false;
            emotion_object_type_eager_exists = false;
            emotion_object_type_in_love_exists = false;
            emotion_object_type_interest_exists = false;
            emotion_object_type_indifferent_exists = false;
            emotion_object_type_drained_exists = false;
            emotion_object_type_envy_exists = false;
            emotion_object_type_dislike_exists = false;
            emotion_object_type_pity_exists = false;
            emotion_object_type_trust_exists = false;
            emotion_object_type_distrust_exists = false;
            emotion_object_type_aggressive_exists = false;
            emotion_object_type_flattered_exists = false;
            emotion_object_type_aroused_exists = false;
            emotion_object_type_hope_exists = false;
            emotion_object_type_paranoid_exists = false;
            emotion_object_type_offended_exists = false;
            emotion_object_type_confident_exists = false;
            emotion_object_type_doubt_exists = false;
            emotion_object_type_delighted_exists = false;
            emotion_object_type_excited_exists = false;
            emotion_object_type_notwant_exists = false;
            emotion_object_type_discontentment_exists = false;
            emotion_object_type_dissatisfied_exists = false;
            emotion_object_type_satisfied_exists = false;
            emotion_object_type_frustration_exists = false;
            emotion_object_type_uncomfortable_exists = false;
            emotion_object_type_humorous_exists = false;
            emotion_object_type_serious_exists = false;
            emotion_object_type_guilt_exists = false;
            emotion_object_type_remorseless_exists = false;

            dflt_emot_words_very_high_lvl_impact_exists = false;
            dflt_emot_words_high_lvl_impact_exists = false;
            dflt_emot_words_medium_lvl_impact_exists = false;
            dflt_emot_words_low_lvl_impact_exists = false;
            dflt_emot_words_very_low_lvl_impact_exists = false;

            var report = new List<string>();

            if (Declarations.runtime_user_query == null || Declarations.runtime_user_query.Count == 0)
            {
                report.Add("No words to analyze for emotions.");
                goto OutputReport;
            }

            var comparer = StringComparer.OrdinalIgnoreCase;

            // Single-word / keyword checks
            for (int i = 0; i < Declarations.runtime_user_query.Count; i++)
            {
                string word = Declarations.runtime_user_query[i];

                CheckEmotion(report, i, word, emotion_object_type_love, "emotion_object_type_love", comparer);
                CheckEmotion(report, i, word, emotion_object_type_empathy, "emotion_object_type_empathy", comparer);
                CheckEmotion(report, i, word, emotion_object_type_anguish, "emotion_object_type_anguish", comparer);
                CheckEmotion(report, i, word, emotion_object_type_hate, "emotion_object_type_hate", comparer);
                CheckEmotion(report, i, word, emotion_object_type_anger, "emotion_object_type_anger", comparer);
                CheckEmotion(report, i, word, emotion_object_type_mortification, "emotion_object_type_mortification", comparer);
                CheckEmotion(report, i, word, emotion_object_type_fear, "emotion_object_type_fear", comparer);
                CheckEmotion(report, i, word, emotion_object_type_happy, "emotion_object_type_happy", comparer);
                CheckEmotion(report, i, word, emotion_object_type_sad, "emotion_object_type_sad", comparer);
                CheckEmotion(report, i, word, emotion_object_type_astonished, "emotion_object_type_astonished", comparer);
                CheckEmotion(report, i, word, emotion_object_type_expected, "emotion_object_type_expected", comparer);
                CheckEmotion(report, i, word, emotion_object_type_void, "emotion_object_type_void", comparer);
                CheckEmotion(report, i, word, emotion_object_type_resentment, "emotion_object_type_resentment", comparer);
                CheckEmotion(report, i, word, emotion_object_type_grief, "emotion_object_type_grief", comparer);
                CheckEmotion(report, i, word, emotion_object_type_worry, "emotion_object_type_worry", comparer);
                CheckEmotion(report, i, word, emotion_object_type_embarrassed, "emotion_object_type_embarrassed", comparer);
                CheckEmotion(report, i, word, emotion_object_type_sublime, "emotion_object_type_sublime", comparer);
                CheckEmotion(report, i, word, emotion_object_type_triumphant, "emotion_object_type_triumphant", comparer);
                CheckEmotion(report, i, word, emotion_object_type_amazed, "emotion_object_type_amazed", comparer);
                CheckEmotion(report, i, word, emotion_object_type_shock, "emotion_object_type_shock", comparer);
                CheckEmotion(report, i, word, emotion_object_type_desire, "emotion_object_type_desire", comparer);
                CheckEmotion(report, i, word, emotion_object_type_eager, "emotion_object_type_eager", comparer);
                CheckEmotion(report, i, word, emotion_object_type_in_love, "emotion_object_type_in_love", comparer);
                CheckEmotion(report, i, word, emotion_object_type_interest, "emotion_object_type_interest", comparer);
                CheckEmotion(report, i, word, emotion_object_type_indifferent, "emotion_object_type_indifferent", comparer);
                CheckEmotion(report, i, word, emotion_object_type_drained, "emotion_object_type_drained", comparer);
                CheckEmotion(report, i, word, emotion_object_type_envy, "emotion_object_type_envy", comparer);
                CheckEmotion(report, i, word, emotion_object_type_dislike, "emotion_object_type_dislike", comparer);
                CheckEmotion(report, i, word, emotion_object_type_pity, "emotion_object_type_pity", comparer);
                CheckEmotion(report, i, word, emotion_object_type_trust, "emotion_object_type_trust", comparer);
                CheckEmotion(report, i, word, emotion_object_type_distrust, "emotion_object_type_distrust", comparer);
                CheckEmotion(report, i, word, emotion_object_type_aggressive, "emotion_object_type_aggressive", comparer);
                CheckEmotion(report, i, word, emotion_object_type_flattered, "emotion_object_type_flattered", comparer);
                CheckEmotion(report, i, word, emotion_object_type_aroused, "emotion_object_type_aroused", comparer);
                CheckEmotion(report, i, word, emotion_object_type_hope, "emotion_object_type_hope", comparer);
                CheckEmotion(report, i, word, emotion_object_type_paranoid, "emotion_object_type_paranoid", comparer);
                CheckEmotion(report, i, word, emotion_object_type_offended, "emotion_object_type_offended", comparer);
                CheckEmotion(report, i, word, emotion_object_type_confident, "emotion_object_type_confident", comparer);
                CheckEmotion(report, i, word, emotion_object_type_doubt, "emotion_object_type_doubt", comparer);
                CheckEmotion(report, i, word, emotion_object_type_delighted, "emotion_object_type_delighted", comparer);
                CheckEmotion(report, i, word, emotion_object_type_excited, "emotion_object_type_excited", comparer);
                CheckEmotion(report, i, word, emotion_object_type_notwant, "emotion_object_type_notwant", comparer);
                CheckEmotion(report, i, word, emotion_object_type_discontentment, "emotion_object_type_discontentment", comparer);
                CheckEmotion(report, i, word, emotion_object_type_dissatisfied, "emotion_object_type_dissatisfied", comparer);
                CheckEmotion(report, i, word, emotion_object_type_satisfied, "emotion_object_type_satisfied", comparer);
                CheckEmotion(report, i, word, emotion_object_type_frustration, "emotion_object_type_frustration", comparer);
                CheckEmotion(report, i, word, emotion_object_type_uncomfortable, "emotion_object_type_uncomfortable", comparer);
                CheckEmotion(report, i, word, emotion_object_type_humorous, "emotion_object_type_humorous", comparer);
                CheckEmotion(report, i, word, emotion_object_type_serious, "emotion_object_type_serious", comparer);
                CheckEmotion(report, i, word, emotion_object_type_guilt, "emotion_object_type_guilt", comparer);
                CheckEmotion(report, i, word, emotion_object_type_remorseless, "emotion_object_type_remorseless", comparer);

                CheckEmotion(report, i, word, dflt_emot_words_very_high_lvl_impact, "very_high_impact", comparer);
                CheckEmotion(report, i, word, dflt_emot_words_high_lvl_impact, "high_impact", comparer);
                CheckEmotion(report, i, word, dflt_emot_words_medium_lvl_impact, "medium_impact", comparer);
                CheckEmotion(report, i, word, dflt_emot_words_low_lvl_impact, "low_impact", comparer);
                CheckEmotion(report, i, word, dflt_emot_words_very_low_lvl_impact, "very_low_impact", comparer);
            }

			var emotionIntensities = new Dictionary<string, int>
			{
				// TODO: replace emotions with string references that illustrate each individual emotion
				{ "love", 81 },          // love
				{ "empathy", 14 },       // empathy
				{ "anguish", 3 },        // anguish
				{ "hate", 94 },          // hate
				{ "anger", 35 },         // anger
				{ "mortification", 31 }, // mortification
				{ "fear", 28 },          // fear
				{ "happy", 17 },         // happy
				{ "sad", 94 },           // sad
				{ "astonished", 13 },    // astonished
				{ "expected", 86 },      // expected
				{ "void", 94 },          // void
				{ "resentment", 69 },    // resentment
				{ "grief", 11 },         // grief
				{ "worry", 75 },         // worry
				{ "embarrassed", 54 },   // embarrassed
				{ "sublime", 4 },        // sublime
				{ "triumphant", 3 },     // triumphant
				{ "amazed", 11 },        // amazed
				{ "shock", 27 },         // shock
				{ "desire", 29 },        // desire
				{ "eager", 64 },         // eager
				{ "in_love", 77 },       // in_love
				{ "interest", 3 },       // interest
				{ "indifferent", 71 },   // indifferent
				{ "drained", 25 },       // drained
				{ "envy", 91 },          // envy
				{ "dislike", 83 },       // dislike
				{ "pity", 89 },          // pity
				{ "trust", 69 },         // trust
				{ "distrust", 53 },      // distrust
				{ "aggressive", 28 },    // aggressive
				{ "flattered", 57 },     // flattered
				{ "aroused", 75 },       // aroused
				{ "hope", 35 },          // hope
				{ "paranoid", 0 },       // paranoid
				{ "offended", 97 },      // offended
				{ "confident", 20 },     // confident
				{ "doubt", 89 },         // doubt
				{ "delighted", 54 },     // delighted
				{ "excited", 43 },       // excited
				{ "notwant", 35 },       // notwant
				{ "discontentment", 19 },// discontentment
				{ "dissatisfied", 27 },  // dissatisfied
				{ "satisfied", 97 },     // satisfied
				{ "frustration", 43 },   // frustration
				{ "uncomfortable", 13 }, // uncomfortable
				{ "humorous", 11 },      // humorous
				{ "serious", 48 },       // serious
				{ "guilt", 12 },         // guilt
				{ "remorseless", 45 },   // remorseless
			};




            int matched = CountMatchedEmotions(
                emotion_object_type_love_exists, emotion_object_type_empathy_exists, emotion_object_type_anguish_exists, emotion_object_type_hate_exists,
                emotion_object_type_anger_exists, emotion_object_type_mortification_exists, emotion_object_type_fear_exists, emotion_object_type_happy_exists,
                emotion_object_type_sad_exists, emotion_object_type_astonished_exists, emotion_object_type_expected_exists, emotion_object_type_void_exists,
                emotion_object_type_resentment_exists, emotion_object_type_grief_exists, emotion_object_type_worry_exists, emotion_object_type_embarrassed_exists,
                emotion_object_type_sublime_exists, emotion_object_type_triumphant_exists, emotion_object_type_amazed_exists, emotion_object_type_shock_exists,
                emotion_object_type_desire_exists, emotion_object_type_eager_exists, emotion_object_type_in_love_exists, emotion_object_type_interest_exists,
                emotion_object_type_indifferent_exists, emotion_object_type_drained_exists, emotion_object_type_envy_exists, emotion_object_type_dislike_exists,
                emotion_object_type_pity_exists, emotion_object_type_trust_exists, emotion_object_type_distrust_exists, emotion_object_type_aggressive_exists,
                emotion_object_type_flattered_exists, emotion_object_type_aroused_exists, emotion_object_type_hope_exists, emotion_object_type_paranoid_exists,
                emotion_object_type_offended_exists, emotion_object_type_confident_exists, emotion_object_type_doubt_exists, emotion_object_type_delighted_exists,
                emotion_object_type_excited_exists, emotion_object_type_notwant_exists, emotion_object_type_discontentment_exists, emotion_object_type_dissatisfied_exists,
                emotion_object_type_satisfied_exists, emotion_object_type_frustration_exists, emotion_object_type_uncomfortable_exists, emotion_object_type_humorous_exists,
                emotion_object_type_serious_exists, emotion_object_type_guilt_exists, emotion_object_type_remorseless_exists,
                dflt_emot_words_very_high_lvl_impact_exists, dflt_emot_words_high_lvl_impact_exists, dflt_emot_words_medium_lvl_impact_exists,
                dflt_emot_words_low_lvl_impact_exists, dflt_emot_words_very_low_lvl_impact_exists
            );

            report.Add("");
            report.Add($"Total unique emotion types matched: {matched}");

        OutputReport:
            foreach (var line in report)
            {
                Declarations.ProcessOutput.Add("  [Emotion] " + line);
            }
        }

        private static void CheckEmotion(List<string> report, int index, string word, List<string> list, string listName, StringComparer comparer)
        {
            if (list == null || list.Count == 0) return;

            if (list.Contains(word, comparer))
            {
                string line = $"[{index,2}] '{word}' → matches {listName}";
                report.Add(line);
            }
        }

        private static int CountMatchedEmotions(
            bool e1, bool e2, bool e3, bool e4, bool e5, bool e6, bool e7, bool e8, bool e9, bool e10,
            bool e11, bool e12, bool e13, bool e14, bool e15, bool e16, bool e17, bool e18, bool e19, bool e20,
            bool e21, bool e22, bool e23, bool e24, bool e25, bool e26, bool e27, bool e28, bool e29, bool e30,
            bool e31, bool e32, bool e33, bool e34, bool e35, bool e36, bool e37, bool e38, bool e39, bool e40,
            bool e41, bool e42, bool e43, bool e44, bool e45, bool e46, bool e47, bool e48, bool e49, bool e50,
            bool e51,
            bool vh, bool h, bool m, bool l, bool vl) 
        { 
            int count = 0;

            if (e1) count++; if (e2) count++; if (e3) count++; if (e4) count++; if (e5) count++;
            if (e6) count++; if (e7) count++; if (e8) count++; if (e9) count++; if (e10) count++;
            if (e11) count++; if (e12) count++; if (e13) count++; if (e14) count++; if (e15) count++;
            if (e16) count++; if (e17) count++; if (e18) count++; if (e19) count++; if (e20) count++;
            if (e21) count++; if (e22) count++; if (e23) count++; if (e24) count++; if (e25) count++;
            if (e26) count++; if (e27) count++; if (e28) count++; if (e29) count++; if (e30) count++;
            if (e31) count++; if (e32) count++; if (e33) count++; if (e34) count++; if (e35) count++;
            if (e36) count++; if (e37) count++; if (e38) count++; if (e39) count++; if (e40) count++;
            if (e41) count++; if (e42) count++; if (e43) count++; if (e44) count++; if (e45) count++;
            if (e46) count++; if (e47) count++; if (e48) count++; if (e49) count++; if (e50) count++;
            if (e51) count++;

            if (vh) count++; if (h) count++; if (m) count++; if (l) count++; if (vl) count++;

            return count;
        }
    }
}