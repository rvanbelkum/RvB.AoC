$year = 2026

$rootPath = $PSScriptRoot
$YearPath = [System.IO.Path]::GetFullPath([System.IO.Path]::Combine($PSScriptRoot, "..\RvB.AoC$year"))
$last = Get-ChildItem -Path $YearPath -Filter "Day*.cs" | Select-Object -Property @{n="Number";e={[int]$_.Name.SubString(3,2)}} | Select-Object -ExpandProperty Number | Sort-Object -Descending | Select-Object -First 1
$next = ($last + 1).ToString("00")

(Get-Content -Path "$rootPath\Day00.cs").Replace("`$day",$next).Replace("`$year",$year) | Out-File -FilePath "$YearPath\Day$next.cs"

$assetsPath = [System.IO.Path]::GetFullPath([System.IO.Path]::Combine($PSScriptRoot, "..\..\RvB.Puzzles.Assets\AoC$year"))
[System.IO.Directory]::CreateDirectory($assetsPath)
[System.IO.File]::WriteAllText("$assetsPath\Day$next.txt", "")
