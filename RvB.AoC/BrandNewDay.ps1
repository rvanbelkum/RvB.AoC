$year = 2019

$rootPath = $PSScriptRoot
$YearPath = "$PSScriptRoot\..\RvB.AoC$year"
$last = Get-ChildItem -Path $YearPath -Filter "Day*.cs" | Select-Object -Property @{n="Number";e={[int]$_.Name.SubString(3,2)}} | Select-Object -ExpandProperty Number | Sort-Object -Descending | Select-Object -First 1
$next = ($last + 1).ToString("00")

(Get-Content -Path "$rootPath\Day00.cs").Replace("`$day",$next).Replace("`$year",$year) | Out-File -FilePath "$YearPath\Day$next.cs"

[System.IO.Directory]::CreateDirectory("$YearPath\Assets$year")

[System.IO.File]::WriteAllText("$YearPath\Assets$year\Day$next.txt", "")
