using System;
using System.Collections.Generic;
using System.Linq;

// (!) TODO: You need to pull from whatever file logs individual physical actions as well as mental cognitive actions to some degree, as well as the natural passing of incremental time in the global increment. These are then docked against the energy levels. So the next step would be to find the function that handles that.

namespace FrontEndObjectAGI.Server.BusinessLogic
{
    public class EnergySystem
    {
        public static List<string> EnergySource = new List<string>();

        public static Dictionary<string, int> energy_descriptors = new Dictionary<string, int>
        {
            // Low Energy / Depleted
            { "lifeless", 10 },
            { "exhausted", 20 },
            { "depleted", 30 },
            { "fatigued", 40 },
            { "tired", 50 },
            { "drained", 60 },
            { "lethargic", 70 },
            { "weary", 80 },
            { "sluggish", 90 },
            { "worn out", 100 },
            { "burnt out", 110 },
            { "spent", 120 },
            { "beat", 130 },
            { "drowsy", 140 },
            { "wiped out", 150 },
            { "fading", 160 },
            { "heavy", 170 },
            { "listless", 180 },
            { "dull", 190 },
            { "dazed", 200 },
            { "groggy", 210 },
            { "knackered", 220 },
            { "frazzled", 230 },
            { "washed out", 240 },

            // Moderate / Balanced / Neutral
            { "awake", 250 },
            { "calm", 260 },
            { "steady", 270 },
            { "balanced", 280 },
            { "stable", 290 },
            { "neutral", 300 },
            { "composed", 310 },
            { "relaxed", 320 },
            { "functional", 330 },
            { "present", 340 },

            // High Energy / Activated / Vibrant
            { "energetic", 350 },
            { "hyper", 360 },
            { "wired", 370 },
            { "energized", 380 },
            { "vibrant", 390 },
            { "active", 400 },
            { "lively", 410 },
            { "ecstatic", 420 },
            { "frantic", 430 },
            { "stoked", 440 },
            { "buzzing", 450 },
            { "alert", 460 },
            { "refreshed", 470 },
            { "vigorous", 480 },
            { "dynamic", 490 },
            { "peppy", 500 },
            { "zippy", 510 },
            { "rested", 520 },
            { "amped", 530 },
            { "exhilarated", 540 }
        };

        // Declared int for energy usage and public static string for the result descriptor
        public int EnergyUsage;
        public static string ActiveEnergyDescriptor;

        public void AddEnergySource()
        {
            EnergySource.Add("sugar");
        }

        public void VirtualEnergy()
        {
            AddEnergySource();

            // Assign the value of 310 to EnergyUsage
            EnergyUsage = 310;

            // Find the closest descriptor based on the intensity value
            FindClosestEnergyDescriptor();
        }

        private void FindClosestEnergyDescriptor()
        {
            if (energy_descriptors == null || energy_descriptors.Count == 0) return;

            // Finds the key whose integer value is closest to EnergyUsage (310)
            var closestMatch = energy_descriptors
                .OrderBy(kvp => Math.Abs(kvp.Value - EnergyUsage))
                .First();

            // Assigns it to ActiveEnergyDescriptor (which will resolve to "composed" for 310)
            ActiveEnergyDescriptor = closestMatch.Key;
        }
    }
}