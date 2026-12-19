# Optional. Run build.ps1 -Render first. FFmpeg and libx264 are needed for the video.
$ErrorActionPreference = 'Stop'
Push-Location (Split-Path $PSScriptRoot -Parent)
try {
    $null = New-Item -Path 'docs/images','build/media' -ItemType Directory -Force
    foreach ($lang in @('en','zh')) {
        foreach ($kind in @('demo','share')) {
            Copy-Item -LiteralPath "build/previews/$kind-$lang.png" -Destination 'docs/images' -Force
        }
        $inputPattern = "build/previews/$lang-%d.png"
        & ffmpeg -v error -y -framerate 1/4 -i $inputPattern -vf 'fps=24,format=yuv420p' -movflags +faststart -c:v libx264 -crf 15 -preset fast "build/media/LastBlip-$lang.mp4"
        if ($LASTEXITCODE) { throw 'Video encoding failed.' }
        & ffmpeg -v error -y -framerate 1/4 -i $inputPattern -filter_complex 'scale=1120:630:flags=lanczos,split[a][b];[a]palettegen=max_colors=220:reserve_transparent=1[p];[b][p]paletteuse=dither=none' -loop 0 -final_delay 400 "docs/images/tour-$lang.gif"
        if ($LASTEXITCODE) { throw 'GIF encoding failed.' }
    }
}
finally { Pop-Location }
