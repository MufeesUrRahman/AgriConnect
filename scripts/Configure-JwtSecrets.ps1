$ErrorActionPreference = 'Stop'

$projects = @(
    '.\AdminApi\AdminApi.csproj',
    '.\FarmerApi\FarmerApi.csproj',
    '.\AgriSupplierApi\AgriSupplierApi.csproj',
    '.\AgriOfficerApi\AgriOfficerApi.csproj',
    '.\AgriConnectGateway\AgriConnectGateway.csproj'
)

# Generate a signing key only if the Admin API does not already have one.
$adminProject = $projects[0]
$existingKey = dotnet user-secrets list --project $adminProject |
    Where-Object { $_ -match '^Jwt:Key\s*=' } |
    ForEach-Object { ($_ -split '=', 2)[1].Trim() }

if ([string]::IsNullOrWhiteSpace($existingKey)) {
    $bytes = [System.Security.Cryptography.RandomNumberGenerator]::GetBytes(64)
    $jwtKey = [Convert]::ToBase64String($bytes)
    dotnet user-secrets set 'Jwt:Key' $jwtKey --project $adminProject | Out-Null
    Remove-Variable jwtKey
    [Array]::Clear($bytes, 0, $bytes.Length)
}

$jwtKey = dotnet user-secrets list --project $adminProject |
    Where-Object { $_ -match '^Jwt:Key\s*=' } |
    ForEach-Object { ($_ -split '=', 2)[1].Trim() }

if ([string]::IsNullOrWhiteSpace($jwtKey)) {
    throw 'JWT signing key could not be configured.'
}

foreach ($project in $projects) {
    dotnet user-secrets set 'Jwt:Key' $jwtKey --project $project | Out-Null
    dotnet user-secrets set 'Jwt:Issuer' 'AgriConnect' --project $project | Out-Null
    dotnet user-secrets set 'Jwt:Audience' 'AgriConnectClients' --project $project | Out-Null
    dotnet user-secrets set 'Jwt:ExpiryMinutes' '30' --project $project | Out-Null
}

Remove-Variable jwtKey
Write-Host 'JWT settings configured for all five projects. Signing key was not displayed.'
