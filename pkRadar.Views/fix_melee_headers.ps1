# Read MainView.cs
$path = "C:\Users\xxtin\OneDrive\Documents\PkRadar Fresh\pkRadar.Views\MainView.cs"
$content = Get-Content $path -Raw

# Replace the header positioning code to make Wielder column dynamic
$oldCode = "// Position MeleeList headers with 2px offset for list border`r`n`t`t`tint meleeWielderStart = 2;`r`n`t`t`tint meleeWeaponStart = meleeWielderStart + 90;"
$newCode = "// Position MeleeList headers with 2px offset for list border`r`n`t`t`tint meleeWielderWidth = width - 249;`r`n`t`t`tint meleeWielderStart = 2;`r`n`t`t`tint meleeWeaponStart = meleeWielderWidth + 2;"

$content = $content -replace [regex]::Escape($oldCode), $newCode

# Also update the MeleeHeaderWielder rectangle to use meleeWielderWidth
$oldRect = "if \(MeleeHeaderWielder != null\) MeleeLayout\.SetControlRect\(\(HudControl\)\(object\)MeleeHeaderWielder, new Rectangle\(meleeWielderStart, 0, 90, 15\)\);"
$newRect = "if (MeleeHeaderWielder != null) MeleeLayout.SetControlRect((HudControl)(object)MeleeHeaderWielder, new Rectangle(meleeWielderStart, 0, meleeWielderWidth, 15));"

$content = $content -replace $oldRect, $newRect

# Write back
Set-Content $path $content -NoNewline

Write-Host "MeleeList header positioning updated to be dynamic"
