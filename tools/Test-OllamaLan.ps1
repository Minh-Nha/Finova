param(
    [string]$ServerIp = "192.168.1.4",
    [int]$Port = 11434,
    [string]$Model = "qwen3.5:9b",
    [string]$Prompt = "Viết đầy đủ khoảng 1500 từ về cách lập kế hoạch mua laptop 20 triệu với thu nhập 10 triệu mỗi tháng. Không dùng bảng.",
    [string]$OutputPath = (Join-Path $PSScriptRoot "ollama-test-output.txt")
)

$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.Net.Http

# Bật UTF-8 cho Windows PowerShell 5.1 và PowerShell 7.
try { chcp 65001 | Out-Null } catch { }
$utf8 = New-Object System.Text.UTF8Encoding($false)
[Console]::InputEncoding = $utf8
[Console]::OutputEncoding = $utf8
$OutputEncoding = $utf8

$baseUrl = "http://${ServerIp}:$Port"
$endpoint = "$baseUrl/v1/chat/completions"

Write-Host "1/3 - Kiểm tra kết nối tới $ServerIp`:$Port ..." -ForegroundColor Cyan
$connection = Test-NetConnection -ComputerName $ServerIp -Port $Port -WarningAction SilentlyContinue
if (-not $connection.TcpTestSucceeded) {
    Write-Host "Không kết nối được tới Ollama tại $ServerIp`:$Port." -ForegroundColor Red
    Write-Host "Hãy kiểm tra OLLAMA_HOST=0.0.0.0:11434 và Windows Firewall trên máy chạy AI." -ForegroundColor Yellow
    exit 1
}

Write-Host "2/3 - Gửi yêu cầu tới model $Model ..." -ForegroundColor Cyan
$payload = @{
    model = $Model
    messages = @(
        @{
            role = "user"
            content = $Prompt
        }
    )
    stream = $false
} | ConvertTo-Json -Depth 8 -Compress

# Đọc response dưới dạng byte rồi tự giải mã UTF-8 để tránh lỗi DÆ°á»›i... của PowerShell 5.1.
$handler = New-Object System.Net.Http.HttpClientHandler
$client = New-Object System.Net.Http.HttpClient($handler)
$client.Timeout = [System.Threading.Timeout]::InfiniteTimeSpan

try {
    $requestContent = New-Object System.Net.Http.StringContent($payload, $utf8, "application/json")
    $response = $client.PostAsync($endpoint, $requestContent).GetAwaiter().GetResult()
    $responseBytes = $response.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult()
    $responseText = $utf8.GetString($responseBytes)

    if (-not $response.IsSuccessStatusCode) {
        Write-Host "Gateway trả về HTTP $([int]$response.StatusCode) $($response.ReasonPhrase)" -ForegroundColor Red
        Write-Host $responseText
        exit 1
    }

    $json = $responseText | ConvertFrom-Json
    if ($null -eq $json.choices -or $json.choices.Count -eq 0) {
        Write-Host "Phản hồi không có choices." -ForegroundColor Red
        Write-Host $responseText
        exit 1
    }

    $answer = [string]$json.choices[0].message.content
    $finishReason = [string]$json.choices[0].finish_reason
    if ([string]::IsNullOrWhiteSpace($answer)) {
        Write-Host "Ollama trả về content rỗng." -ForegroundColor Red
        Write-Host "finish_reason: $finishReason"
        exit 1
    }

    [System.IO.File]::WriteAllText($OutputPath, $answer, $utf8)

    Write-Host "3/3 - Nhận phản hồi thành công." -ForegroundColor Green
    Write-Host "finish_reason : $finishReason"
    Write-Host "Độ dài ký tự  : $($answer.Length)"
    Write-Host "File UTF-8     : $OutputPath"
    Write-Host ""
    Write-Host "----- NỘI DUNG PHẢN HỒI -----" -ForegroundColor DarkCyan
    Write-Output $answer
}
catch {
    Write-Host "Lỗi khi gọi Ollama: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}
finally {
    if ($null -ne $requestContent) { $requestContent.Dispose() }
    $client.Dispose()
    $handler.Dispose()
}
