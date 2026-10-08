$path = 'd:\Project\GUI\Views\Dashboard\DashboardView.xaml'
$content = [System.IO.File]::ReadAllText($path, [System.Text.Encoding]::UTF8)
$content = $content.Replace('Foreground="#1C1B1B"', 'Foreground="{StaticResource TextPrimaryBrush}"')
$content = $content.Replace('Foreground="#6B6464"', 'Foreground="{StaticResource TextSecondaryBrush}"')
$content = $content.Replace('Foreground="#8A92A6"', 'Foreground="{StaticResource TextSecondaryBrush}"')
[System.IO.File]::WriteAllText($path, $content, [System.Text.Encoding]::UTF8)
Write-Output "Successfully updated DashboardView typography"
