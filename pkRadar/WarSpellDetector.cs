using System.Collections.Generic;

namespace MegaRadar
{
    /// <summary>
    /// Detects hostile spells being cast at the player and identifies specific spell types
    /// </summary>
    public static class WarSpellDetector
    {
        private static Dictionary<int, string> warSpells;
        private static Dictionary<int, string> debuffSpells;
        private static bool isInitialized = false;

        public static void Initialize()
        {
            if (isInitialized) return;

            InitializeWarSpells();
            InitializeDebuffSpells();

            isInitialized = true;
        }

        private static void InitializeWarSpells()
        {
            warSpells = new Dictionary<int, string>
            {
                // Arc Spells
                { 4421, "Acid Arc" },
                { 4422, "Blade Arc" },
                { 4423, "Flame Arc" },
                { 4424, "Force Arc" },
                { 4425, "Frost Arc" },
                { 4426, "Lightning Arc" },
                { 4427, "Shock Arc" },

                // Martyr Spells
                { 4428, "Martyr's Hecatomb" },
                { 4429, "Martyr's Blight" },
                { 4430, "Martyr's Tenacity" },

                // Acid Spells
                { 4431, "Acid Blast" },
                { 4432, "Acid Streak" },
                { 4433, "Acid Stream" },
                { 4434, "Acid Volley" },

                // Blade Spells
                { 4435, "Blade Blast" },
                { 4436, "Blade Volley" },
                { 4437, "Bludgeoning Volley" },

                // Flame Spells
                { 4438, "Flame Blast" },
                { 4439, "Flame Bolt" },
                { 4440, "Flame Streak" },
                { 4441, "Flame Volley" },

                // Force Spells
                { 4442, "Force Blast" },
                { 4443, "Force Bolt" },
                { 4444, "Force Streak" },
                { 4445, "Force Volley" },

                // Frost Spells
                { 4446, "Frost Blast" },
                { 4447, "Frost Bolt" },
                { 4448, "Frost Streak" },
                { 4449, "Frost Volley" },

                // Lightning Spells
                { 4450, "Lightning Blast" },
                { 4451, "Lightning Bolt" },
                { 4452, "Lightning Streak" },
                { 4453, "Lightning Volley" },

                // Shock Spells
                { 4454, "Shock Blast" },
                { 4455, "Shock Wave" },
                { 4456, "Shock Wave Streak" },

                // Whirling Blade Spells
                { 4457, "Whirling Blade" },
                { 4458, "Whirling Blade Streak" }
            };
        }

