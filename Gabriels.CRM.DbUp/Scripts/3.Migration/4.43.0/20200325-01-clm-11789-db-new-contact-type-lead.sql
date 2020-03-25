INSERT INTO Contact_ContactTypes (
	[Name]
	,[Key]
	)
SELECT A.[Name]
	,A.[Key]
FROM (
	SELECT 'New Lead' [Name]
		,dbo.fn_GenerateSlug('New Lead') [Key]
	) A
LEFT JOIN Contact_ContactTypes B ON A.[Name] = B.[Name]
WHERE B.[Name] IS NULL

INSERT INTO Configuration_Website_ContactTypes (
	IdWebsite
	,IdContactType
	,[Name]
	,[Enabled]
	)
SELECT 526
	,CW.IdContactType
	,CW.[Name]
	,1
FROM Contact_ContactTypes CW
LEFT JOIN Configuration_Website_ContactTypes CT ON CW.IdContactType = CT.IdContactType
	AND CT.IdWebsite = 526
WHERE CW.[Name] = 'New Lead'
	AND CT.IdWebsite IS NULL

DECLARE @IdContactType INT

SELECT @IdContactType = IdContactType
FROM Configuration_Website_ContactTypes
WHERE IdWebsite = 526
	AND Name = 'New Lead'

INSERT INTO Configuration_LeadConversion_ContactTypes
SELECT RegionIdWebsite
	,NULL
	,@IdContactType
	,0
FROM Configuration_CorpRegionWebsiteMapping CR
LEFT JOIN Configuration_LeadConversion_ContactTypes CL ON CR.RegionIdWebsite = CL.IdWebsite
WHERE CL.IdWebsite IS NULL

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM [Permissions]
		WHERE [Key] = 'view-newly-added-lead-option'
		)
	INSERT INTO [Permissions] (
		[Key]
		,PermissionName
		,Category
		,IsRoleSpecific
		)
	SELECT 'view-newly-added-lead-option'
		,'view Newly Added Lead Option'
		,'Contacts'
		,1

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM Roles R
INNER JOIN Permissions P ON P.[Key] = 'view-newly-added-lead-option'
LEFT JOIN RolePermissions RP ON RP.IdPermission = P.IdPermission
	AND RP.IdRole = R.IdRole
WHERE R.IdWebsite = 526
	AND R.RoleName IN (
		'City Realty Consultant'
		,'City Realty Manager'
		,'Clearing Center Consultant'
		,'Clearing Center Manager'
		)
	AND RP.IdRole IS NULL
GO


GO
