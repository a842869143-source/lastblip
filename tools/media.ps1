# Optional. Run build.ps1 -Render first. FFmpeg and libx264 are needed for the video.
$ErrorActionPreference = 'Stop'
Push-Location (Split-Path $PSScriptRoot -Parent)
try {
    $null = New-Item -Path 'docs/images','build/media' -ItemType Directory -Force
    & .\build\Checks.exe --tour
    if ($LASTEXITCODE) { throw 'Demo rendering failed.' }
    foreach ($lang in @('en','zh')) {
        foreach ($kind in @('demo','night','interval','interval-night','interval-card','shelf','shelf-night','reports','reports-night','reports-pair','read-reports','book','book-night','case-card','pair','pair-night','pair-card','zoom','share','repeats','repeat-night','search','individual','timing','disconnect','watch','target','preset-game','preset-headset','preset-night','evidence','group','group-night','quick','quick-night','quick-cases','quick-cases-night','handoff','handoff-night','reduced','reduced-night','read-pair','download','reader')) {
            Copy-Item -LiteralPath "build/previews/$kind-$lang.png" -Destination 'docs/images' -Force
        }
        $inputPattern = "build/tour/$lang-%03d.png"
        & ffmpeg -v error -y -framerate 12 -i $inputPattern -vf 'fps=24,format=yuv420p' -t 12 -movflags +faststart -c:v libx264 -crf 13 -preset fast "build/media/LastBlip-$lang.mp4"
        if ($LASTEXITCODE) { throw 'Video encoding failed.' }
        foreach ($theme in @('', '-night')) {
            $frames = "build/tour/$lang$theme-%03d.png"
            & ffmpeg -v error -y -framerate 12 -i $frames -filter_complex 'split[a][b];[a]palettegen=max_colors=255:reserve_transparent=1[p];[b][p]paletteuse=dither=none' -loop 0 -frames:v 144 "docs/images/tour$theme-$lang.gif"
            if ($LASTEXITCODE) { throw 'GIF encoding failed.' }
        }
    }
}
finally { Pop-Location }
