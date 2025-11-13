# Read PluginCore.cs
$pluginPath = "C:\Users\xxtin\OneDrive\Documents\PkRadar Fresh\pkRadar\PluginCore.cs"
$lines = Get-Content $pluginPath

# Find the line number where PkList_Click starts
$insertLine = -1
for ($i = 0; $i -lt $lines.Count; $i++) {
    if ($lines[$i] -match '^\tprotected void PkList_Click\(object sender, int row, int col\)') {
        $insertLine = $i
        break
    }
}

if ($insertLine -eq -1) {
    Write-Host "ERROR: Could not find PkList_Click function"
    exit 1
}

# Read the function to insert
$funcPath = "C:\Users\xxtin\OneDrive\Documents\PkRadar Fresh\pkRadar\MeleeListClick_ToInsert.txt"
$funcLines = Get-Content $funcPath

# Insert the new function before PkList_Click
$newLines = @()
$newLines += $lines[0..($insertLine-1)]
$newLines += $funcLines
$newLines += ""
$newLines += $lines[$insertLine..($lines.Count-1)]

# Write back
$newLines | Set-Content $pluginPath

Write-Host "MeleeList_Click function inserted successfully at line $insertLine"
