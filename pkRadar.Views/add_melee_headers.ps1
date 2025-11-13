# Read MainView.cs
$path = "C:\Users\xxtin\OneDrive\Documents\PkRadar Fresh\pkRadar.Views\MainView.cs"
$lines = Get-Content $path

# Find the line "// Position TestList0 headers"
$insertLine = -1
for ($i = 0; $i -lt $lines.Count; $i++) {
    if ($lines[$i] -match '^\s+// Position TestList0 headers') {
        $insertLine = $i
        break
    }
}

if ($insertLine -eq -1) {
    Write-Host "ERROR: Could not find '// Position TestList0 headers' line"
    exit 1
}

# Insert the new lines before the TestList0 headers comment
$newLines = @()
$newLines += $lines[0..($insertLine-1)]
$newLines += "`t`t`t// Position MeleeList headers with 2px offset for list border"
$newLines += "`t`t`tint meleeWielderStart = 2;"
$newLines += "`t`t`tint meleeWeaponStart = meleeWielderStart + 90;"
$newLines += "`t`t`tint meleeBLStart = meleeWeaponStart + 90;"
$newLines += "`t`t`tint meleeLBStart = meleeBLStart + 18;"
$newLines += "`t`t`tint meleeCoordsStart = meleeLBStart + 18;"
$newLines += "`t`t`tint meleeDistStart = meleeCoordsStart + 70;"
$newLines += "`t`t`tint meleeDelStart = meleeDistStart + 35;"
$newLines += "`t`t`tif (MeleeHeaderWielder != null) MeleeLayout.SetControlRect((HudControl)(object)MeleeHeaderWielder, new Rectangle(meleeWielderStart, 0, 90, 15));"
$newLines += "`t`t`tif (MeleeHeaderWeapon != null) MeleeLayout.SetControlRect((HudControl)(object)MeleeHeaderWeapon, new Rectangle(meleeWeaponStart, 0, 90, 15));"
$newLines += "`t`t`tif (MeleeHeaderBL != null) MeleeLayout.SetControlRect((HudControl)(object)MeleeHeaderBL, new Rectangle(meleeBLStart, 0, 18, 15));"
$newLines += "`t`t`tif (MeleeHeaderLB != null) MeleeLayout.SetControlRect((HudControl)(object)MeleeHeaderLB, new Rectangle(meleeLBStart, 0, 18, 15));"
$newLines += "`t`t`tif (MeleeHeaderCoords != null) MeleeLayout.SetControlRect((HudControl)(object)MeleeHeaderCoords, new Rectangle(meleeCoordsStart, 0, 70, 15));"
$newLines += "`t`t`tif (MeleeHeaderDist != null) MeleeLayout.SetControlRect((HudControl)(object)MeleeHeaderDist, new Rectangle(meleeDistStart, 0, 35, 15));"
$newLines += "`t`t`tif (MeleeHeaderDel != null) MeleeLayout.SetControlRect((HudControl)(object)MeleeHeaderDel, new Rectangle(meleeDelStart, 0, 18, 15));"
$newLines += ""
$newLines += $lines[$insertLine..($lines.Count-1)]

# Write back
$newLines | Set-Content $path

Write-Host "MeleeList header positioning code added successfully at line $insertLine"
