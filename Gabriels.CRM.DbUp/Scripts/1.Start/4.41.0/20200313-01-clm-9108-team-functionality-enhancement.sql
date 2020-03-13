IF OBJECT_ID('Configuration_Teams') IS NULL
BEGIN
	CREATE TABLE [dbo].[Configuration_Teams] (
		[IdAccountGroup] INT NOT NULL
		,[IdTeam] NVARCHAR(400) NOT NULL
		,[DisableSync] BIT
		)

	ALTER TABLE Configuration_Teams ADD CONSTRAINT [PK_Configuration_Teams] PRIMARY KEY CLUSTERED (
		[IdAccountGroup]
		,[IdTeam]
		)

	EXEC (
			'
	INSERT INTO Configuration_Teams(IdAccountGroup,IdTeam,[DisableSync])
	SELECT IdAccountGroup, IdTeam,1 FROM Team WHERE IdAccountGroup = 526 AND [Name] IN(''City Realty Consultant'',''City Realty Manager'',''DE Clearing Center Consultant'',''DE Clearing Center Manager'')
	UNION 
	SELECT IdAccountGroup, IdTeam,1 FROM Team WHERE IdAccountGroup = 434 AND Active = ''Y''
	'
			)
END
GO

