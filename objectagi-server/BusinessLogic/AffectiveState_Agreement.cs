namespace FrontEndObjectAGI.Server.BusinessLogic
{

    /*
     * # Taxonomy of Agreement Drivers

A foundational framework categorizing the mechanisms that lead a person to agree with a claim, premise, or proposal.

---

## 1. Epistemic & Logical Drivers *(Truth-Seeking)*
> The person agrees because the claim clears an internal bar for accuracy, proof, or probability.

* **Deductive / Mathematical Proof:** It follows strict rules of logic or math (e.g., $2+2=4$, a valid syllogism).
* **Empirical Evidence / Observation:** They can directly measure, verify, or witness the data supporting it.
* **Inductive / Probabilistic Likelihood:** It isn't 100% proven, but based on historical patterns or odds, it seems like the most probable outcome.
* **Explanatory Power (Simplicity):** It resolves a contradiction or makes sense of several previously disconnected facts (Occam’s Razor / "it clicks").
* **Internal Consistency:** It doesn't contradict other premises they already accept as foundational.

---

## 2. Experiential & Heuristic Drivers *(Pattern-Matching)*
> The person agrees because the claim matches their lived reality or mental shortcuts.

* **Direct Personal Experience:** They lived through it themselves, so it feels immediately undeniable.
* **Vicarious Experience:** It happened to someone they know well and trust.
* **Availability Heuristic:** It’s easy to recall a vivid example of it right now, making it feel more true or common than it might be.
* **Intuition / "Gut Feel":** Subconscious pattern recognition flags it as familiar or right before they can consciously articulate why.
* **Analogical Fit:** It maps neatly onto another system or situation they already understand well.

---

## 3. Psychological & Identity Drivers *(Internal Coherence)*
> The person agrees because the claim protects, validates, or aligns with their internal model of themselves and the world.

* **Confirmation Bias:** It reinforces a pre-existing belief, making it frictionless to accept.
* **Identity & Values Alignment:** Agreeing signals (to themselves) the kind of person they are (e.g., "rational," "compassionate," "independent").
* **Emotional Resonance:** It gives words to a feeling, frustration, or hope they already had.
* **Cognitive Ease / Processing Fluency:** It’s phrased cleanly, simply, or repetitively, and the brain naturally conflates "easy to process" with "true."
* **Motivated Reasoning:** They *want* it to be true because it benefits their goals, relieves anxiety, or justifies a past decision (sunk cost).

---

## 4. Social & Relational Drivers *(Group Dynamics)*
> The person agrees because agreement carries social currency, safety, or belonging.

* **Social Proof / Popular Opinion:** "Everyone else seems to think so, so I probably should too."
* **Authority & Credibility:** It comes from an expert, leader, or institution they respect—often bypassing the need to verify the claim independently.
* **In-Group Conformity / Tribalism:** Agreeing keeps them aligned with their friends, family, team, or subculture.
* **Likability / Halo Effect:** They like, admire, or find the speaker charismatic, so they extend the benefit of the doubt to the speaker's claim.
* **Reciprocity:** The other person agreed with or helped them earlier, so they feel subtly obligated to return the favor.

---

## 5. Strategic & Pragmatic Drivers *(Utility & Incentives)*
> The person agrees not necessarily because they think it's *true*, but because agreeing is *useful*.

* **Conflict Avoidance / De-escalation:** It’s easier to agree than to argue, especially when the stakes are low ("picking your battles").
* **Time / Energy Conservation:** They’re tired, distracted, or don't care enough to spend the cognitive budget disputing it.
* **Self-Interest / Reward:** Agreeing gets them something they want (a deal, a promotion, approval, access, peace).
* **Tactical / Temporary Alignment ("Yes, and..."):** Agreeing on a shared baseline to keep a negotiation, brainstorm, or collaboration moving forward.
* **Coercion / Power Asymmetry:** Disagreeing carries a real penalty (boss, authority figure, hostile environment), so agreement is compliance/self-preservation.

---

## 6. Structural & Linguistic Drivers *(Presentation)*
> The person agrees because of *how* the claim is framed, independent of its actual content.

* **Precision & Specificity:** Detailed, concrete claims often sound more credible than vague ones.
* **False Dichotomy / Framing:** The options are narrowed so that agreeing feels like the only reasonable lane left.
* **Nuance / Hedging:** A slightly softened claim ("often" instead of "always") lowers the defense threshold and makes it much easier to nod along to.
* **Rhetorical Fluency:** Confidence, cadence, or a clever metaphor creates a sense of certainty that masks weak premises.

---

## High-Level Classification

| Category Group | Core Mechanism | Underlying Driver |
| :--- | :--- | :--- |
| **1–3** | **Conviction** | They actually believe the claim. |
| **4–5** | **Compliance / Alignment** | They are signaling agreement for a reason outside the claim's truth. |
| **6** | **Framing** | Acts as a multiplier on both Conviction and Compliance. |

    */
    public class AffectiveState_Agreement
    {
        // TODO: This has to be changed to recognize when a statement to agree on is made 
        // TODO: Add basis/rationale tracking for why agreement occurs
        // TODO: Integrate with DB

        public static List<string> AgreementFocalPointObjects = new List<string>();
        public static List<string> InvokedAgreementObjects = new List<string>();

        // Combined, space-separated property for focal point objects
        public static string CombinedAgreementText =>
            (AgreementFocalPointObjects != null && AgreementFocalPointObjects.Count > 0)
                ? string.Join(" ", AgreementFocalPointObjects)
                : string.Empty;

        // Combined, space-separated property for invoked objects
        public static string CombinedInvokedText =>
            (InvokedAgreementObjects != null && InvokedAgreementObjects.Count > 0)
                ? string.Join(" ", InvokedAgreementObjects)
                : string.Empty;

        public void AS_A()
        {
            _ = 1 + 1;

            AgreementFocalPointObjects.Clear();
            AgreementFocalPointObjects.Add("the");
            AgreementFocalPointObjects.Add("sunshine");
            AgreementFocalPointObjects.Add("lasted");
            AgreementFocalPointObjects.Add("longer");
            AgreementFocalPointObjects.Add("than");
            AgreementFocalPointObjects.Add("expected");

            InvokedAgreementObjects.Clear();
            InvokedAgreementObjects.Add("sunshine");
        }
    }
}