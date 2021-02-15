SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE  OR ALTER PROCEDURE [dbo].[usp_CRM_UpdateLeadRoutingConfiguration] @IdAccountGroup INT
	,@IdAccount INT
	,@Active CHAR(1)
	,@RoutingMode INT
	,@RoutingAgentList NVarCharTVP ReadOnly
	,@DateModified DATETIME
	,@AuthenticationToken VARCHAR(500) = NULL --Only required for agent floor duty requests (should be agent's AuthenticationToken)
AS
BEGIN
	--07/15/15: CLM-1272 - Added logic to handle request for Floor Duty from an agent in RoutingMode 2
	----------------------------------------------------------------
	-- Temporary Variables
	----------------------------------------------------------------
	DECLARE @RoutingAgentList_Previous VARCHAR(4000)
		,@FloorDutyToken VARCHAR(25)
		,@UserName VARCHAR(300)
		,@IdAgent VARCHAR(50)
		,@NotificationEmail VARCHAR(4000)
		,@FormatRoutingAgentList VARCHAR(4000)

	SELECT @FormatRoutingAgentList = STUFF((
				SELECT ',' + Value
				FROM @RoutingAgentList
				WHERE ISNULL(Value, '') <> ''
				FOR XML PATH('')
				), 1, 1, '')

	----------------------------------------------------------------
	-- Identify User
	----------------------------------------------------------------
	SELECT @UserName = LTRIM(RTRIM(ISNULL(FirstName, '') + ' ' + ISNULL(LastName, '')))
		,@IdAgent = CASE 
			WHEN RecordType = 2
				THEN IdAgent
			ELSE NULL
			END
	FROM dbo.vw_AppUser_AppUserContexts
	WHERE IdAccountGroup = @IdAccountGroup
		AND IdAccount = @IdAccount
		AND AuthenticationToken = @AuthenticationToken

	----------------------------------------------------------------
	-- Get Previous RoutingAgentList
	----------------------------------------------------------------
	SELECT @RoutingAgentList_Previous = RoutingAgentList
	FROM dbo.Configuration_LeadRouting
	WHERE IdAccount = @IdAccount
		AND IdAccountGroup = @IdAccountGroup

	----------------------------------------------------------------
	-- Get Notification Email
	----------------------------------------------------------------
	SELECT @NotificationEmail = NotificationEmail
	FROM dbo.Configuration_Feature
	WHERE IdAccount = @IdAccount
		AND IdAccountGroup = @IdAccountGroup

	----------------------------------------------------------------
	-- Update Or Create Lead Routing Configuration For Client
	----------------------------------------------------------------
	--Configuration already exists and can be updated
	IF EXISTS (
			SELECT *
			FROM dbo.Configuration_LeadRouting
			WHERE IdAccount = @IdAccount
				AND IdAccountGroup = @IdAccountGroup
			)
	BEGIN
		UPDATE dbo.Configuration_LeadRouting
		SET Active = @Active
			,RoutingMode = @RoutingMode
			,RoutingAgentList = @FormatRoutingAgentList
			,DateModified = GETDATE()
			,ProcessingAgentList = @FormatRoutingAgentList
		WHERE IdAccount = @IdAccount
			AND IdAccountGroup = @IdAccountGroup
	END
			--Configuration needs to be newly added
	ELSE
	BEGIN
		INSERT INTO dbo.Configuration_LeadRouting (
			IdAccountGroup
			,IdAccount
			,Active
			,RoutingMode
			,RoutingAgentList
			,DateModified
			,ProcessingAgentList
			)
		VALUES (
			@IdAccountGroup
			,-- IdAccountGroup - int
			@IdAccount
			,-- IdAccount - int
			@Active
			,-- Active - char(1)
			@RoutingMode
			,-- RoutingMode - int
			@FormatRoutingAgentList
			,-- RoutingAgentList - varchar(4000)
			GETDATE()
			,@FormatRoutingAgentList -- ProcessingAgentList - varchar(4000)
			)
	END

	----------------------------------------------------------------
	-- Update Floor Duty
	----------------------------------------------------------------
	--The configuration is set to Round Routing Floor Duty
	IF @RoutingMode = 2
	BEGIN
		--Get the token for the current shift
		SELECT @FloorDutyToken = FloorDutyToken
		FROM dbo.Configuration_LeadRouting_FloorDuty
		WHERE IdAccountGroup = @IdAccountGroup
			AND IdAccount = @IdAccount
			AND GETDATE() >= StartDate
			AND GETDATE() < EndDate

		--Shift exists at current time
		IF ISNULL(@FloorDutyToken, '') <> ''
		BEGIN
			--Log RoutingAgentList changes to Floor Duty
			INSERT INTO dbo.Log_LeadRouting_FloorDutyRequest (
				LogTime
				,IdLeadRoutingFloorDuty
				,IdAccountGroup
				,IdAccount
				,FloorDutyToken
				,FloorDutyDesc
				,StartDate
				,EndDate
				,FreezeRouting
				,RoutingAgentList_Previous
				,RoutingAgentList_New
				,IdAgent
				,Comments
				)
			SELECT LogTime = GETDATE()
				,IdLeadRoutingFloorDuty
				,IdAccountGroup
				,IdAccount
				,FloorDutyToken
				,FloorDutyDesc
				,StartDate
				,EndDate
				,FreezeRouting
				,RoutingAgentList_Previous = RoutingAgentList
				,RoutingAgentList_New = @FormatRoutingAgentList
				,IdAgent = @IdAgent
				,Comments = CASE 
					WHEN ISNULL(@IdAgent, '') <> ''
						THEN @UserName + ' requested floor duty'
					WHEN ISNULL(@UserName, '') <> ''
						THEN @UserName + ' updated lead routing configuration'
					ELSE 'Lead routing configuration updated'
					END
			FROM Configuration_LeadRouting_FloorDuty
			WHERE FloorDutyToken = @FloorDutyToken
				AND ISNULL(RoutingAgentList, '') <> ISNULL(@FormatRoutingAgentList, '')

			--Update current shift if the RoutingAgentList changes
			UPDATE Configuration_LeadRouting_FloorDuty
			SET RoutingAgentList = @FormatRoutingAgentList
			WHERE FloorDutyToken = @FloorDutyToken
				AND ISNULL(RoutingAgentList, '') <> ISNULL(@FormatRoutingAgentList, '')
		END

		--Sent notification to admin if an agent requested floor duty
		IF ISNULL(@NotificationEmail, '') <> ''
			AND ISNULL(@IdAgent, '') <> ''
		BEGIN
			INSERT INTO dbo.Queue_Email (
				FromAddress
				,ReplyToAddress
				,ToAddress
				,CCAddress
				,BCCAddress
				,[Subject]
				,Body
				,Headers
				,Attachments
				,DateCreated
				)
			SELECT FromAddress = 'Lead Routing Notification <crm@gabriels.net>'
				,ReplyToAddress = ''
				,ToAddress = 'Info@WaterPointe.com'
				,CCAddress = ''
				,BCCAddress = 'praveen@gabriels.net,ragul@gabriels.net,saranraj@gabriels.net,vinoth@gabriels.net'
				,[Subject] = 'Floor Duty Request'
				,Body = @UserName + ' has requested floor duty. It is automatically approved.'
				,Headers = ''
				,Attachments = ''
				,DateCreated = GETDATE()
		END
	END
END
GO

GRANT EXEC
	ON [dbo].usp_CRM_UpdateLeadRoutingConfiguration
	TO [crm]