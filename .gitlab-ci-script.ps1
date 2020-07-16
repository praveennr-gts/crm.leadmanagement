param (
    [string]$targets = "build"
)

# set build variables (use default values if not specified in the run)
if (-not (Test-Path env:SystemBuildConfiguration)) {
	$env:SystemBuildConfiguration = 'debug'
}

$env:SystemWorkingFolder = ${PWD}
#$env:SystemWorkingFolder += "\code"

$env:SystemArtifactsFolder = ${PWD}
$env:SystemArtifactsFolder += "\artifacts"

# create artifacts folder if it doesn't exist
New-Item -ItemType Directory -Force -Path $env:SystemArtifactsFolder | Out-Null


# get requested targets
$targetsArray = $targets.ToLower() -split ";"

# build
if ($targetsArray.Contains("build")) {
	Write-Host "`n>> Building code `n`n" -ForegroundColor DarkGreen

	###
	### run clean and rebuild targets for Gabriels.CRM.LeadManagement.sln
	###
	& $env:SystemWorkingFolder\.nuget\nuget.exe restore $env:SystemWorkingFolder\Gabriels.CRM.LeadManagement.sln

	& "C:\Program Files (x86)\Microsoft Visual Studio\2019\BuildTools\MSBuild\Current\Bin\MSBuild" $env:SystemWorkingFolder\Gabriels.CRM.LeadManagement.sln /p:GenerateSerializationAssemblies=Off /p:Configuration=$env:SystemBuildConfiguration /t:Clean,Rebuild /v:minimal

	# check result
	if ($LastExitCode -ne 0) {
		Write-Host "`n`n>> Compilation failed. Exit code: $LastExitCode`n`n" -ForegroundColor DarkRed
		exit $LastExitCode
	}
}

# sqllint
if ($targetsArray.Contains("sqllint")) {
	Write-Host "`n>> Running Lint `n`n" -ForegroundColor DarkGreen

	# go to DbUp folder using the code alias path (so npm can install packages)
	& cd "$env:CODE_ALIAS_PATH\Gabriels.CRM.DbUp\"
	# install packages
	& npm install

	# build path to zip file for the sql lint report
	$destinationTempFolder = "${PWD}\tsqllint_report_tmp\";
	New-Item -ItemType Directory -Force -Path $destinationTempFolder | Out-Null
	$sqlLintReportFilePath = $destinationTempFolder + "\tsqllint_report.txt";
	# make sure a report file doesn't already exist
	Remove-Item -Force $sqlLintReportFilePath -ErrorAction SilentlyContinue

	# run lint
	& npm run-script --silent tsqllint > $sqlLintReportFilePath
	$lintExitCode = $LastExitCode

	# get and print last 5 lines from the lint report (these contain the summary)
	$resultText = Get-Content -tail 5 $sqlLintReportFilePath | Out-String
	$errorCount = 0;
	if ($resultText -match '([0-9]+) Errors\.') {
		$errorCount = [int]$matches[1];
	}

	if ($errorCount -gt 0) {
		Write-Host $resultText -ForegroundColor DarkRed
	}
	else {
		Write-Host $resultText
	}

	# build path to zip file for the tsqllint report
	$destinationZipFile = "$env:SystemArtifactsFolder\tsqllint_report.zip";

	# remove existing zip file - if any
	Remove-Item -Force $destinationZipFile -ErrorAction SilentlyContinue

	# zip report and add to artifacts path
	Add-Type -Assembly System.IO.Compression.FileSystem
	$compressionLevel = [System.IO.Compression.CompressionLevel]::Optimal
	[System.IO.Compression.ZipFile]::CreateFromDirectory($destinationTempFolder, $destinationZipFile, $compressionLevel, $false)

	# check result
	if ($lintExitCode -ne 0) {
		Write-Host "`n`n>> Lint tests failed. Exit code: $lintExitCode`n`n" -ForegroundColor DarkRed
		exit $lintExitCode
	}
}