        private static void InitializeDebuffSpells()
        {
            // Complete list of all tracked debuff spells (matches PluginCore.GetTrackedDebuffName)
            debuffSpells = new Dictionary<int, string>
            {
                // Attribute debuffs
                { 4292, "Bafflement" },
                { 4294, "Clumsiness" },
                { 4300, "Enfeeble" },
                { 4302, "Feeblemind" },
                { 4306, "Frailty" },
                { 4322, "Slowness" },
                { 4323, "Slowness" },
                { 4326, "Weakness" },

                // Vital debuffs
                { 4487, "Exhaustion" },
                { 4489, "Fester" },
                { 4491, "Mana Depletion" },

                // Defense debuffs
                { 4543, "Defenselessness" },
                { 4544, "Defenselessness" },
                { 4597, "Magic Yield" },
                { 4633, "Vulnerability" },
                { 4573, "Leaden Feet" },

                // Weapon skill debuffs
                { 4621, "Heavy Weapon Ineptitude" },
                { 4515, "Light Weapon Ineptitude" },
                { 4587, "Light Weapon Ineptitude" },
                { 4611, "Light Weapon Ineptitude" },
                { 4617, "Light Weapon Ineptitude" },
                { 4629, "Light Weapon Ineptitude" },
                { 4535, "Finesse Weapon Ineptitude" },
                { 4519, "Missile Weapon Ineptitude" },
                { 4531, "Missile Weapon Ineptitude" },
                { 4625, "Missile Weapon Ineptitude" },
                { 5082, "Two Handed Combat Ineptitude" },

                // Magic skill debuffs
                { 4527, "Creature Enchantment Ineptitude" },
                { 4561, "Item Enchantment Ineptitude" },
                { 4579, "Life Magic Ineptitude" },
                { 4635, "War Magic Ineptitude" },
                { 5426, "Void Magic Ineptitude" },

                // Damage type vulnerabilities
                { 4475, "Blade Vulnerability" },
                { 4473, "Acid Vulnerability" },
                { 4477, "Bludgeoning Vulnerability" },
                { 4479, "Cold Vulnerability" },
                { 4481, "Fire Vulnerability" },
                { 4483, "Lightning Vulnerability" },
                { 4485, "Piercing Vulnerability" },
                { 4312, "Imperil" },

                // Skill ineptitudes
                { 4503, "Alchemy Ineptitude" },
                { 4523, "Cooking Ineptitude" },
                { 4545, "Faithlessness" },
                { 4549, "Fletching Ineptitude" },
                { 4553, "Healing Ineptitude" },
                { 4569, "Jumping Ineptitude" },
                { 4575, "Leadership Ineptitude" },
                { 4583, "Lockpick Ineptitude" },
                { 4542, "Deception Mastery" },
                { 4539, "Deception Ineptitude" },

                // Tinkering ignorances
                { 4513, "Armor Tinkering Ignorance" },
                { 4567, "Item Tinkering Ignorance" },
                { 4593, "Magic Item Tinkering Ignorance" },
                { 4641, "Weapon Tinkering Ignorance" },

                // Assess debuffs
                { 4605, "Monster Unfamiliarity" },
                { 4609, "Person Unfamiliarity" },

                // Arcane debuff
                { 4507, "Arcane Benightedness" },

                // Mana Conversion
                { 4599, "Mana Conversion Ineptitude" },

                // Item debuffs
                { 4392, "Acid Lure" },
                { 4394, "Blade Lure" },
                { 4396, "Blood Loather" },
                { 4398, "Bludgeon Lure" },
                { 4399, "Brittlemail" },
                { 4402, "Flame Lure" },
                { 4404, "Frost Lure" },
                { 4406, "Hermetic Void" },
                { 4408, "Leaden Weapon" },
                { 4410, "Lightning Lure" },
                { 4411, "Lure Blade" },
                { 4413, "Piercing Lure" },
                { 4415, "Spirit Loather" },
                { 4419, "Turn Blade" },

                // Later-game skills
                { 5770, "Dirty Fighting Ineptitude" },
                { 5794, "Dual Wield Ineptitude" },
                { 5818, "Recklessness Ineptitude" },
                { 5842, "Shield Ineptitude" },
                { 5866, "Sneak Attack Ineptitude" },
                { 6136, "Summoning Ineptitude" }
            };
        }

        /// <summary>
        /// Get spell name for a given spell ID
        /// Returns null if spell is not tracked
        /// </summary>
        public static string GetSpellName(int spellId)
        {
            if (!isInitialized) Initialize();

            // Check debuffs first (higher priority)
            if (debuffSpells.ContainsKey(spellId))
            {
                return debuffSpells[spellId];
            }

            // Check war spells
            if (warSpells.ContainsKey(spellId))
            {
                return warSpells[spellId];
            }

            // Unknown spell
            return null;
        }

        /// <summary>
        /// Check if a spell is a tracked hostile spell
        /// </summary>
        public static bool IsHostileSpell(int spellId)
        {
            if (!isInitialized) Initialize();
            return debuffSpells.ContainsKey(spellId) || warSpells.ContainsKey(spellId);
        }

        /// <summary>
        /// Check if a spell is a war magic damage spell
        /// </summary>
        public static bool IsWarSpell(int spellId)
        {
            if (!isInitialized) Initialize();
            return warSpells.ContainsKey(spellId);
        }

