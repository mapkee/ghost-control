Add-Type -AssemblyName System.Drawing
$b=New-Object Drawing.Bitmap 128,128
$g=[Drawing.Graphics]::FromImage($b)
$g.SmoothingMode='AntiAlias'
$g.Clear([Drawing.Color]::Transparent)
$rect=New-Object Drawing.Rectangle 4,4,120,120
$gradient=New-Object Drawing.Drawing2D.LinearGradientBrush $rect,([Drawing.Color]::FromArgb(112,89,235)),([Drawing.Color]::FromArgb(38,28,83)),45
$g.FillEllipse($gradient,$rect)
$path=New-Object Drawing.Drawing2D.GraphicsPath
$path.AddArc(29,23,70,70,180,180)
$path.AddLine(99,58,99,101)
$path.AddLine(99,101,82,91)
$path.AddLine(82,91,64,103)
$path.AddLine(64,103,46,91)
$path.AddLine(46,91,29,101)
$path.CloseFigure()
$g.FillPath([Drawing.Brushes]::White,$path)
$dark=New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(55,40,113))
$g.FillEllipse($dark,45,51,13,19)
$g.FillEllipse($dark,71,51,13,19)
$ico=[Drawing.Icon]::FromHandle($b.GetHicon())
$f=[IO.File]::Create((Join-Path $PSScriptRoot 'GhostControl.ico'))
$ico.Save($f)
$f.Dispose()
$b.Save((Join-Path $PSScriptRoot 'docs/icon.png'),[Drawing.Imaging.ImageFormat]::Png)
$g.Dispose()
$b.Dispose()
