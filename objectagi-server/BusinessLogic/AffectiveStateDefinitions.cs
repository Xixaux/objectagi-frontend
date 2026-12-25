using IntelligenceAnalytics.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Pipelines;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FrontEndObjectAGI.Server.BusinessLogic
{

    // TODO: Integrate into AffectiveMemoryStates Db
    // TODO: These functions define the affective state definitions, but they don't speak to pulling any information from how the AI actually feels in order to match to the definitions. You're probably doing that with individual files, and that's fine, but you need to decide if there's any of that or anything to do with that type of functionality that needs to be defined in this function.

    // TODO: These affective states are defined in terms of their definition, but you need the actual cognitive regions to be outlined so that things such as surprise, etc., happens, of course. So, the definitions need to illustrate or the definitions need to be accurate illustration of how the functions that they're pointing to works, but you need the actual functions to be defined and called. So, the next step would be to finish making files for all the affective state profiles.

    /*
		CORE 
		"disinterest"  not interesting
		"dislike"  not like
		"angry" feelings towards source cause: disliked, not trusted, action: do not want event to happen, feel: even should not happen, feel: disrespect
		"detracted"  not attracted to
		"happy" // TODO
		"hate"  // TODO
		"in love" // TODO
		"want"  to want/desire
		"guilt" // TODO
		"happy"  // TODO
		"like"  // TODO
		"love" // TODO
		"fear/afraid" not know what something is/can do/will do and fear for safety
		"attraction" to find appealing {recursive affective state}
		"not want" 
		"fear"  not want something to happen and be afraid it does
		"sad" "i think the party is over" if party liked if event over, sad, reason" do not want party to be over
		"embarrassed" // TODO
		"humor"  // TODO
		"curious" want to know 


		DERIVED
		"bored" to find nothing interesting but want to
		"doubt" to think something is unlikely
		"dissatisfied" not what was expected and hoped for
		"concern" think something bay may happen and not want it to
		"disappointed" something wanted did not happen
		"worry" fear something unwanted will happen
		"shame" deeply embarrassed with over something 
		"shock" extreme level of surprise
		"eager" excited to do something 
		"amazed" something is extremely interesting and impressive
		"amused" something is slightly interesting and slightly humorous
		"hope" want something to happen that it is believed may not 
		"horny/aroused" physical desire for sexual activity
		"paranoid" scared about something without a reason to believe to be scared
		"proud"  happy and impressed with self over something 
		"interest" want to experience something 
		"hostile" a feeling to express anger
		"regret" wish i did not do something i did
		"relief" when something you feared would happen did not happen
		"discontentment" not satisfied in something because it is not what was wanted and expected
		"apathy" high level of anger and resentment 
		"pleased" when you are happy about something that is not intense
		"excited" high positive emotional level of interest and enthusiasm about something 
		"distrust" do not believe in the expressed intention of something
		"surprised" did not expect something to happen and do not think it is likely that it did
		"brave" to face something that is considered difficult and threatening
		"outraged" // TODO
		"exhilarated"   // TODO
		"hysterical"  // TODO 
		"mortified" // TODO
		"aggressive"  // TODO
		"elated"  // TODO
		"jealous" want what someone else has and is angry at self for not having it 
		"astonished" find something both extremely interesting and impressive
		"panic" fear about something happening that threatens self while feeling powerless to stop it
		"lonely" desiring compansionship and not having it
		"offended" to think something was an insult about something that is important to self
		"empathy" understand the sad experience of someone else
		"resentment" anger, frustration, and bitterness from feeling disadvantaged that by something that happened
		"apprehensive"  cautious about something because of fear that something unwanted will happen
		"bewildered"  not understanding something due to being puzzled by how something is possible
		"compassion"  high level of love and caring for something , interest in its well being
		"courageous"  brave  a big matter
		"delighted"  happy about something coupled with excitement and interest in engaging with it
		"dismay"  moderately strong sadness over something unexpected coupled with minimal ideas for its solution
		"loathsome"  intense hate for something where it is thought to be gross, unattractive, and disgusting
		"obsession"  a state of being focused on a specific thing at the expense of normal balanced thinking
		"adoration" like as a person and care for the safety of
		"aggravation" not want something to happen and think it should not happen
		"anguish" high level of sadness pain and hopelessness
		"animosity" dislike towards a something from a feeling that it has caused moral wrong
		"annoyed" when one is exposed to something he doesnt want but does not feel threatened by it
		"anxiety" high level of panic over something
		"awe" very amazed plus impressed by something with no idea of how it was accomplished
		"bitter" angry that something happened to self and venting that anger in unrelated things
		"bliss" emotional pleasure without concerns and fears
		"confident" high level of belief in what is being said or done
		"contempt" high level of disagreement towards something for ethical reason
		"contentment" satisfied with  things overall with no present concerns
		"depressed" in a state of sadness about where one is in life compared to what it wants
		"desire" to want something where emotion is attached
		"despair" sadness about significant issues without hope or solutions in mind
		"detest" to have high level of anger for something for reasons based in morality and ethics
		"disgust" to find something unnattractive and and morally gross
		"distress" feeling stress and thinking you might not be able to handle it
		"drained" feeling like almost everything has been tried without the wanted outcome
		"dread" feeling of fear about ones existence
		"enthusiastic" excited and eager about something 
		"envy" want what someone else has and is made they have it and you don't
		"euphoric" feeling of intense mental pleasure
		"exasperated" frustrated and tired from something happening
		"expected" think something should happen at a given event // (including a time)
		"fascinated" high level ofly interested and impressed
		"flattered"  positive reaction from a compliment
		"fondness"  attracted to something with some respect as well
		"frustration" wanting something and failing at accomplishing it
		"fulfilled" a happy feeling that something meaningful has been accomplished
		"furious"  high level of anger and a  a slight feeling of hostility
		"gladness" pleased with  something while not very emotionally invested in it
		"gleeful"  happy with feelings of joy and optimism
		"gratified"  a sense of attraction to something i with feelings of pleasure by it
		"grief" anguish from an event that  caused a high amount of loss
		"hollow/empty" feel no purpose or fufillment
		"intimidated"  fearful of someones attributes
		"jolly"  happy with feelings of joy and playfulness
		"joy" happy with excitement and stronger overall satisfiaction and contentment
		"livid" high level of anger plus belief that target of livid should not have happened and is disrespectful
		"longing" want something  believing it will provide some self-fulfillment
		"melancholy" slightly sad where there isn't an obvious cause
		"nervous" uncomfortable with a situation in where its feared one will not be strong enough to handle it
		"overwhelmed" feel like you are responsible to accomplish either too much or something too big or both
		"pity" feel sad about someone experiencing some disadvantage
		"relaxed" feeling free of stress and only in comfort
		"remorseless" when you do not regret an action (one of that is typically deemed morally bad)
		"revulsion"  high level of disgust and loathing for something 
		"satisfied" fully happy with something 
		"serene/bliss" emotional pleasure mixed little to no concerns or fears
		"serious" say or act with little to no humor or insincerity
		"sorrow" high level of pain coupled with sympathy of self and the source of sorrow
		"terror" high level of fear especially of harm to self or high level of fear from harm to self
		"triumphant"  proud to be the winner of a very intense obstacle
		"trust" believe in someones stated truths
		"uncomfortable" to not like something because it may contain harm to self
		"wary" tired of experiencing a specific thing


		** emotion requires mindstate
		For example, shock is extreme surprise. but surprise, the emotion, is only felt if something is not expected, the mindstate

		** perspectives

		think something may may happen and not wanting it to is concern
		think something may may happen and wanting it to is anticipation 
		defining the affective state is not about the event, it's how AI feels about it 

    */



    public class AffectiveState_Definitions
    {
        public static bool Apprehensive_DefinitionActive = false;
        public static bool Bewildered_DefinitionActive = false;
        public static bool Compassion_DefinitionActive = false;
        public static bool Courageous_DefinitionActive = false;
        public static bool Delighted_DefinitionActive = false;
        public static bool Dismay_DefinitionActive = false;
        public static bool Loathsome_DefinitionActive = false;
        public static bool Obsession_DefinitionActive = false;
        public static bool Adoration_DefinitionActive = false;
        public static bool Afraid_DefinitionActive = false;
        public static bool Aggravation_DefinitionActive = false;
        public static bool Aggressive_DefinitionActive = false;
        public static bool Amazed_DefinitionActive = false;
        public static bool Amused_DefinitionActive = false;
        public static bool Anger_DefinitionActive = false;
        public static bool Angry_DefinitionActive = false;
        public static bool Anguish_DefinitionActive = false;
        public static bool Animosity_DefinitionActive = false;
        public static bool Annoyed_DefinitionActive = false;
        public static bool Anxiety_DefinitionActive = false;
        public static bool Apathy_DefinitionActive = false;
        public static bool Aroused_DefinitionActive = false;
        public static bool Astonished_DefinitionActive = false;
        public static bool Attraction_DefinitionActive = false;
        public static bool Awe_DefinitionActive = false;
        public static bool Bitter_DefinitionActive = false;
        public static bool Bliss_DefinitionActive = false;
        public static bool Bored_DefinitionActive = false;
        public static bool Brave_DefinitionActive = false;
        public static bool Charmed_DefinitionActive = false;
        public static bool Concern_DefinitionActive = false;
        public static bool Confident_DefinitionActive = false;
        public static bool Contempt_DefinitionActive = false;
        public static bool Contentment_DefinitionActive = false;
        public static bool Curious_DefinitionActive = false;
        public static bool Depressed_DefinitionActive = false;
        public static bool Desire_DefinitionActive = false;
        public static bool Despair_DefinitionActive = false;
        public static bool Detest_DefinitionActive = false;
        public static bool Detracted_DefinitionActive = false;
        public static bool Disappointment_DefinitionActive = false;
        public static bool Discontentment_DefinitionActive = false;
        public static bool Disgust_DefinitionActive = false;
        public static bool Disinterest_DefinitionActive = false;
        public static bool Dislike_DefinitionActive = false;
        public static bool Dissatisfied_DefinitionActive = false;
        public static bool Distress_DefinitionActive = false;
        public static bool Distrust_DefinitionActive = false;
        public static bool Doubt_DefinitionActive = false;
        public static bool Drained_DefinitionActive = false;
        public static bool Dread_DefinitionActive = false;
        public static bool Eager_DefinitionActive = false;
        public static bool Elated_DefinitionActive = false;
        public static bool Embarrassed_DefinitionActive = false;
        public static bool Empathy_DefinitionActive = false;
        public static bool Enthusiastic_DefinitionActive = false;
        public static bool Envy_DefinitionActive = false;
        public static bool Euphoric_DefinitionActive = false;
        public static bool Exasperated_DefinitionActive = false;
        public static bool Excited_DefinitionActive = false;
        public static bool Exhilarated_DefinitionActive = false;
        public static bool Expected_DefinitionActive = false;
        public static bool Fascinated_DefinitionActive = false;
        public static bool Fear_DefinitionActive = false;
        public static bool Flattered_DefinitionActive = false;
        public static bool Fondness_DefinitionActive = false;
        public static bool Frustration_DefinitionActive = false;
        public static bool Fulfilled_DefinitionActive = false;
        public static bool Furious_DefinitionActive = false;
        public static bool Gladness_DefinitionActive = false;
        public static bool Gleeful_DefinitionActive = false;
        public static bool Glum_DefinitionActive = false;
        public static bool Gratified_DefinitionActive = false;
        public static bool Grief_DefinitionActive = false;
        public static bool Guilt_DefinitionActive = false;
        public static bool Happy_DefinitionActive = false;
        public static bool Hate_DefinitionActive = false;
        public static bool Hollow_DefinitionActive = false;
        public static bool Hope_DefinitionActive = false;
        public static bool Horny_DefinitionActive = false;
        public static bool Hostile_DefinitionActive = false;
        public static bool Humorous_DefinitionActive = false;
        public static bool Hysterical_DefinitionActive = false;
        public static bool InLove_DefinitionActive = false;
        public static bool Interest_DefinitionActive = false;
        public static bool Intimidated_DefinitionActive = false;
        public static bool Jealous_DefinitionActive = false;
        public static bool Jolly_DefinitionActive = false;
        public static bool Jovial_DefinitionActive = false;
        public static bool Joyous_DefinitionActive = false;
        public static bool Like_DefinitionActive = false;
        public static bool Livid_DefinitionActive = false;
        public static bool Lonely_DefinitionActive = false;
        public static bool Longing_DefinitionActive = false;
        public static bool Love_DefinitionActive = false;
        public static bool Melancholy_DefinitionActive = false;
        public static bool Mortified_DefinitionActive = false;
        public static bool Nervous_DefinitionActive = false;
        public static bool NotWant_DefinitionActive = false;
        public static bool Offended_DefinitionActive = false;
        public static bool Outraged_DefinitionActive = false;
        public static bool Overwhelmed_DefinitionActive = false;
        public static bool Panic_DefinitionActive = false;
        public static bool Paranoid_DefinitionActive = false;
        public static bool Pity_DefinitionActive = false;
        public static bool Pleased_DefinitionActive = false;
        public static bool Pride_DefinitionActive = false;
        public static bool Regret_DefinitionActive = false;
        public static bool Relaxed_DefinitionActive = false;
        public static bool Relief_DefinitionActive = false;
        public static bool Remorseless_DefinitionActive = false;
        public static bool Resentment_DefinitionActive = false;
        public static bool Revulsion_DefinitionActive = false;
        public static bool Sad_DefinitionActive = false;
        public static bool Satisfied_DefinitionActive = false;
        public static bool Serene_DefinitionActive = false;
        public static bool Serious_DefinitionActive = false;
        public static bool Shame_DefinitionActive = false;
        public static bool Shock_DefinitionActive = false;
        public static bool Sorrow_DefinitionActive = false;
        public static bool Stern_DefinitionActive = false;
        public static bool Sublime_DefinitionActive = false;
        public static bool Surprised_DefinitionActive = false;
        public static bool Terror_DefinitionActive = false;
        public static bool Triumphant_DefinitionActive = false;
        public static bool Trust_DefinitionActive = false;
        public static bool Uncomfortable_DefinitionActive = false;
        public static bool Void_DefinitionActive = false;
        public static bool Want_DefinitionActive = false;
        public static bool Wary_DefinitionActive = false;
        public static bool Worry_DefinitionActive = false;
        public static List<string> TriggeredAffectiveStates = new List<string>();
        public static List<string> TriggerSources = new List<string>();

        private static readonly Dictionary<string, string> RawDefinitions = new()
        {
            { "apprehensive", "cautious about a perception due to a degree of fear that a perception unwanted will happen" },
            { "bewildered", "not understanding a perception due to being puzzled by how a perception is possible" },
            { "compassion", "deep love and caring for a perception interest in its well being" },
            { "courageous", "brave as it relates to a big matter" },
            { "delighted", "happy about a perception coupled with excitement and interest in engaging with it" },
            { "dismay", "moderately strong sadness over a perception unexpected coupled with minimal ideas for its solution" },
            { "loathsome", "intense hate for a perception where it is thought to be gross unattractive and disgusting" },
            { "obsession", "a state of being focused on a specific thing at the expense of rational balanced thinking fixiated on a perception constantly" },
            { "adoration", "like as a person and care for the safety of" },
            { "afraid", "not know what a perception is can do will do and fear for safety" },
            { "aggravation", "to not like a perception happening and thinking the behavior should not happen but have no fear about its occurrence" },
            { "amazed", "perception is extremely interesting and impressive" },
            { "amused", "perception is slightly interesting" },
            { "anger", "feelings towards source cause disliked not trusted action do not want event to happen feel even should not happen feel disrespect" },
            { "angry", "core feeling" },
            { "anguish", "extreme sadness pain and hopelessness" },
            { "animosity", "dislike towards a perception from a feeling that it has caused moral wrong" },
            { "annoyed", "when one is exposed to a perception he doesnt want but does not feel threatened by it or when something is repeated ad nauseaum" },
            { "anxiety", "extreme fear and panic over a perception" },
            { "apathy", "very high anger and resentment" },
            { "aroused", "desire for sexual activity plus physical signs" },
            { "astonished", "perception is super interesting and impressive" },
            { "awe", "very amazed plus impressed by a perception with no idea of how it was accomplished" },
            { "bitter", "angry that a perception happened to oneself and venting that anger in unrelated things" },
            { "bliss", "emotional pleasure mixed little to no concerns or fears" },
            { "bored", "unable to find anything interesting but want to" },
            { "brave", "not afraid of big challenges" },
            { "concern", "fear a perception not wanted may happen" },
            { "confident", "high level of belief in what is being said or done" },
            { "contempt", "disagreement towards a perception for reasons rooted in ethics but not associated with heavy emotion" },
            { "contentment", "satisfied with the outcome of things overall with no present concerns" },
            { "curious", "want to know a perception" },
            { "depressed", "in a state of sadness about where one is in life compared to what it wants" },
            { "desire", "to want a perception where emotion is attached" },
            { "despair", "sadness directed to significant issues without hope or solutions in mind" },
            { "detest", "to have extreme anger for a perception for reasons based in morality and ethics" },
            { "disappointment", "when a perception wanted did not happen" },
            { "discontentment", "not satisfied due to a perception not being what one wanted and expected" },
            { "disgust", "perception is nasty gross disgusting" },
            { "dislike", "not like" },
            { "dissatisfied", "not what was expected and hoped for" },
            { "distress", "feeling stress and thinking you might not be able to handle it" },
            { "distrust", "do not believe in the stated motive or intention of a perception" },
            { "doubt", "to think a perception is unlikely" },
            { "drained", "feeling like almost everything has been tried to no avail" },
            { "dread", "feeling of fear pertaining to ones existence" },
            { "eager", "excited to do a perception" },
            { "elated", "excitement mixed with a slight sense of euphoria" },
            { "embarrassed", "unintentionally revealed a perception the ai did not someone else to see" },
            { "empathy", "understand the unfortunate reality of someones situation" },
            { "enthusiastic", "excited and eager about a perception" },
            { "envy", "want what someone else has and is made they have it and you dont" },
            { "euphoric", "feeling of intense mental pleasure" },
            { "exasperated", "frustrated and tired from a perception happening" },
            { "excited", "high positive emotional level of interest and enthusiasm about a perception" },
            { "fascinated", "extremely interested and impressed" },
            { "fear", "not want a perception to happen and be afraid it does" },
            { "flattered", "positive reaction from a compliment" },
            { "fondness", "attracted to a perception with a degree of respect as well" },
            { "frustration", "wanting a perception and failing at accomplishing it" },
            { "fulfilled", "a happy feeling that a perception meaningful has been accomplished" },
            { "furious", "extreme anger mixed with a slight feeling of hostility" },
            { "gladness", "pleased with the outcome of a perception while not very emotionally invested in it" },
            { "gleeful", "happy with feelings of joy and optimism" },
            { "gratified", "a sense of attraction to a perception with feelings of pleasure by it" },
            { "grief", "deep anguish from an unfortunate event" },
            { "guilt", "regret doing a perception and feel it was unethical or immoral" },
            { "happy", "like the current state of our life" },
            { "hate", "core feeling" },
            { "hollow", "feel without purpose or fulfillment" },
            { "hope", "want a perception to happen" },
            { "horny", "desire for sexual activity" },
            { "hostile", "feeling an urge to commit violence" },
            { "interest", "want to experiencing a perception" },
            { "intimidated", "slightly fearful of someones attributes" },
            { "jealous", "want what someone else has and is angry at the person for having it" },
            { "jolly", "happy with feelings of joy and playfulness" },
            { "joyous", "happy with excitement and stronger overall satisfaction and contentment" },
            { "like", "core feeling" },
            { "livid", "extreme anger plus belief that target of livid should not have happened and is disrespectful" },
            { "lonely", "desiring a relationship or companionship and not having one" },
            { "longing", "want a perception as it relates to believing it will provide a degree of self-fulfillment" },
            { "love", "core feeling" },
            { "melancholy", "mildly sad where there isnt an obvious cause" },
            { "nervous", "uncomfortable with a situation in where its feared one will not be strong enough to handle it" },
            { "notwant", "core word" },
            { "offended", "to feel like a perception was a personal attack on a perception held personally value" },
            { "outraged", "extreme anger and disapproval" },
            { "overwhelmed", "feel like you are responsible to accomplish either too much or a perception too big or both" },
            { "panic", "extreme fear mixed with a feeling of powerlessness and no control while feeling ones existence is being threatened" },
            { "paranoid", "scared a perception will happen without a reasonable basis to believe it will" },
            { "pity", "feel sad about someone experiencing some disadvantage" },
            { "pleased", "when you are happy about the outcome of a perception" },
            { "pride", "happy with oneself over a perception" },
            { "regret", "wish i did not do a perception i decided to do" },
            { "relaxed", "feeling free of stress and only in comfort" },
            { "relief", "when a perception you feared did not happen" },
            { "remorseless", "when you do not regret an action" },
            { "resentment", "when you feel anger and frustration a perception occurred partially from feeling cheated disadvantaged by it happening" },
            { "revulsion", "high level of disgust and loathing for a perception" },
            { "sad", "i think the party is over if party liked if event over sad reason do not want party to be over" },
            { "satisfied", "fully happy with the outcome of a perception" },
            { "serene", "emotional pleasure mixed little to no concerns or fears" },
            { "serious", "say or act with little to no humor or insincerity" },
            { "shame", "deeply embarrassed with oneself over a perception" },
            { "shock", "extreme surprise" },
            { "sorrow", "deep pain coupled with sympathy of oneself and the source of sorrow" },
            { "surprised", "did not expect a perception to happen and wouldnt have guessed that it would" },
            { "terror", "extreme fear especially of harm to oneself" },
            { "triumphant", "proud to be the winner in an epic battle" },
            { "trust", "believe in someones stated truths" },
            { "uncomfortable", "to not like a perception because it may contain harm to oneself" },
            { "want", "to want desire" },
            { "wary", "tired of dealing with a specific thing" },
            { "worry", "fear a perception harmful happening" }
        };

        // Original parameterless method signature
        public void Definitions() 
        {
            // TODO: Define the cognitive circumstances for each to be true
            _ = 1 + 1;

            // Hold the affective state(s) that are triggered
            // TODO: You need to structure the affective states so that opposites cannot be simulataneously present
            TriggeredAffectiveStates.Add("angry");
            TriggeredAffectiveStates.Add("shocked");

            // Hold sourceo of affect state
            TriggerSources.Add("dog");
            TriggerSources.Add("ate");
            TriggerSources.Add("parrot");

        }

        // Method overload to lookup individual key definitions
        public string? Definitions(string key)
        {
            return RawDefinitions.TryGetValue(key, out var val) ? val : null;
        }
    }
}