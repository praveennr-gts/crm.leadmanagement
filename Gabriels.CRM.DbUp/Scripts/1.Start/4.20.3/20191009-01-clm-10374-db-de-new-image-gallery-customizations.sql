IF OBJECT_ID('Configuration_Files') IS NULL
BEGIN
CREATE TABLE dbo.Configuration_Files(
	IdWebsite INT,
	IdFileType INT,
	ShareAdminFiles BIT,
	ShareAdminTemplateStudioFiles BIT,
	ShareAdminChartFiles BIT,
	ShareAgentHeadShots BIT,
	ShareCompanyTagFiles BIT,
	AccountHierarchy NVARCHAR(200)
    )
END
GO

INSERT INTO dbo.Configuration_Files
SELECT A.IdWebsite,A.IdFileType,A.ShareAdminFiles,A.ShareAdminTemplateStudioFiles,A.ShareAdminChartFiles,A.ShareAgentHeadShots,A.ShareCompanyTagFiles, A.AccountHierarchy FROM
(
SELECT 0 IdWebsite ,10 IdFileType,1 ShareAdminFiles,0 ShareAdminTemplateStudioFiles, 1 ShareAdminChartFiles, 1 ShareAgentHeadShots,1 ShareCompanyTagFiles, 0 AS AccountHierarchy
UNION ALL
SELECT 0 IdWebsite ,20 IdFileType,1 ShareAdminFiles,0 ShareAdminTemplateStudioFiles, 1 ShareAdminChartFiles, 1 ShareAgentHeadShots,1 ShareCompanyTagFiles, 0 AS AccountHierarchy
UNION ALL
SELECT 526 IdWebsite ,10 IdFileType,1 ShareAdminFiles,1 ShareAdminTemplateStudioFiles, 1 ShareAdminChartFiles, 1 ShareAgentHeadShots,1 ShareCompanyTagFiles, 526 AS AccountHierarchy
UNION ALL
SELECT 526 IdWebsite ,20 IdFileType,1 ShareAdminFiles,1 ShareAdminTemplateStudioFiles, 1 ShareAdminChartFiles, 1 ShareAgentHeadShots,1 ShareCompanyTagFiles, 526 AS AccountHierarchy 
UNION ALL
SELECT 561 IdWebsite ,10 IdFileType,0 ShareAdminFiles,0 ShareAdminTemplateStudioFiles,0 ShareAdminChartFiles, 0 ShareAgentHeadShots,1 ShareCompanyTagFiles, 561 AS AccountHierarchy
UNION ALL
SELECT 561 IdWebsite ,20 IdFileType,0 ShareAdminFiles,0 ShareAdminTemplateStudioFiles,0 ShareAdminChartFiles, 0 ShareAgentHeadShots,1 ShareCompanyTagFiles, 561 AS AccountHierarchy  
)  A
LEFT JOIN dbo.Configuration_Files B ON A.IdWebsite = B.IdWebsite
AND A.IdFileType = B.IdFileType
WHERE B.IdFileType IS NULL
GO