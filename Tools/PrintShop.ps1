Add-Type -AssemblyName System.Drawing
function New-Print($name,$title,$sub,$bg,$fg,$trim){
 $im=[Drawing.Bitmap]::new(512,192)
 $g=[Drawing.Graphics]::FromImage($im)
 function Convert-Ink($hex){[Drawing.ColorTranslator]::FromHtml("#$hex")}
 $g.Clear((Convert-Ink $bg))
 $g.TextRenderingHint=[Drawing.Text.TextRenderingHint]::AntiAliasGridFit
 $rule=[Drawing.Pen]::new((Convert-Ink $trim),5)
 $g.DrawRectangle($rule,6,6,499,179)
 $g.DrawLine($rule,36,126,475,126)
 $sf=[Drawing.StringFormat]::new()
 $sf.Alignment='Center'
 $sf.LineAlignment='Center'
 $sf.FormatFlags='DirectionRightToLeft, NoWrap'
 foreach($size in 74,34){
  $big=$size -gt 40
  $text=if($big){$title}else{$sub}
  $font=[Drawing.Font]::new('Traditional Arabic',$size,[Drawing.FontStyle]::Bold,[Drawing.GraphicsUnit]::Pixel)
  $brush=[Drawing.SolidBrush]::new((Convert-Ink $fg))
  $rect=if($big){[Drawing.RectangleF]::new(10,0,492,119)}else{[Drawing.RectangleF]::new(10,123,492,57)}
  $g.DrawString($text,$font,$brush,$rect,$sf)
  $font.Dispose();$brush.Dispose()
 }
 $g.Dispose();$rule.Dispose();$sf.Dispose()
 $rng=[Random]::new(2006)
 for($i=0;$i -lt 4300;$i++){
  $x=$rng.Next(512);$y=$rng.Next(192)
  $im.SetPixel($x,$y,(Convert-Ink $bg))
 }
 $dir=if($name -eq "Room"){"Assets/Warsha/Presentation/Resources"}else{"Assets/Warsha/Presentation"}
 $im.Save((Join-Path (Get-Location) "$dir/$name.png"),[Drawing.Imaging.ImageFormat]::Png)
 $im.Dispose()
}
New-Print 'Patch' 'كاوتش عم صبري' 'لحام بارد   •   ضبط هواء' '203F42' 'FFE4A5' 'D37548'
New-Print 'Cup' 'أبطال أفريقيا' 'مصر     ★ ★ ★ ★ ★     ٢٠٠٦' '922E24' 'FFF2C8' 'DEA54F'
New-Print 'Bread' 'عيش بلدي' 'طازة من الفرن' '75351F' 'FFF2C8' 'E2B467'
New-Print 'Edition' 'صوت الجيزة' 'الخميس    ٦  يوليو   ٢٠٠٦' 'E1CCA0' '56251D' '99422C'
New-Print 'Room' 'قهوة الهرم' 'شاي     •     قهوة     •     كركديه' '164342' 'F1DEAE' 'C89650'