        /// <summary>
        /// Check if a spell is a debuff spell
        /// </summary>
        public static bool IsDebuffSpell(int spellId)
        {
            if (!isInitialized) Initialize();
            return debuffSpells.ContainsKey(spellId);
        }

        /// <summary>
        /// Check if spell words are for a war spell (damage) vs debuff
        /// Returns true if war spell, false if debuff, null if unknown
        /// </summary>
        public static bool? IsWarSpellWords(string spellWords)
        {
            if (!isInitialized) Initialize();
            if (string.IsNullOrEmpty(spellWords)) return null;

            // War spell patterns (first word = Zojak, Jevak, or Tugak)
            if (spellWords.StartsWith("Zojak ") || spellWords.StartsWith("Jevak ") || spellWords.StartsWith("Tugak "))
            {
                return true; // War spell (Arc/Bolt, Volley/Streak, or Blast)
            }

            // Martyr spells (Equin + specific second word)
            if (spellWords == "Equin Zhapaj" || spellWords == "Equin Zhaloi" || spellWords == "Equin Zhavik")
            {
                return true; // Martyr war spell (though Zhapaj and Zhavik also used for debuffs)
            }

            // Debuff patterns
            if (spellWords.StartsWith("Cruath ") || spellWords.StartsWith("Feazh ") || spellWords.StartsWith("Yanoi "))
            {
                return false; // Vulnerability or vital debuff
            }

            // Attribute debuffs (Equin + other patterns)
            if (spellWords.StartsWith("Equin "))
            {
                return false; // Attribute/skill debuff (most Equin spells are debuffs)
            }

            return null; // Unknown
        }

