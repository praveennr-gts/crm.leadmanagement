SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_RefreshCRESTContactGroup_ListSIR') IS NOT NULL
	DROP PROCEDURE usp_Utility_RefreshCRESTContactGroup_ListSIR
GO

CREATE PROCEDURE [dbo].[usp_Utility_RefreshCRESTContactGroup_ListSIR]
AS
BEGIN
	DECLARE @IdContact INT
		,@IdTag INT
	DECLARE @IdContactIds TABLE (IdContact INT)

	SELECT @IdTag = IdTag
	FROM Configuration_Tags
	WHERE IdAccountGroup = 10
		AND IdAccount = 601
		AND NAME = 'CREST'
		AND IsCompanySendOnly = 1

	UPDATE a
	SET a.Active = 0
	FROM dbo.Contact a
	INNER JOIN ContactTag b ON a.IdContact = b.IdContact
		AND b.IdTag = @IdTag
	INNER JOIN ContactEmails c ON a.IdContact = c.IdContact
		AND c.[Primary] = 1
	WHERE a.IdAccountGroup = 10
		AND a.IdAccount = 601
		AND c.Email NOT IN (
			SELECT DISTINCT AgentEmail
			FROM dbo.Cache_Agent
			WHERE Idwebsite = 479
			)
		AND a.Active = 1

	INSERT INTO dbo.Contact (
		IdAgent
		,IdAccount
		,IdAccountGroup
		,FirstName
		,LastName
		,ExtraInfo
		,DateCreated
		,Active
		,IdParentContact
		,SubscribedToEmails
		)
	OUTPUT INSERTED.IdContact
	INTO @IdContactIds
	SELECT ''
		,-- IdAgent - varchar(50)
		601
		,-- IdAccount - int
		10
		,-- IdAccountGroup - int
		ISNULL(AgentNameFirst,'')
		,ISNULL(AgentNameLast,'')
		,-- Name - nvarchar(100)
		''
		,-- ExtraInfo - varchar(max)
		GETDATE()
		,-- DateCreated - datetime
		1
		,-- Active - char(1)
		0
		,-- IdParentContact - int
		--'' , -- Tag - varchar(max)
		1 -- IdEmailPreference - int
	FROM dbo.Cache_Agent
	WHERE Idwebsite = 479
		AND AgentEmail NOT IN (
			SELECT DISTINCT c.Email
			FROM dbo.Contact a
			INNER JOIN ContactTag b ON a.IdContact = b.IdContact
				AND b.IdTag = @IdTag
			INNER JOIN ContactEmails c ON a.IdContact = c.IdContact
				AND c.[Primary] = 1
			WHERE IdAccountGroup = 10
				AND IdAccount = 601
				AND a.Active = 1
			)

	INSERT INTO ContactTag (
		IdContact
		,IdTag
		,Active
		)
	SELECT IdContact
		,@IdTag
		,1
	FROM @IdContactIds
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_RefreshCRESTContactGroup_ListSIR
	TO [crm]
