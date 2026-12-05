<#
.SYNOPSIS
    Encrypts the API connection string for appsettings.json.

.DESCRIPTION
    Uses the same algorithm as ApplicationMesApi.Security.ConnectionStringProtector:
    AES-256-CBC, key = SHA-256 of the PublicKey string, random 16-byte IV
    prepended to the ciphertext, Base64 output.

    Run this after changing the connection string and paste the printed values
    into ApplicationMesApi/appsettings.json.

.EXAMPLE
    .\scripts\encrypt-connection-string.ps1

.EXAMPLE
    .\scripts\encrypt-connection-string.ps1 -Key "my-secret" -ConnectionString "Server=.;Database=ApplicationMES;Trusted_Connection=True"
#>
[CmdletBinding()]
param(
    [string]$Key,

    [string]$ConnectionString = 'Server=localhost;Database=ApplicationMES;Trusted_Connection=True;TrustServerCertificate=True'
)

$ErrorActionPreference = 'Stop'

function Get-DerivedKey {
    param([string]$Value)

    $sha256 = [System.Security.Cryptography.SHA256]::Create()

    try {
        return $sha256.ComputeHash([System.Text.Encoding]::UTF8.GetBytes($Value))
    }
    finally {
        $sha256.Dispose()
    }
}

function Invoke-Encrypt {
    param([string]$Key, [string]$PlainText)

    $aes = [System.Security.Cryptography.Aes]::Create()

    try {
        $aes.Key = Get-DerivedKey $Key
        $aes.Mode = [System.Security.Cryptography.CipherMode]::CBC
        $aes.Padding = [System.Security.Cryptography.PaddingMode]::PKCS7
        $aes.GenerateIV()

        $encryptor = $aes.CreateEncryptor()

        try {
            $bytes = [System.Text.Encoding]::UTF8.GetBytes($PlainText)
            $cipherBytes = $encryptor.TransformFinalBlock($bytes, 0, $bytes.Length)

            $payload = New-Object byte[] ($aes.IV.Length + $cipherBytes.Length)
            [System.Array]::Copy($aes.IV, 0, $payload, 0, $aes.IV.Length)
            [System.Array]::Copy($cipherBytes, 0, $payload, $aes.IV.Length, $cipherBytes.Length)

            return [Convert]::ToBase64String($payload)
        }
        finally {
            $encryptor.Dispose()
        }
    }
    finally {
        $aes.Dispose()
    }
}

function Invoke-Decrypt {
    param([string]$Key, [string]$Payload)

    $data = [Convert]::FromBase64String($Payload)
    $aes = [System.Security.Cryptography.Aes]::Create()

    try {
        $aes.Key = Get-DerivedKey $Key
        $aes.Mode = [System.Security.Cryptography.CipherMode]::CBC
        $aes.Padding = [System.Security.Cryptography.PaddingMode]::PKCS7
        $aes.IV = $data[0..15]

        $decryptor = $aes.CreateDecryptor()

        try {
            $plainBytes = $decryptor.TransformFinalBlock($data, 16, $data.Length - 16)
            return [System.Text.Encoding]::UTF8.GetString($plainBytes)
        }
        finally {
            $decryptor.Dispose()
        }
    }
    finally {
        $aes.Dispose()
    }
}

if ([string]::IsNullOrWhiteSpace($Key)) {
    $rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()

    try {
        $keyBytes = New-Object byte[] 32
        $rng.GetBytes($keyBytes)
        $Key = [Convert]::ToBase64String($keyBytes)
    }
    finally {
        $rng.Dispose()
    }
}

$encrypted = Invoke-Encrypt -Key $Key -PlainText $ConnectionString
$roundTrip = Invoke-Decrypt -Key $Key -Payload $encrypted

if ($roundTrip -ne $ConnectionString) {
    throw 'Round-trip verification failed; the encrypted value cannot be decrypted with this key.'
}

Write-Host ''
Write-Host 'Paste the following into ApplicationMesApi/appsettings.json:' -ForegroundColor Cyan
Write-Host ''

$result = [ordered]@{
    ConnectionStrings = [ordered]@{
        DefaultConnection = $encrypted
    }
    Encryption        = [ordered]@{
        PublicKey = $Key
    }
}

$result | ConvertTo-Json -Depth 5 | Write-Output
Write-Host ''
Write-Host 'Round-trip verified.' -ForegroundColor Green
