INSERT INTO Contact_ContactTypes (
	[Name]
	,[Key]
	,LeadType
	)
SELECT A.[Name]
	,A.[Key]
	,A.LeadType
FROM (
	SELECT 'My Elliman' [Name]
		,dbo.fn_GenerateSlug('My Elliman') [Key]
		,'My Elliman' LeadType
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
WHERE CW.[Name] = 'My Elliman'
	AND CT.IdWebsite IS NULL

IF NOT EXISTS (
		SELECT TOP 1 1
		FROM [Permissions]
		WHERE [Key] = 'view-my-elliman-users'
		)
	INSERT INTO [Permissions] (
		[Key]
		,PermissionName
		,Category
		,IsRoleSpecific
		)
	SELECT 'view-my-elliman-users'
		,'View My Elliman Users'
		,'Contacts'
		,1

INSERT INTO RolePermissions (
	IdRole
	,IdPermission
	)
SELECT R.IdRole
	,P.IdPermission
FROM Roles R
INNER JOIN Permissions P ON P.[Key] = 'view-my-elliman-users'
LEFT JOIN RolePermissions RP ON RP.IdPermission = P.IdPermission
	AND RP.IdRole = R.IdRole
WHERE R.IdWebsite = 526
	AND R.RoleName IN ('Clearing Center Manager')
	AND RP.IdRole IS NULL

DECLARE @IdContactType INT

SELECT @IdContactType = IdContactType
FROM Configuration_Website_ContactTypes
WHERE [Name] = 'My Elliman'

UPDATE Configuration_MyPortfolioUsers
SET IdContactType = @IdContactType
WHERE IdWebsite = 526
GO