        /// <summary>
        /// Get spell name from spell words (incantation)
        /// Returns null if spell words are not recognized
        /// Handles ambiguous spell words with combined names
        /// </summary>
        public static string GetSpellNameFromWords(string spellWords)
        {
            if (!isInitialized) Initialize();
            if (string.IsNullOrEmpty(spellWords)) return null;

            // Map spell incantations to spell names
            // Based on actual in-game spell words from CSV
            return spellWords switch
            {
                // Arc/Bolt combinations (Zojak = Arc or Bolt, ambiguous)
                "Zojak Quafeth" => "Acid Arc/Stream",
                "Zojak Quati" => "Blade Arc/Bolt",
                "Zojak Quaguz" => "Flame Arc/Bolt",
                "Zojak Quazael" => "Force Arc/Bolt",
                "Zojak Quapaj" => "Frost Arc/Bolt",
                "Zojak Quasith" => "Lightning Arc/Bolt",
                "Zojak Quareth" => "Shock Arc/Wave",

                // Volley/Streak combinations (Jevak = Volley or Streak, ambiguous)
                "Jevak Quafeth" => "Acid Volley/Streak",
                "Jevak Quati" => "Blade Volley/Streak",
                "Jevak Quareth" => "Bludgeon Volley/Streak",
                "Jevak Quaguz" => "Flame Volley/Streak",
                "Jevak Quazael" => "Force Volley/Streak",
                "Jevak Quapaj" => "Frost Volley/Streak",
                "Jevak Quasith" => "Lightning Volley/Streak",

                // Blast spells (Tugak = Blast)
                "Tugak Quafeth" => "Acid Blast",
                "Tugak Quati" => "Blade Blast/Raven's Fury",
                "Tugak Quaguz" => "Flame Blast",
                "Tugak Quazael" => "Force Blast",
                "Tugak Quapaj" => "Frost Blast",
                "Tugak Quasith" => "Lightning Blast",
                "Tugak Quareth" => "Shock Blast",

                // Vulnerability debuffs
                "Cruath Qualoi" => "Acid Vulnerability",
                "Cruath Quaguz" => "Blade Vulnerability",
                "Cruath Quareth" => "Bludgeoning Vulnerability",
                "Cruath Quavik" => "Cold Vulnerability",
                "Cruath Quatak" => "Fire Vulnerability",
                "Cruath Quafeth" => "Lightning Vulnerability",
                "Cruath Quaril" => "Piercing Vulnerability",
                "Cruath Quasith" => "Imperil",

                // Attribute debuffs
                "Equin Caril" => "Bafflement",
                "Equin Cavik" => "Clumsiness",
                "Equin Casith" => "Feeblemind",
                "Equin Careth" => "Frailty",
                "Equin Caja" => "Slowness",
                "Equin Cazael" => "Weakness",
                "Equin Zhavik" => "Enfeeble",

                // Vital debuffs
                "Feazh Zhaloi" => "Mana Drain",
                "Yanoi Zhavik" => "Exhaustion",
                "Yanoi Zhapaj" => "Fester",
                "Yanoi Zhaloi" => "Mana Depletion",

                // Defense debuffs
                "Equin Ofeth" => "Defenselessness",
                "Equin Opaj" => "Magic Yield",
                "Equin Ozael" => "Vulnerability",
                "Equin Guati" => "Leaden Feet",

                // Skill ineptitudes
                "Equin Eatak" => "Alchemy Ineptitude",
                "Equin Guafeth" => "Cooking Ineptitude",
                "Equin Guavik" => "Faithlessness",
                "Equin Guareth" => "Fletching Ineptitude",
                "Equin Guaguz" => "Healing Ineptitude",
                "Equin Guasith" => "Jumping Ineptitude",
                "Equin Guatak" => "Leadership Ineptitude",
                "Equin Guaril" => "Lockpick Ineptitude",
                "Equin Gualoi" => "Deception Ineptitude",

                // Tinkering ignorances
                "Equin Oloi" => "Armor Tinkering Ignorance",
                "Equin Guaja" => "Item Tinkering Ignorance",
                "Equin Eareth" => "Magic Item Tinkering Ignorance",
                "Equin Luja" => "Weapon Tinkering Ignorance",

                // Assess debuffs
                "Equin Guapaj" => "Monster Unfamiliarity",
                "Equin Guazael" => "Person Unfamiliarity",

                // Arcane debuff
                "Equin Eaja" => "Arcane Benightedness",

                // Magic skill debuffs
                "Equin Ealoi" => "Creature Enchantment Ineptitude",
                "Equin Eapaj" => "Item Enchantment Ineptitude",
                "Equin Eavik" => "Life Magic Ineptitude",
                "Equin Eati" => "War Magic Ineptitude",
                "Equin Eaves" => "Void Magic Ineptitude",

                // Weapon skill debuffs
                "Equin Luril" => "Heavy Weapon Ineptitude",
                "Equin Lutak" => "Light Weapon Ineptitude",
                "Equin Luzael" => "Finesse Weapon Ineptitude",
                "Equin Hatak" => "Missile Weapon Ineptitude",

                // Later-game skills
                "Equin Luvik" => "Dirty Fighting Ineptitude",
                "Equin Lureth" => "Dual Wield Ineptitude",
                "Equin Hati" => "Recklessness Ineptitude",
                "Equin Hafeth" => "Shield Ineptitude",
                "Equin Luguz" => "Sneak Attack Ineptitude",
                "Equin Eafeth" => "Summoning Ineptitude",

                // Mana Conversion
                "Equin Easith" => "Mana Conversion Ineptitude",

                // Item debuffs
                "Equin Qualoi" => "Acid Lure",
                "Equin Quaguz" => "Blade Lure",
                "Equin Aeril" => "Blood Loather",
                "Equin Quareth" => "Bludgeon Lure",
                "Equin Quasith" => "Brittlemail",
                "Equin Quatak" => "Flame Lure",
                "Equin Quavik" => "Frost Lure",
                "Malar Aevik" => "Hermetic Void",
                "Equin Aetak" => "Leaden Weapon",
                "Equin Quafeth" => "Lightning Lure",
                "Equin Aeguz" => "Lure Blade",
                "Equin Quaril" => "Piercing Lure",
                "Equin Aereth" => "Turn Blade",

                _ => null  // Unknown spell
            };
        }
    }
}
