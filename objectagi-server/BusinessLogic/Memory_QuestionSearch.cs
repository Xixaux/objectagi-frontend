using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;

// todo: You need to verify this architectural schema checks out and apply any improvements that might need. It does seem to work to some extent, but it needs to be upscaled probably.

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class MemoryIndex_QuestionSearch
    {
        private const string FallbackColumn = "CATCHALLUnknown";

        private static readonly Dictionary<string, string> ExplicitWordColumnMap =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["where"] = "LocationDescriptor",
                ["is"] = "IsDescriptor",
                ["in"] = "InDescriptor",
                ["the"] = "TheDescriptor"
            };

        private static readonly HashSet<string> AllowedMemoryIndexColumns =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "WouldDescriptor", "CouldDescriptor", "ShouldDescriptor", "IDescriptor",
                "TheDescriptor", "HasDescriptor", "IsDescriptor", "HaveDescriptor",
                "JustDescriptor", "OfDescriptor", "FromDescriptor", "AtDescriptor",
                "ByDescriptor", "WhatDescriptor", "InDescriptor", "WithDescriptor",
                "WhenDescriptor", "WhereDescriptor", "HowDescriptor", "WhoDescriptor",
                "YouDescriptor", "YourDescriptor", "WeDescriptor", "OurDescriptor",
                "MeDescriptor", "HeDescriptor", "SheDescriptor", "TheirDescriptor",
                "TheyDescriptor", "ThemDescriptor", "ThanDescriptor", "ItDescriptor",
                "WasDescriptor", "NothingDescriptor", "NotDescriptor", "EverythingDescriptor",
                "SomethingDescriptor", "AnythingDescriptor", "SomeDescriptor", "NoneDescriptor",
                "AllDescriptor", "WhichDescriptor", "EitherDescriptor", "NeitherDescriptor",
                "ThereDescriptor", "OrDescriptor", "ThisDescriptor", "ThatDescriptor",
                "DidDescriptor", "WillDescriptor", "DoDescriptor", "DoneDescriptor",
                "AmDescriptor", "CanDescriptor", "BeDescriptor", "IfDescriptor",
                "ElseDescriptor", "ThenDescriptor", "WhyDescriptor", "OtherwiseDescriptor",
                "ThoughDescriptor", "AlthoughDescriptor", "ThereforeDescriptor", "ButDescriptor",
                "SoDescriptor", "BecauseDescriptor", "ADescriptor", "AnDescriptor",
                "AreDescriptor", "ToDescriptor", "ThoseDescriptor", "UsDescriptor",
                "DoesDescriptor", "AndDescriptor", "EveryDescriptor", "OnlyDescriptor",
                "AnyDescriptor", "HereDescriptor", "TheseDescriptor", "BecomeDescriptor",
                "AboutDescriptor", "AlsoDescriptor", "AsDescriptor", "BackDescriptor",
                "ComeDescriptor", "EvenDescriptor", "ForDescriptor", "GetDescriptor",
                "GiveDescriptor", "IntoDescriptor", "ItsDescriptor", "LikeDescriptor",
                "MakeDescriptor", "OnDescriptor", "OneDescriptor", "OtherDescriptor",
                "OutDescriptor", "OverDescriptor", "UnderDescriptor", "WayDescriptor",
                "UseDescriptor", "AccessDescriptor", "AccuracyDescriptor", "ActionCause",
                "ActionEffect", "ActionMethod", "ActionPurpose", "ActionDescriptor",
                "ActiveStatus", "AgeDescriptor", "AngleDescriptor", "AreaPositionDescriptor",
                "ArrivalDescriptor", "ArrivalPointDescriptor", "EnvironmentDescriptor",
                "BirtherStatus", "TrueFalseDescriptor", "CATCHALLUnknown", "CalculationOperation",
                "UniversalLawDescriptor", "AlphabetSymbol", "PowerDescriptor", "ColorDescriptor",
                "ComparisonDescriptor", "ComplexityDescriptor", "ComplianceDescriptor",
                "ContainmentDescriptor", "CreationDescriptor", "CreatorTitle", "ControlDescriptor",
                "DesignationDescriptor", "Dimension", "DirectEntryCommand", "DirectionDescriptor",
                "DistanceDescriptor", "DragDescriptor", "Duration", "EqualityDescriptor",
                "EventDescriptor", "ExistentialStatus", "ForceDescriptor", "FunctionDescriptor",
                "PurposeDescriptor", "SpeciesDescriptor", "GenderDescriptor",
                "FamilyRelationshipDescriptor", "GeneralIdentityDescriptor", "TextDescriptor",
                "HeightDescriptor", "IdentityDescriptor", "InPosessionOf",
                "InclusionStatusDescriptor", "IncrementDescriptor", "IntelligenceDescriptor",
                "CognitiveDescriptor", "EmotionDescriptor", "LengthDescriptor",
                "LocationDescriptor", "MathValue", "MaturityDescriptor", "MeasurementAction",
                "MeasurementScale", "MetaCreator", "MetaphysicalDescriptor", "MoralDescriptor",
                "MortalityStatus", "MotionDescriptor", "MotionMeasurement", "MovementDescriptor",
                "MovementRelativityDescriptor", "FunctionalityDescriptor", "WorthValueDescriptor",
                "ObjectFamily", "ObjectArrangementAction", "ObjectEntryStatus",
                "ObjectModificationDescriptor", "ObjectName", "InformationRequestDescriptor",
                "ObjectRetrievalDescriptor", "ObjectSensationDescriptor", "OccurenceDescriptor",
                "OrderDescriptor", "ConnectivityDescriptor", "HierarchyDescriptor",
                "PersonReferenceDescriptor", "PermissionConsentDescriptor",
                "EventMarkerDescriptor", "PhysicalStatus", "PhysicalObjectInteractionDescriptor",
                "PhysicalSensationDescriptor", "PolarPositionDescriptor", "PortionDescriptor",
                "PossibilityDescriptor", "PossibleActions", "PotentialityDescriptor",
                "PresenceDescriptor", "SymbolItem", "ProbabilityDescriptor",
                "ProgressionDescriptor", "Propulsion", "QuantityDescriptor", "Radius",
                "RealityDescriptor", "AffirmationDescriptor", "RelativePosition",
                "ReplicateDescriptor", "RequirementDescriptor", "RotationDescriptor",
                "ScaleDescriptor", "SelectionDescriptor", "SequenceDescriptor", "ShapeDescriptor",
                "SimiliaryDescriptor", "SizeDescriptor", "StartDescriptor", "EndDescriptor",
                "SortDescriptor", "NumberDescriptor", "SensoryDescriptor", "MethodDescriptor",
                "SpeedDescriptor", "ReasonDescriptor", "StructuralDescriptor", "TimeDescriptor",
                "TimeFrequencyDescriptor", "TimeTense", "BelongsToCategory", "WeightDescriptor",
                "WidthDescriptor", "NounObject", "ActionObject", "DescriptionObject"
            };

        public static List<string> NounObjects { get; set; } = new List<string> { "cat", "dog" }; // TEMP
        public static List<string> GeneralCountryLocations { get; set; } = new List<string> { "Mexico", "Canada", "United States", "Japan", "Germany", "Brazil", "Australia", "France", "Italy", "Spain" }; // TEMP

        public static string QuestionLookupSQLCommand { get; set; } = string.Empty;
        public static string QuestionLookupResult { get; set; } = string.Empty;

        public void QuestionLookup()
        {
            QuestionLookupSQLCommand = string.Empty;
            QuestionLookupResult = string.Empty;

            if (!Declarations.query_is_question)
                return;

            if (Declarations.runtime_user_query == null || Declarations.runtime_user_query.Count == 0)
            {
                QuestionLookupResult = "(No tokens in runtime_user_query)";
                return;
            }

            string firstWord = Declarations.runtime_user_query[0].Trim();
            string selectColumn = ResolveAllowedColumn(GetDescriptorColumn(firstWord));

            var conditions = new List<string>();
            var parameters = new List<NpgsqlParameter>();
            int paramIndex = 0;

            for (int i = 1; i < Declarations.runtime_user_query.Count; i++)
            {
                string token = Declarations.runtime_user_query[i];
                if (string.IsNullOrWhiteSpace(token)) continue;

                string trimmedToken = token.Trim();
                string columnName;
                string valueToBind = trimmedToken;

                string matchedNoun = NounObjects.FirstOrDefault(
                    n => trimmedToken.Contains(n, StringComparison.OrdinalIgnoreCase));

                if (matchedNoun != null)
                {
                    valueToBind = matchedNoun;
                    columnName = "NounObject";
                }
                else
                {
                    columnName = GetDescriptorColumn(trimmedToken);
                }

                columnName = ResolveAllowedColumn(columnName);

                string paramName = $"@p{paramIndex++}";
                conditions.Add($"\"{columnName}\" = {paramName}");
                parameters.Add(new NpgsqlParameter(paramName, valueToBind));
            }

            string sql = $"SELECT \"{selectColumn}\" FROM engine.\"MemoryIndex\"";

            if (conditions.Count > 0)
            {
                sql += " WHERE " + string.Join(" AND ", conditions);
            }

            QuestionLookupSQLCommand = sql;

            try
            {
                string connectionString = "Host=localhost;Port=5432;Database=object_agi_local;Username=postgres;Password=Gessingg1#;";

                using var connection = new NpgsqlConnection(connectionString);
                connection.Open();

                using var command = new NpgsqlCommand(sql, connection);
                foreach (var param in parameters)
                {
                    command.Parameters.Add(param);
                }

                var dbResult = command.ExecuteScalar();
                QuestionLookupResult = (dbResult != null && dbResult != DBNull.Value)
                    ? dbResult.ToString()
                    : "(No match found)";
            }
            catch (Exception ex)
            {
                QuestionLookupResult = $"(Error executing query: {ex.Message})";
            }

            Console.WriteLine($"[DEBUG] Final SQL: {sql}");
            Console.WriteLine($"[DEBUG] Result: {QuestionLookupResult}");
        }

        private string GetDescriptorColumn(string word)
        {
            if (string.IsNullOrWhiteSpace(word))
                return FallbackColumn;

            string trimmed = word.Trim();

            if (ExplicitWordColumnMap.TryGetValue(trimmed, out string mappedColumn))
                return mappedColumn;

            return FallbackColumn;
        }

        private string ResolveAllowedColumn(string candidateColumn)
        {
            if (!string.IsNullOrWhiteSpace(candidateColumn) &&
                AllowedMemoryIndexColumns.Contains(candidateColumn))
            {
                return AllowedMemoryIndexColumns.First(
                    col => string.Equals(col, candidateColumn, StringComparison.OrdinalIgnoreCase));
            }

            return FallbackColumn;
        }
    }
}