# unit test
if ($targetsArray.Contains("unittest")) {
	Write-Host "`n>> Running Unit Tests `n`n" -ForegroundColor DarkGreen

	$coverageReportRawFileName = "$env:SystemArtifactsFolder\coverage_report_raw.xml"
	Remove-Item -Force $coverageReportRawFileName -ErrorAction SilentlyContinue

	###
	### generate coverage report for test assemblies
	###
	& "$env:OpenCoverPath\OpenCover.Console.exe" -hideskipped:All -register -output:$coverageReportRawFileName -target:"$env:NUnitConsolePath\nunit3-console.exe" -targetargs:"$env:SystemWorkingFolder\Gabriels.CRM.BusinessLayer.Tests\bin\$env:SystemBuildConfiguration\Gabriels.CRM.BusinessLayer.Tests.dll $env:SystemWorkingFolder\Gabriels.CRM.Common.Tests\bin\$env:SystemBuildConfiguration\Gabriels.CRM.Common.Tests.dll" -filter:+[Gabriels.*]*

	# check result
	if ($LastExitCode -ne 0) {
		Write-Host "`n`n>> Unit tests failed. Exit code: $LastExitCode`n`n" -ForegroundColor DarkRed
		exit $LastExitCode
	}

	# generate coverage report
	$coverageReportTempFolder = "${PWD}\coverage_report_tmp";
	Remove-Item -Force $coverageReportTempFolder -ErrorAction SilentlyContinue
	& "$env:ReportGeneratorPath\ReportGenerator.exe" -verbosity:warning -reports:"$env:SystemArtifactsFolder\coverage_report_raw.xml" -targetdir:$coverageReportTempFolder

	# build path to zip file for the code coverage report
	$destinationZipFile = "$env:SystemArtifactsFolder\coverage_report_html.zip";

	# remove existing zip file - if any
	Remove-Item -Force $destinationZipFile -ErrorAction SilentlyContinue

	# zip report and add to artifacts path
	Add-Type -Assembly System.IO.Compression.FileSystem
	$compressionLevel = [System.IO.Compression.CompressionLevel]::Optimal
	[System.IO.Compression.ZipFile]::CreateFromDirectory($coverageReportTempFolder, $destinationZipFile, $compressionLevel, $false)
}

# dbup test
if ($targetsArray.Contains("dbuptest")) {
	Write-Host "`n>> Running DbUp Tests `n`n" -ForegroundColor DarkGreen

	& cd "$env:SystemWorkingFolder\Gabriels.CRM.DbUp"
	"go!" | & "$env:SystemWorkingFolder\Gabriels.CRM.DbUp\bin\$env:SystemBuildConfiguration\Gabriels.CRM.DbUp.exe" test

	# check result
	if ($LastExitCode -ne 0) {
		Write-Host "`n`n>> DbUp tests failed. Exit code: $LastExitCode`n`n" -ForegroundColor DarkRed
		exit $LastExitCode
	}
}

# publish
if ($targetsArray.Contains("publish")) {
	Write-Host "`n>> Publishing code `n`n" -ForegroundColor DarkGreen

	$codePublishTempFolder = "${PWD}\code_publish_tmp";

	###
	### publish web application Gabriels.CRM.LeadManagement\Gabriels.CRM.LeadManagement.csproj
	###
	& "C:\Program Files (x86)\Microsoft Visual Studio\2019\BuildTools\MSBuild\Current\Bin\MSBuild" $env:SystemWorkingFolder\Gabriels.CRM.LeadManagement\Gabriels.CRM.LeadManagement.csproj /p:DeployOnBuild=true /p:PublishProfile="Local File System" /p:Configuration=$env:SystemBuildConfiguration /p:PublishUrl=$codePublishTempFolder /p:GenerateSerializationAssemblies=Off /v:minimal

	# check result
	if ($LastExitCode -ne 0) {
		Write-Host "`n`n>> Publish failed. Exit code: $LastExitCode`n`n" -ForegroundColor DarkRed
		exit $LastExitCode
	}

	# build path to zip file for the code
	$destinationZipFile = "$env:SystemArtifactsFolder\published_code.zip";

	# remove existing zip file - if any
	Remove-Item -Force $destinationZipFile -ErrorAction SilentlyContinue

	# zip report and add to artifacts path
	Add-Type -Assembly System.IO.Compression.FileSystem
	$compressionLevel = [System.IO.Compression.CompressionLevel]::Optimal
	[System.IO.Compression.ZipFile]::CreateFromDirectory($codePublishTempFolder, $destinationZipFile, $compressionLevel, $false)
}

Write-Host "`n`n>> Execution completed succesfully`n`n" -ForegroundColor DarkGreen