<#
.SYNOPSIS
    Writes synthetic Norstar call logs for trying out BCM Call Logger.

.DESCRIPTION
    Creates one log file per weekday, named Record.<yyyyMMdd>080000, in the Norstar standard format with UK
    (dd/MM/yy) dates. The calls cover 20 stations (221 is a busy reception), 8 lines and every call type:
    answered, unanswered, outgoing, and calls transferred from reception to another station. Some calls are put
    on hold.

    Phone numbers come from Ofcom's ranges reserved for drama (01632 960xxx and 07700 900xxx), so none are real.
    The same seed always gives the same calls.

    To load them: in BCM Call Logger, create a new database and set the log folder to OutDir on the Settings tab,
    then process the logs (or run "BCMCallLogger.exe /processlogs /forceuk").

.EXAMPLE
    .\tools\SampleLogs\New-SampleLogs.ps1 -OutDir C:\Temp\bcm-logs

.EXAMPLE
    .\tools\SampleLogs\New-SampleLogs.ps1 -OutDir C:\Temp\bcm-logs -From 2026-01-01 -To 2026-03-31 -Seed 7
#>
param(
    [Parameter(Mandatory = $true)] [string] $OutDir,
    [datetime] $From = (Get-Date).Date.AddDays(-83),
    [datetime] $To = (Get-Date).Date,
    [int] $Seed = 2009
)

$ErrorActionPreference = 'Stop'
$rnd = New-Object System.Random($Seed)

function Get-Between([int]$Min, [int]$Max) { $rnd.Next($Min, $Max + 1) }
function Get-Any($Items) { $Items[$rnd.Next($Items.Count)] }
# Call lengths: mostly short, a few long, with the given median in seconds.
function Get-Duration([int]$Median) { [int][math]::Max(5, [math]::Round(-$Median / [math]::Log(2) * [math]::Log(1 - $rnd.NextDouble() * 0.995))) }
function Format-Offset([int]$Seconds) { '{0:00}:{1:00}:{2:00}' -f [int][math]::Floor($Seconds / 3600), [int][math]::Floor(($Seconds % 3600) / 60), ($Seconds % 60) }
function Format-Event([int]$Seconds, [string]$Key, [string]$Value = '') { (Format-Offset $Seconds) + '   ' + $Key.PadRight(17) + $Value }
function Format-Header([datetime]$Time, [string]$Line, [string]$Station) {
    $h = '--------   ' + $Time.ToString('dd/MM/yy') + '   ' + $Time.ToString('HH:mm:ss') + '   ' + ('LINE = ' + $Line).PadRight(14)
    if ($Station) { $h += 'STN = ' + $Station }
    $h.TrimEnd()
}
function Format-Ring([int]$Seconds) { 'RINGING {0}:{1:00}' -f [int][math]::Floor($Seconds / 60), ($Seconds % 60) }
function Get-Landline { '01632960{0:000}' -f (Get-Between 0 999) }
function Get-Mobile { '07700900{0:000}' -f (Get-Between 0 999) }
function Get-Number([double]$LandlineShare) { if ($rnd.NextDouble() -lt $LandlineShare) { Get-Landline } else { Get-Mobile } }

$stations = @('221', '221', '221', '222', '222', '223', '224', '224', '225', '226', '227', '228', '229', '230', '231', '232', '233', '234', '235', '236')
$incomingLines = @('001', '002', '003', '004', '005', '006')
$allLines = @('001', '002', '003', '004', '005', '006', '007', '008')
$busyHours = @(8, 9, 9, 9, 10, 10, 10, 11, 11, 11, 12, 12, 13, 14, 14, 14, 15, 15, 15, 16, 16, 17, 17, 18)

New-Item -ItemType Directory -Force -Path $OutDir | Out-Null
$files = 0; $calls = 0
for ($day = $From.Date; $day -le $To.Date; $day = $day.AddDays(1)) {
    if ($day.DayOfWeek -eq 'Saturday' -or $day.DayOfWeek -eq 'Sunday') { continue }
    $count = if ($day.DayOfWeek -eq 'Monday') { Get-Between 45 70 } else { Get-Between 28 55 }
    $times = 1..$count | ForEach-Object { $day.AddHours((Get-Any $busyHours)).AddMinutes((Get-Between 0 59)).AddSeconds((Get-Between 0 59)) } | Sort-Object
    $out = New-Object System.Collections.Generic.List[string]
    foreach ($t in $times) {
        $kind = $rnd.NextDouble()
        $station = Get-Any $stations
        if ($kind -lt 0.45) {
            # Incoming, answered
            $duration = Get-Duration 120
            $out.Add((Format-Header $t (Get-Any $incomingLines) $station))
            $out.Add((Format-Event 0 'INCOMING CALL' (Format-Ring (Get-Between 2 30))))
            if ($rnd.NextDouble() -lt 0.85) { $out.Add((Format-Event 0 'CALLING NUMBER' (Get-Number 0.7))) }
            if ($rnd.NextDouble() -lt 0.5) { $out.Add((Format-Event 0 'DNIS NUMBER' '01632960100')) }
            if ($duration -gt 60 -and $rnd.NextDouble() -lt 0.15) {
                $hold = Get-Between 10 ($duration - 30)
                $out.Add((Format-Event $hold 'HOLD'))
                $out.Add((Format-Event ($hold + (Get-Between 5 ([math]::Min(120, $duration - $hold - 5)))) 'UNHOLD'))
            }
            $out.Add((Format-Event $duration 'CALL RELEASED'))
        } elseif ($kind -lt 0.55) {
            # Incoming, not answered (no station)
            $ring = Get-Between 15 45
            $out.Add((Format-Header $t (Get-Any $incomingLines) $null))
            $out.Add((Format-Event 0 'CALLING NUMBER' (Get-Number 0.6)))
            $out.Add((Format-Event $ring 'NO ANSWER' (Format-Ring $ring)))
        } elseif ($kind -lt 0.85) {
            # Outgoing
            $out.Add((Format-Header $t (Get-Any $allLines) $station))
            $out.Add((Format-Event 0 'OUTGOING CALL'))
            $out.Add((Format-Event 2 'DIGITS DIALED' (Get-Number 0.6)))
            $out.Add((Format-Event (Get-Duration 150) 'CALL RELEASED'))
        } else {
            # Incoming to reception, transferred to another station: two records.
            $line = Get-Any $incomingLines; $caller = Get-Landline; $answered = Get-Between 10 60
            $out.Add((Format-Header $t $line '221'))
            $out.Add((Format-Event 0 'INCOMING CALL' (Format-Ring (Get-Between 2 20))))
            $out.Add((Format-Event 0 'CALLING NUMBER' $caller))
            $out.Add((Format-Event $answered 'TRANSFERRED'))
            $out.Add('')
            $out.Add((Format-Header $t.AddSeconds($answered) $line (Get-Any ($stations | Where-Object { $_ -ne '221' }))))
            # CALLING NUMBER marks a call as incoming, so it must come before FROM TRANSFER.
            $out.Add((Format-Event 0 'CALLING NUMBER' $caller))
            $out.Add((Format-Event 0 'FROM TRANSFER'))
            $out.Add((Format-Event (Get-Duration 180) 'CALL RELEASED'))
            $calls++
        }
        $out.Add('')
        $calls++
    }
    [IO.File]::WriteAllLines((Join-Path $OutDir ('Record.' + $day.ToString('yyyyMMdd') + '080000')), $out)
    $files++
}
"Wrote $calls calls in $files files to $OutDir"
