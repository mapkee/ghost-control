Add-Type -AssemblyName System.Drawing
$master=New-Object Drawing.Bitmap 256,256
$g=[Drawing.Graphics]::FromImage($master)
$g.SmoothingMode='AntiAlias'
$g.Clear([Drawing.Color]::Transparent)
$rect=New-Object Drawing.Rectangle 8,8,240,240
$gradient=New-Object Drawing.Drawing2D.LinearGradientBrush $rect,([Drawing.Color]::FromArgb(137,106,255)),([Drawing.Color]::FromArgb(63,40,142)),45
$g.FillEllipse($gradient,$rect)
$path=New-Object Drawing.Drawing2D.GraphicsPath
$path.AddArc(58,46,140,140,180,180)
$path.AddLine(198,116,198,202)
$path.AddLine(198,202,164,182)
$path.AddLine(164,182,128,206)
$path.AddLine(128,206,92,182)
$path.AddLine(92,182,58,202)
$path.CloseFigure()
$g.FillPath([Drawing.Brushes]::White,$path)
$dark=New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(60,40,130))
$g.FillEllipse($dark,87,99,29,39)
$g.FillEllipse($dark,143,99,29,39)
$master.Save((Join-Path $PSScriptRoot 'docs/icon.png'),[Drawing.Imaging.ImageFormat]::Png)
$sizes=@(16,20,24,32,40,48,64,128,256)
$streams=@()
foreach($size in $sizes){
 $bmp=New-Object Drawing.Bitmap $size,$size
 $draw=[Drawing.Graphics]::FromImage($bmp)
 $draw.InterpolationMode='HighQualityBicubic'
 $draw.DrawImage($master,0,0,$size,$size)
 $memory=New-Object IO.MemoryStream
 $bmp.Save($memory,[Drawing.Imaging.ImageFormat]::Png)
 $streams+=,$memory.ToArray()
 $draw.Dispose()
 $bmp.Dispose()
 $memory.Dispose()
}
$out=[IO.File]::Create((Join-Path $PSScriptRoot 'GhostControl.ico'))
$writer=New-Object IO.BinaryWriter $out
$writer.Write([uint16]0)
$writer.Write([uint16]1)
$writer.Write([uint16]$sizes.Count)
$offset=6+16*$sizes.Count
for($i=0;$i -lt $sizes.Count;$i++){
 $size=$sizes[$i]
 $dim=if($size -eq 256){0}else{$size}
 $writer.Write([byte]$dim);$writer.Write([byte]$dim)
 $writer.Write([byte]0);$writer.Write([byte]0)
 $writer.Write([uint16]1);$writer.Write([uint16]32)
 $writer.Write([uint32]$streams[$i].Length);$writer.Write([uint32]$offset)
 $offset+=$streams[$i].Length
}
foreach($bytes in $streams){$writer.Write([byte[]]$bytes)}
$writer.Dispose()
$g.Dispose()
$master.Dispose()
