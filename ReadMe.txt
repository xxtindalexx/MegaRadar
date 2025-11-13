===============================================================================
                            MegaRadar Plugin
                     Comprehensive Feature Documentation
===============================================================================

TABLE OF CONTENTS
-----------------
1. Overview
2. Core Features
3. Detection Systems
4. User Interface Components
5. Chat Commands
6. Configuration Options
7. Sound Alerts
8. Data Logging
9. Tips & Best Practices
10. Troubleshooting


===============================================================================
1. OVERVIEW
===============================================================================

MegaRadar is a comprehensive Asheron's Call plugin designed to enhance
PvP awareness, player tracking, and defensive capabilities. It provides
real-time detection of threats, customizable alerts, automated logging,
and a rich set of tools for managing friends, enemies, and combat situations.


===============================================================================
2. CORE FEATURES
===============================================================================

PK DETECTION & TRACKING
-----------------------
- Automatic detection of player killers in range
- Customizable detection radius
- Portal space detection with auto-logout capability
- Friend/enemy list management with persistent storage
- Override/trust system for remote logout by trusted players

DEATH TIMER SYSTEM
------------------
- Visual countdown timer when players die
- Customizable timer duration (default: 5 minutes)
- D3D text display above player's head showing time remaining
- Adapts to different server configurations
- Automatic timer removal when player can safely return

PK TAG NOTIFICATION
-------------------
- Tracks offensive and defensive PK tag status
- 20-second countdown timer for both offensive and defensive tags
- Purple color-coded chat messages for clear visibility
- D3D text display above player's head: "[PlayerName] can recall in Xs!"
- Automatic timer reset when re-tagged
- 5-second warning before tag expires

PORTAL/RECALL TRACKING
----------------------
- Tracks when players disappear via portal or recall spells
- Announces player disappearance destination with location name
- Supports 6 recall spell types:
  * Shurov Thiloi (primary recall - lifestone)
  * Shurov Thiril (secondary recall - house/apartment)
  * Shurov Thiguz (lifestone recall)
  * Shurov Thipaj (portal recall)
  * Shurov Sith (quest recalls)
  * Shurov Thizael (quest recalls)
- Configurable announcement channels:
  * Announce to /t (yourself)
  * Announce to /a (allegiance)
  * Announce to /f (fellowship)
- Location name resolution with intelligent priority system

INTELLIGENT LOCATION SYSTEM
---------------------------
- Smart location name resolution for all coordinate-based announcements
- Priority-based lookup system:
  1. Landblock-based dungeon identification (for underground locations)
  2. Recall Islands within 5.0 clicks (Mount Lethe, Aphus Lassel, Singularity Caul, etc.)
  3. Towns within 2.0 clicks (Holtburg, Yaraq, Cragstone, etc.)
  4. Closest Portal location (dungeon entrances)
  5. Fallback to comprehensive location database
- Comprehensive data files:
  * dungeons_new.txt: 959 dungeon landblock mappings
  * recall_locations.txt: 19 high-priority recall destinations
  * towns.txt: 54 major towns
  * portals.txt: 1,437 portal locations
  * locationsdb.txt: 3,794 general locations (fallback)
