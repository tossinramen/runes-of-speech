# The game's live voice. The game starts this once (hidden) and sends it one line per request:
#   <output.wav path> TAB <language: es or en> TAB <text>
# It writes the spoken text to that WAV with the voices built into Windows and answers "done <path>"
# (or "fail <path>"). Works offline. Spanish needs a Spanish voice: Settings > Time & language > Speech.
Add-Type -AssemblyName System.Runtime.WindowsRuntime
$null = [Windows.Media.SpeechSynthesis.SpeechSynthesizer, Windows.Media.SpeechSynthesis, ContentType = WindowsRuntime]
$null = [Windows.Storage.Streams.DataReader, Windows.Storage.Streams, ContentType = WindowsRuntime]

$asTask = ([System.WindowsRuntimeSystemExtensions].GetMethods() | Where-Object {
        $_.Name -eq 'AsTask' -and $_.GetParameters().Count -eq 1 -and $_.GetParameters()[0].ParameterType.Name -eq 'IAsyncOperation`1' })[0]
function Await($operation, [Type]$type) {
    $task = $asTask.MakeGenericMethod($type).Invoke($null, @($operation))
    $task.Wait(-1) | Out-Null
    return $task.Result
}

$voices = [Windows.Media.SpeechSynthesis.SpeechSynthesizer]::AllVoices
$pick = @{
    'es' = ($voices | Where-Object { $_.Language -like 'es-ES*' -and $_.Gender -eq 'Female' } | Select-Object -First 1)
    'en' = ($voices | Where-Object { $_.Language -like 'en-*' -and $_.Gender -eq 'Female' } | Select-Object -First 1)
}
if (-not $pick['es']) { $pick['es'] = ($voices | Where-Object { $_.Language -like 'es*' } | Select-Object -First 1) }
if (-not $pick['en']) { $pick['en'] = ($voices | Where-Object { $_.Language -like 'en*' } | Select-Object -First 1) }
$synth = New-Object Windows.Media.SpeechSynthesis.SpeechSynthesizer
[Console]::Out.WriteLine("ready es=" + [bool]$pick['es'] + " en=" + [bool]$pick['en'])
[Console]::Out.Flush()

$stdin = [Console]::In
while ($true) {
    $line = $stdin.ReadLine()
    if ($null -eq $line) { break }
    $parts = $line.Split("`t")
    if ($parts.Count -lt 3) { continue }
    $path, $lang, $text = $parts[0], $parts[1], $parts[2]
    try {
        if (-not $pick[$lang]) { throw "no voice" }
        $synth.Voice = $pick[$lang]
        $synth.Options.SpeakingRate = 0.9
        $stream = Await ($synth.SynthesizeTextToStreamAsync($text)) ([Windows.Media.SpeechSynthesis.SpeechSynthesisStream])
        $reader = New-Object Windows.Storage.Streams.DataReader($stream.GetInputStreamAt(0))
        $null = Await ($reader.LoadAsync([uint32]$stream.Size)) ([uint32])
        $bytes = New-Object byte[] ([int]$stream.Size)
        $reader.ReadBytes($bytes)
        $dir = Split-Path $path
        if (-not (Test-Path $dir)) { New-Item -ItemType Directory -Force $dir | Out-Null }
        [IO.File]::WriteAllBytes($path, $bytes)
        [Console]::Out.WriteLine("done " + $path)
    } catch {
        [Console]::Out.WriteLine("fail " + $path)
    }
    [Console]::Out.Flush()
}
