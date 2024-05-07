SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE
	OR

ALTER PROCEDURE  [dbo].[usp_Refresh_WFP_Agents_Tag]
AS
BEGIN
	
		DECLARE @IdTag INT
			,@IdContact INT
			,@MinId INT
			,@MaxId INT
			,@Firstname VARCHAR(300)
			,@Lastname VARCHAR(300)
			,@AgentEmail VARCHAR(300)
			,@IdAccountGroup INT
			,@IdAccount INT
			,@AccountHierarchy NVARCHAR(400)

		SET @IdAccount = 1
		SET @IdAccountGroup = 756
		SET @AccountHierarchy = '756/756/1'
		SET @IdTag = (
				SELECT IdTag
				FROM Configuration_Tags
				WHERE IdAccountGroup = 756
					AND Name = 'WFP Off Market Email - Agent'
					AND IdAccount = 1
				)

		DROP TABLE IF EXISTS #NewAgents
		DROP TABLE IF EXISTS #TotalAgents
		DROP TABLE IF EXISTS #CurrentAgentContacts
		DROP TABLE IF EXISTS #NewContacts
		DROP TABLE IF EXISTS #DeletedContacts
				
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
			WHERE IdAccountGroup = 756
				AND IdAgent NOT LIKE '%aux%'
				AND CodeAgentType <> 9
				AND ISNULL(AgentEmail,'') <> ''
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
			AND a.IdAccountGroup = @IdAccountGroup
			AND a.IdAccount = @IdAccount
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
			,'usp_Refresh_WFP_Agents_Tag'
			,GETDATE()
		FROM #DeletedContacts

		IF EXISTS (
				SELECT 1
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
					,@IdAccount
					,@IdAccountGroup
					,@AgentEmail
					,NULL
					,NULL
					,GETDATE()
					,1
					,1
					,GETDATE()
					,@Firstname
					,@Lastname
					,@AccountHierarchy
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
			,'usp_Refresh_WFP_Agents_Tag'
			,GETDATE()
		FROM #NewAgents

END
GO

GRANT EXEC
	ON [dbo].usp_Refresh_WFP_Agents_Tag
	TO [crm]