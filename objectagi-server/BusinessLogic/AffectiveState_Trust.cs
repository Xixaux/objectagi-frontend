using System.Collections.Generic;

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    // (!) Includes an eHuman being cognitive of its trust in a source of communication

    /* TODO: Basis for trust: 
    Track record / reliability: Consistently accurate or dependable over time.
    Personal familiarity: Long-standing relationship or direct firsthand experience with the source.
    Expertise / competence: Perceived knowledge, skill, or credentials in the specific topic.
    Authority / institutional backing: Official status, recognized title, or backing from an established organization.
    Logical coherence: The claim is internally consistent and makes sense against basic reasoning.
    Alignment with prior knowledge: It fits with facts or patterns the listener already knows to be true.
    Independent verification: Backed up by other sources, evidence, data, or primary documentation.
    Transparency / honesty cues: Open about methods, sources, limits, or past mistakes.
    Perceived integrity / motives: Believed to have no hidden agenda, conflict of interest, or incentive to lie.
    Benevolence / shared interest: Assumed to want what is best for the listener or share their goals.
    Confirmation bias: Tells the listener what they already believe or want to hear.
    Social proof: Others in their circle, group, or the public already trust it.
    Familiarity / mere exposure: Repeated exposure makes a source feel safe and credible over time.
    In-group identity: Shares the listener's background, values, culture, or worldview.
    Emotional resonance / tone: Delivered with confidence, calmness, empathy, or conviction that feels sincere.
    Pragmatic necessity / low stakes: Too costly or impractical to verify, or the risk of being wrong feels small.
    Accountability / skin in the game: The source faces real reputational, legal, or personal consequences for being wrong.
    Lack of alternatives: The only available source of information at that moment.
    */

    // TODO: When someone completely believes source, but completely disbelieves claim, what happens?
    // todo: AI examining times user lies, and what is lied about
    // TODO: Find full basis for trust, there may be schematics on this 

public class AffectiveState_Trust
{
    public static string TEMP3 = "Temp";
    public static List<string> TrustDescriptor = new List<string>();
    public static List<string> TrustSource = new List<string>();

    public void AS_T()
    {
        _ = 1 + 1;

        TrustDescriptor.Add("trust");

        TrustSource.Add("john");
        TrustSource.Add("is");
        TrustSource.Add("reliable");
    }
}
}