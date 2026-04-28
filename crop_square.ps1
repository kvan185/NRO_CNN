Add-Type -AssemblyName System.Drawing
$dir = 'c:\Du_An_Nho\NRO_CNN\Assets\Sprites\Player\Nam\'
$files = @('f1.png', 'f2.png', 'f3.png', 'f4.png')

$globalMinX = 9999
$globalMinY = 9999
$globalMaxX = -1
$globalMaxY = -1

foreach ($file in $files) {
    $bmp = [System.Drawing.Bitmap]::FromFile($dir + $file)
    $w = $bmp.Width
    $h = $bmp.Height
    
    # Optimize by scanning horizontally and vertically from edges
    for ($y = 0; $y -lt $h; $y++) {
        for ($x = 0; $x -lt $w; $x++) {
            $c = $bmp.GetPixel($x, $y)
            if ($c.A -gt 10) {
                if ($x -lt $globalMinX) { $globalMinX = $x }
                if ($x -gt $globalMaxX) { $globalMaxX = $x }
                if ($y -lt $globalMinY) { $globalMinY = $y }
                if ($y -gt $globalMaxY) { $globalMaxY = $y }
            }
        }
    }
    $bmp.Dispose()
}

Write-Output "Global Bounding Box: MinX=$globalMinX, MaxX=$globalMaxX, MinY=$globalMinY, MaxY=$globalMaxY"

$contentW = $globalMaxX - $globalMinX + 1
$contentH = $globalMaxY - $globalMinY + 1

$squareSize = [math]::Max($contentW, $contentH)
Write-Output "Square size: $squareSize"

$centerX = $globalMinX + $contentW / 2
$centerY = $globalMinY + $contentH / 2

$cropX = [int]($centerX - $squareSize / 2)
$cropY = [int]($centerY - $squareSize / 2)

foreach ($file in $files) {
    $bmp = [System.Drawing.Bitmap]::FromFile($dir + $file)
    $newBmp = New-Object System.Drawing.Bitmap($squareSize, $squareSize)
    $g = [System.Drawing.Graphics]::FromImage($newBmp)
    $g.Clear([System.Drawing.Color]::Transparent)
    
    $destRect = New-Object System.Drawing.Rectangle(0, 0, $squareSize, $squareSize)
    $srcRect = New-Object System.Drawing.Rectangle($cropX, $cropY, $squareSize, $squareSize)
    
    $g.DrawImage($bmp, $destRect, $srcRect, [System.Drawing.GraphicsUnit]::Pixel)
    
    $g.Dispose()
    $bmp.Dispose()
    
    $newBmp.Save($dir + $file, [System.Drawing.Imaging.ImageFormat]::Png)
    $newBmp.Dispose()
}
Write-Output 'Crop complete'
