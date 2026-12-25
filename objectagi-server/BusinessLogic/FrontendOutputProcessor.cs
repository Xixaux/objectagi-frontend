using System.Collections.Generic;
using FrontEndObjectAGI.Server.Models;

namespace FrontEndObjectAGI.Server
{
    /// <summary>
    /// =========================================================================
    /// COGNITIVE SENTENCE BUILDER
    /// =========================================================================
    /// Receives the candidates approved for communication by
    /// CognitiveOutputMediator and converts them into linguistic output.
    ///
    /// This class owns only sentence formatting, output assembly,
    /// and publication to the existing output destinations.
    ///
    /// Cognitive candidate generation remains in CognitiveResponseOutput.
    /// Communication selection remains in CognitiveOutputMediator.
    /// Linguistic expression remains here.
    /// =========================================================================
    /// </summary>
    public static class FrontendOutputProcessor
    {
        public static void BuildOutput()
        {
            if (Declarations.AI_Output == null)
                Declarations.AI_Output = new List<string>();

            Declarations.AI_Output.Clear();

            // 1. Retrieve the candidates produced by the cognitive architecture.
            var cognitiveCandidates =
                CognitiveResponseSignals.CognitiveIslandAuditor.SelectedCandidates();

            // 2. Pass candidates through the communication mediation layer.
            var communicationCandidates =
                ConversationalOutputSelection.SelectForCommunication(cognitiveCandidates);

            // 3. Construct the linguistic output from the approved candidates.
            var outputBuilder = new System.Text.StringBuilder();

            foreach (var (label, detail, template) in communicationCandidates)
            {
                // Format each item using its designated source template.
                string formattedPhrase = string.Format(template, label, detail);
                outputBuilder.Append(formattedPhrase).Append(". ");
            }

            string combinedOutput = ConversationalOutputSelection.MediateFinalOutput(
                outputBuilder.ToString().Trim());

            // 4. Publish the completed output to the existing destinations.
            Declarations.AI_Output.Add(combinedOutput);
            Declarations.AI_Output_string = combinedOutput;
            CognitiveResponseSignals.CognitiveIslandAuditor.statement_response = combinedOutput;
        }
    }
}