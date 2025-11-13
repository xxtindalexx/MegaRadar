# Read MainView.cs
$path = "C:\Users\xxtin\OneDrive\Documents\PkRadar Fresh\pkRadar.Views\MainView.cs"
$lines = Get-Content $path

# Find the line after PkHeaderDel initialization (line 403 containing "pkHeaderDel = ")
$insertLine = -1
for ($i = 0; $i -lt $lines.Count; $i++) {
    if ($lines[$i] -match 'pkHeaderDel = \(HudStaticText\)') {
        $insertLine = $i + 1
        break
    }
}

if ($insertLine -eq -1) {
    Write-Host "ERROR: Could not find pkHeaderDel initialization line"
    exit 1
}

# Insert the new lines after pkHeaderDel initialization
$newLines = @()
$newLines += $lines[0..($insertLine-1)]
$newLines += ""
$newLines += "`t`t`t// Initialize Melee List Headers"
$newLines += "`t`t`tref HudStaticText meleeHeaderWielder = ref MeleeHeaderWielder;"
$newLines += "`t`t`tHudControl mh1 = View.Controls[""MeleeHeaderWielder""];"
$newLines += "`t`t`tmeleeHeaderWielder = (HudStaticText)(object)((mh1 is HudStaticText) ? mh1 : null);"
$newLines += "`t`t`tref HudStaticText meleeHeaderWeapon = ref MeleeHeaderWeapon;"
$newLines += "`t`t`tHudControl mh2 = View.Controls[""MeleeHeaderWeapon""];"
$newLines += "`t`t`tmeleeHeaderWeapon = (HudStaticText)(object)((mh2 is HudStaticText) ? mh2 : null);"
$newLines += "`t`t`tref HudStaticText meleeHeaderBL = ref MeleeHeaderBL;"
$newLines += "`t`t`tHudControl mh3 = View.Controls[""MeleeHeaderBL""];"
$newLines += "`t`t`tmeleeHeaderBL = (HudStaticText)(object)((mh3 is HudStaticText) ? mh3 : null);"
$newLines += "`t`t`tref HudStaticText meleeHeaderLB = ref MeleeHeaderLB;"
$newLines += "`t`t`tHudControl mh4 = View.Controls[""MeleeHeaderLB""];"
$newLines += "`t`t`tmeleeHeaderLB = (HudStaticText)(object)((mh4 is HudStaticText) ? mh4 : null);"
$newLines += "`t`t`tref HudStaticText meleeHeaderCoords = ref MeleeHeaderCoords;"
$newLines += "`t`t`tHudControl mh5 = View.Controls[""MeleeHeaderCoords""];"
$newLines += "`t`t`tmeleeHeaderCoords = (HudStaticText)(object)((mh5 is HudStaticText) ? mh5 : null);"
$newLines += "`t`t`tref HudStaticText meleeHeaderDist = ref MeleeHeaderDist;"
$newLines += "`t`t`tHudControl mh6 = View.Controls[""MeleeHeaderDist""];"
$newLines += "`t`t`tmeleeHeaderDist = (HudStaticText)(object)((mh6 is HudStaticText) ? mh6 : null);"
$newLines += "`t`t`tref HudStaticText meleeHeaderDel = ref MeleeHeaderDel;"
$newLines += "`t`t`tHudControl mh7 = View.Controls[""MeleeHeaderDel""];"
$newLines += "`t`t`tmeleeHeaderDel = (HudStaticText)(object)((mh7 is HudStaticText) ? mh7 : null);"
$newLines += $lines[$insertLine..($lines.Count-1)]

# Write back
$newLines | Set-Content $path

Write-Host "MeleeHeader initialization code added successfully at line $insertLine"