- Prevents incorrect location announcements (e.g., won't announce dungeon when in town)
- Dungeon names shown without coordinates (coordinates meaningless underground)

VITAE LOGOUT DETECTION
----------------------
- Automatic logout when vitae reaches configurable threshold (default: 15%)
- Window title updates on vitae logout showing percentage and timestamp
- Configurable vitae threshold in Advanced page

MELEE WEAPON TRACKING
---------------------
- Real-time detection of players' off-hand weapons
- Automatic tracking of melee weapons equipped in secondary weapon slot
- Player-only filtering (excludes NPCs, mobs, and "Unknown" wielders)
- Quick-cast spell buttons for weapon enchantments
- Live coordinate and distance tracking
- One-click removal of entries


===============================================================================
3. DETECTION SYSTEMS
===============================================================================

WAR SPELL DETECTION
-------------------
- Alerts when hostile spells are cast at you
- Supports 75+ debuff spells for comprehensive hostile magic detection
- D3D text warning appears above YOUR head: "Incoming Attack from [PlayerName]"
- Tracks players targeting you with offensive magic
- Optional sound alerts (PewPew sound)
- Heuristic tracking of spell patterns and animation-based detection
- Automatic cleanup of old targeting data (60-second window)

TUGAK DETECTION
---------------
- Alerts when players use the Curse of Ravens Fury spell
- Visual and audio warnings
- Optional sound alerts

DEBUFF TRACKING & LOGGING
-------------------------
- Real-time monitoring of debuffs on targets and yourself
- 75+ different debuff spells tracked including:
  * Elemental vulnerabilities (Acid, Blade, Bludgeon, Cold, Fire, Lightning, Pierce)
  * Attribute debuffs (Strength, Endurance, Coordination, Quickness, Focus, Willpower)
  * Status effects (Imperil, Defenselessness, Vulnerability, Slowness, Frailty, Weakness)
  * Skill debuffs (All weapon skills, magic schools, crafting skills, and more)
  * Item debuffs (Brittlemail, Lure spells, Turn Blade, Blood Loather, etc.)
- Visual icon display in Mini Hud with countdown timers
- Optional logging to file: C:\Games\MegaRadar_debuffs.txt
- Automatic 1-day log cleanup (removes entries older than 24 hours)
- Timestamp format: [YYYY-MM-DD HH:MM:SS] for easy parsing
- Logs debuffs cast on you, your equipped items, and targeted players


===============================================================================
4. USER INTERFACE COMPONENTS
===============================================================================

MAIN WINDOW
-----------
- PvP Tab: Player killer detection and friend/enemy management
- PvE Tab: Environment and creature tracking
- Melee Tab: Off-hand weapon tracking and enchantment casting
- Config Tab: Advanced settings and feature toggles

ADVANCED PAGE
-------------
Detection Features:
  - Enable War Spell Detection (75+ hostile spells)
  - Enable Debuff Logging (auto-cleanup after 1 day)
  - Log on Vitae (configurable threshold)
  - Log on Tier 3+ Rare
  - Enable Tugak Detection
  - Enable PK Tag Notification

Portal/Recall Tracking:
  - Track Player Portals/Recalls (master toggle)
  - Announce to /t (yourself)
  - Announce to /a (allegiance)
  - Announce to /f (fellowship)

Sound Alert Options:
  - Tugak Alert Sound
  - Target Locked Sound
  - War Detect Sound

Configuration:
  - Yield Spell ID text box
  - Death Timer (minutes) text box

MINI HUD
--------
- 27 spell-casting buttons with debuff icons
- One-click spell casting on current target
- Visual debuff status indicators
- Countdown timers for active debuffs
- Scalable and resizable interface
- Includes Harm spell button (Button 27)

Spell Buttons Include:
  Row 1: Strength Debuff, Endurance debuff, Coordination debuff, Quickness debuff, Focus debuff, Willpower debuff 
  Row 2: Health drain, Stamina drain, Mana drain, Exhaustion, Fester, Sprint debuff
  Row 3: MagicD debuff, MeleeD debuff, MissileD debuff, Creature debuff, Life debuff, War debuff
  Row 4: Acid vuln, Blade vuln, Bludge vuln, Fire vuln, Frost vuln, Imperil
  Row 5: Light vuln, Pierce vuln, Harm

MELEE PAGE
----------
- Tracks all players' off-hand (secondary) weapons in real-time
- Displays: Wielder name, Weapon name, Coordinates, Distance
- Quick-cast enchantment buttons:
  * BL (Blood Loather): Spell ID 4396 - Casts on weapon
  * LB (Lure Blade): Spell ID 4411 - Casts on weapon
- One-click delete button to remove entries
- Automatic updates when players swap weapons
- Auto-removal when weapons are dropped or picked up by NPCs
- Headers and rows align with proper spacing
- Resizable interface with dynamic column widths

TARGET HUD
----------
- Real-time target information display
- Health, mana, and stamina bars
- Distance and landblock information
- Combat mode indicator
- Toggle on/off with /hud on or /hud off


===============================================================================
5. CHAT COMMANDS
===============================================================================

CORE COMMANDS
-------------
/MegaRadar Help          - Display help menu
/MegaRadar Commands      - Display help menu (alternative)
/MegaRadar Refresh       - Refresh currently detected list items
/MegaRadar Rescan        - Rescan all world objects
/MegaRadar Reload        - Reload defined lists and rescan world objects
/MegaRadar Dump          - Dump selected object info to chat and XML file

PK LIST MANAGEMENT
------------------
/addpk <name>          - Add player to PK logout list
/pkadd <name>          - Add player to PK logout list (alternative)
/removepk <ID>         - Remove player from PK list (get ID from /pklist)
/pkremove <ID>         - Remove player from PK list (alternative)
/pklist                - Display current PK list with IDs
/clearpks              - Clear entire PK list

FRIEND LIST MANAGEMENT
----------------------
/addfriend <name>      - Add player to friends list
/friendadd <name>      - Add player to friends list (alternative)
/removefriend <ID>     - Remove player from friends list (get ID from /friendlist)
/friendremove <ID>     - Remove player from friends list (alternative)
/friendlist            - Display current friends list with IDs
/clearfriends          - Clear entire friends list

LOGGING & DETECTION
-------------------
/pklog on              - Enable PK range logging
/pklog off             - Disable PK range logging
/relogging on          - Enable portal space PK logging
/relogging off         - Disable portal space PK logging
/setrange <distance>   - Set PK logout detection range
/stop                  - Stay logged in (disable auto-logout)

OVERRIDE/TRUST SYSTEM
---------------------
/override add <name>   - Add trusted player for remote logout (supports multi-word names)
/override remove <name> - Remove trusted player from list
/override list         - Display all trusted players

Note: Trusted players can remotely force you to log out via tells.
      Multi-word names like "Soul Ravener" are fully supported.

UTILITY COMMANDS
----------------
/coords                - Announce your current coordinates with location
/hud on                - Enable Target HUD visibility
/hud off               - Disable Target HUD visibility


===============================================================================
6. CONFIGURATION OPTIONS
===============================================================================

PERSISTENT SETTINGS
-------------------
All settings are automatically saved per character and server:
- Window positions and sizes
- Detection feature toggles
- Sound alert preferences
- Friend and enemy lists
- Override/trust list
- Detection ranges
- Death timer duration
- Yield spell ID

UI CHECKBOXES
-------------
- Use Pointer: Show directional pointer to targets
- Use Markers: Show target markers on radar
- Use Alerts: Enable alert notifications
- Use PK Alerts: Enable PK-specific alerts
- Use Debuff Icons: Show debuff status icons
- Use Target HUD: Display target information HUD
- Enable Auto-Lock: Automatically lock onto detected targets
- Enable War Spell Detection: Alert on hostile spell casts
- Enable Debuff Logging: Log debuffs to file
- Enable Tugak Detection: Alert on high-level player approach
- Enable PK Tag Notification: Show PK tag countdown timers
- Tugak Alert Sound: Play sound on Tugak detection
- Target Locked Sound: Play sound when target is locked
- War Detect Sound: Play sound on war spell detection

ADVANCED SETTINGS
-----------------
- Yield Spell ID: Custom spell ID for yield functionality
- Death Timer (minutes): Customize death timer duration (default: 5)
- PK Logout Range: Distance threshold for PK detection
- Relog Interval: Time between automatic relog attempts
- Vitae Logout Threshold: Percentage of vitae to trigger auto-logout (default: 15%)


===============================================================================
7. SOUND ALERTS
===============================================================================

AVAILABLE SOUNDS
----------------
- Tugak Alert: Plays when high-level player detected
- Target Locked: Plays when auto-lock engages on target
- War Detect: "PewPew" sound when hostile spell detected

CONFIGURATION
-------------
Each sound can be independently enabled/disabled in the Advanced page.
All sound settings are persistent across sessions.


===============================================================================
8. DATA LOGGING
===============================================================================

DEBUFF LOG
----------
Location: C:\Games\MegaRadar_debuffs.txt
Contents: All detected debuffs with timestamps and detailed information
Format: [YYYY-MM-DD HH:MM:SS] SpellName cast on target by caster
Tracked: 75+ debuff spells including vulnerabilities, attribute debuffs, and skill ineptitudes
Auto-Cleanup: Automatically removes entries older than 1 day
Enable: Check "Enable Debuff Logging" on Advanced page

Examples:
  [2025-11-11 18:33:04] Alchemy Ineptitude cast on you by +PlayerName
  [2025-11-11 18:35:36] Brittlemail cast on your Kite Shield by +PlayerName
  [2025-11-11 18:36:50] Cold Vulnerability cast on you by +PlayerName

OBJECT DUMP
-----------
Command: /MegaRadar Dump (with object selected)
Output: Chat window and XML file with complete object properties
Use: Debugging and detailed object inspection

AUTO-LOGOUT LOG
----------------
Tracks all PK-triggered logout events
Stores timestamp, player name, and reason
Helps analyze threat patterns


===============================================================================
9. TIPS & BEST PRACTICES
===============================================================================

OPTIMAL SETTINGS
----------------
1. Set PK logout range based on your reaction time and connection latency
   Recommended: 15-25 range for most situations

2. Use the Override system only with players you trust completely
   They can remotely force you to log out

3. Enable War Spell Detection for maximum PvP awareness
   Provides early warning of incoming attacks (Most of the time)

4. Customize Death Timer to match your server's respawn mechanics
   Some servers use 3, 5, or 10-minute death timers

5. Use Friend List to prevent false positives
   Friends won't trigger PK detection alerts

MINI HUD USAGE
--------------
1. Position the Mini Hud near your spell bars for quick access
2. Use spell buttons for instant debuff application
3. Watch countdown timers to avoid spell resist/fizzle
4. Button 27 (Harm) is useful for quick damage on target

PK TAG MANAGEMENT
-----------------
1. Purple chat messages indicate both offensive and defensive tags
2. Watch for "can recall in 5 seconds" warning
3. D3D text appears above your head for situational awareness
4. Tag timer automatically resets if you re-engage in PvP

COMBAT OPTIMIZATION
-------------------
1. Use /coords to share your location with allies quickly
2. Combine War Detect with sound alerts for instant notification
3. Monitor Target HUD for real-time enemy status
4. Use Auto-Lock with PK detection for rapid target acquisition
5. Enable Debuff Logging to track hostile magic patterns
6. Watch for "Incoming Attack" warnings above your head during combat


===============================================================================
10. TROUBLESHOOTING
===============================================================================

COMMON ISSUES
-------------

Q: Plugin not detecting players
A: Try /MegaRadar Rescan to force a world object scan

Q: Death timer showing wrong duration
A: Adjust "Death Timer (minutes)" in Advanced page to match server settings

Q: Sound alerts not playing
A: Verify checkboxes are enabled on Advanced page under Sound Alert Options

Q: PK Tag timers not appearing
A: Enable "PK Tag Notification" checkbox on Advanced page

Q: Mini Hud buttons not casting spells
A: Ensure you have a valid target selected and spell components

Q: Settings not saving
A: Check that plugin has write access to Documents folder

Q: D3D text not visible above head
A: Try /MegaRadar Reload to reinitialize D3D rendering

Q: Debuff log file getting too large
A: Automatic cleanup runs on startup and removes entries older than 1 day

Q: Override command not working for multi-word names
A: Ensure you type the full name exactly as it appears in-game

RESET OPTIONS
-------------
- /MegaRadar Reload: Reload all settings and rescan
- /clearfriends: Clear entire friends list
- /clearpks: Clear entire PK list
- Delete XML file in Documents folder for complete reset

PERFORMANCE
-----------
If experiencing lag:
1. Disable features you don't use
2. Reduce PK logout range
3. Disable Debuff Logging if not needed
4. Close Mini Hud when not in combat


===============================================================================

For additional support, bug finds, or feature requests contact me on Discord 
xxTindalexx

*This plugin has combined features from PkRadar, Defiance, BitchSlap, PimpHand, Jayson-Tools along with a few new features.
*Special thanks to the original creators of those plugins, and to those who took the time to share
plugin dlls for me to decompile them for information. 
*players that contributed .dlls and information in no particular order. LadyBoy, Shameless, Magix, Lifestone, Yeet


Version: 2.0.0.0
Last Updated: November 11th 2025
