# Read MainView.cs
$path = "C:\Users\xxtin\OneDrive\Documents\PkRadar Fresh\pkRadar.Views\MainView.cs"
$lines = Get-Content $path

# Find the line after PkList.WPaddingOuter = 0;
$insertLine = -1
for ($i = 0; $i -lt $lines.Count; $i++) {
    if ($lines[$i] -match 'PkList\.WPaddingOuter = 0;') {
        $insertLine = $i + 1
        break
    }
}

if ($insertLine -eq -1) {
    Write-Host "ERROR: Could not find PkList.WPaddingOuter line"
    exit 1
}

# Insert the new lines
$newLines = @()
$newLines += $lines[0..($insertLine-1)]
$newLines += "`t`t`t// MeleeList columns: 90+90+18+18+70+35+18 = 339 fixed pixels"
$newLines += "`t`t`tMeleeList.SetColumnWidth(0, width - 339);"
$newLines += "`t`t`tMeleeList.WPadding = 0;"
$newLines += "`t`t`tMeleeList.Padding = 0;"
$newLines += "`t`t`tMeleeList.WPaddingOuter = 0;"
$newLines += $lines[$insertLine..($lines.Count-1)]

# Write back
$newLines | Set-Content $path

Write-Host "MeleeList padding settings added successfully at line $insertLine"
