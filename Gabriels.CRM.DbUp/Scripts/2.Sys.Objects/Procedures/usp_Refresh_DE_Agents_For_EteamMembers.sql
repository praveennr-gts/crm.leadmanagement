SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Refresh_DE_Agents_For_EteamMembers]
AS
BEGIN
	DECLARE @IdTag INT
		,@IdContact INT
		,@MinId INT
		,@MaxId INT
		,@Firstname VARCHAR(300)
		,@Lastname VARCHAR(300)
		,@AgentEmail VARCHAR(300)

	SET @IdTag = (
			SELECT IdTag
			FROM Configuration_Tags
			WHERE IdAccountGroup = 526
				AND Name = 'All DE Agents'
				AND IsCompanySendOnly = 1
				AND IsRoleTag = 1
			)

	DROP TABLE IF EXISTS #NewAgents
	DROP TABLE IF EXISTS #TotalAgents
	DROP TABLE IF EXISTS #CurrentAgentContacts
	DROP TABLE IF EXISTS #NewContacts
	DROP TABLE IF EXISTS #DeletedContacts
	DROP TABLE IF EXISTS #EteamMembers
	
		SELECT DISTINCT A.IdAppUser
			,A.IdAccountGroup
			,A.IdAccount
			,CASE 
				WHEN A.RecordType = 2
					THEN A.IdAgent
				ELSE NULL
				END AS IdAgent
			,CASE 
				WHEN C.RoleName IN (
						'City Realty Manager'
						,'City Realty Consultant'
						)
					THEN 'city-realty'
				ELSE 'clearing-center'
				END AS AssignmentType
			,CASE 
				WHEN A.RecordType = 3
					THEN A.AccountHierarchy
				ELSE NULL
				END AS AccountHierarchy
		INTO #EteamMembers
		FROM vw_AppUser_AppUserContexts A
		INNER JOIN AppUser_Context_Roles B ON A.IdAppUserContext = B.IdAppUserContext
		INNER JOIN Roles C ON B.IdRole = C.IdRole
		WHERE A.IdAccountGroup = 526
			AND C.IdWebsite = 526
			AND C.RoleName IN (
				'City Realty Manager'
				,'Clearing Center Manager'
				,'City Realty Consultant'
				,'Clearing Center Consultant'
				)
			AND A.Active = 'Y'

	CREATE TABLE #NewAgents (
		Id INT Identity(1, 1)
		,AgentNameFirst VARCHAR(300)
		,AgentNameLast VARCHAR(300)
		,AgentEmail VARCHAR(300)
		,IdContact INT
		);

	WITH CTE
	AS (
		SELECT DISTINCT AgentNameFirst
			,AgentNameLast
			,AgentEmail
			,ROW_NUMBER() OVER (
				PARTITION BY AgentEmail ORDER BY AgentEmail
				) RR
		FROM Cache_Agent
		WHERE IdAccountGroup = 526
			AND IdAgent NOT LIKE '%aux%'
			AND CodeAgentType <> 9
			AND AgentEmail LIKE '%@elliman.com%'
			AND ISNULL(AgentEmail, '') <> ''
		)
	SELECT AgentNameFirst
		,AgentNameLast
		,AgentEmail
	INTO #TotalAgents
	FROM CTE
	WHERE RR = 1

	SELECT DISTINCT a.Idcontact
		,b.Email
	INTO #CurrentAgentContacts
	FROM Contact a WITH (NOLOCK)
	INNER JOIN ContactEmails b WITH (NOLOCK) ON a.IdContact = b.IdContact
	INNER JOIN ContactTag c WITH (NOLOCK) ON a.Idcontact = c.IdContact
	WHERE a.Active = 1
		AND ISNULL(a.IdAgent, '') = ''
		AND a.IdAccountGroup = 526
		AND a.IdAccount = 1
		AND c.IdTag = @IdTag
		AND c.Active = 1

	SELECT a.*
	INTO #DeletedContacts
	FROM #CurrentAgentContacts a
	LEFT JOIN #TotalAgents b ON a.Email = b.AgentEmail
	WHERE b.AgentEmail IS NULL

	SELECT a.*
	INTO #NewContacts
	FROM #TotalAgents a
	LEFT JOIN #CurrentAgentContacts b ON a.AgentEmail = b.Email
	WHERE b.Email IS NULL

	INSERT INTO #NewAgents (
		AgentNameFirst
		,AgentNameLast
		,AgentEmail
		)
	SELECT AgentNameFirst
		,AgentNameLast
		,AgentEmail
	FROM #NewContacts

	INSERT INTO ContactChangeLogs (
		IdContact
		,[Action]
		,IsProcessed
		,[Source]
		,DateCreated
		)
	SELECT IdContact
		,'delete'
		,0
		,'usp_Refresh_DE_Agents_For_EteamMembers'
		,GETDATE()
	FROM #DeletedContacts

	IF EXISTS (
			SELECT TOP 1 1
			FROM #NewAgents
			)
	BEGIN
		SET @MinId = 1
		SET @MaxId = (
				SELECT MAX(Id)
				FROM #NewAgents
				)

		WHILE (@MinId <= @MaxId)
		BEGIN
			SET @Firstname = (
					SELECT AgentNameFirst
					FROM #NewAgents
					WHERE Id = @MinId
					)
			SET @Lastname = (
					SELECT AgentNameLast
					FROM #NewAgents
					WHERE Id = @MinId
					)
			SET @AgentEmail = (
					SELECT AgentEmail
					FROM #NewAgents
					WHERE Id = @MinId
					)

			INSERT INTO Contact (
				IdParentContact
				,IdContactGroup
				,IdAgent
				,IdAccount
				,IdAccountGroup
				,Email
				,Phone
				,Extrainfo
				,Datecreated
				,Active
				,SubscribedToEmails
				,DateModified
				,Firstname
				,Lastname
				,AccountHierarchy
				,IdContactStatus
				)
			SELECT 0
				,NULL
				,''
				,1
				,526
				,@AgentEmail
				,NULL
				,NULL
				,GETDATE()
				,1
				,1
				,GETDATE()
				,@Firstname
				,@Lastname
				,'526/526/1'
				,10

			SET @IdContact = SCOPE_IDENTITY()

			INSERT INTO Lead (
				IdWebsite
				,IdContact
				,IdUser
				,IdLeadStatus
				,IdLeadtype
				,DateLastActive
				,LeadFlag
				,Referral
				,DateAssigned
				)
			SELECT 0
				,@IdContact
				,0
				,10
				,40
				,GETDATE()
				,'Company Lead'
				,NULL
				,NULL

			INSERT INTO ContactEmails (
				Idcontact
				,Email
				,Verified
				,[Primary]
				)
			SELECT @IdContact
				,@AgentEmail
				,0
				,1

			INSERT INTO ContactTag (
				IdContact
				,Tag
				,Active
				,IdTag
				)
			SELECT @IdContact
				,NULL
				,1
				,@IdTag

			INSERT INTO ContactSecondaryOwners (
				IdContact
				,IdAppUser
				,IdAccountGroup
				,IdAccount
				,IdAgent
				,AssignmentType
				,AccountHierarchy
				)
			SELECT @IdContact
				,IdAppUser
				,IdAccountGroup
				,IdAccount
				,IdAgent
				,AssignmentType
				,AccountHierarchy
			FROM #EteamMembers

			UPDATE #NewAgents
			SET IdContact = @IdContact
			WHERE Id = @MinId

			SET @MinId = @MinId + 1
		END
	END

	INSERT INTO ContactChangeLogs (
		IdContact
		,[Action]
		,IsProcessed
		,[Source]
		,DateCreated
		)
	SELECT IdContact
		,'insert'
		,0
		,'usp_Refresh_DE_Agents_For_EteamMembers'
		,GETDATE()
	FROM #NewAgents
END

GRANT EXEC
	ON usp_Refresh_DE_Agents_For_EteamMembers
	TO crm