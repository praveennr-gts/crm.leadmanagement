SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_CancelLeadRouting') IS NOT NULL
	DROP PROCEDURE usp_Utility_CancelLeadRouting
GO

CREATE PROCEDURE [dbo].[usp_Utility_CancelLeadRouting] @IdLead INT
	,@Comments VARCHAR(MAX) = NULL
AS
BEGIN
	----------------------------------------------------------------------------------------
	-- Temporary Variables
	----------------------------------------------------------------------------------------
	DECLARE @IdContact INT;

	----------------------------------------------------------------------------------------
	-- Cancel Lead Routing
	----------------------------------------------------------------------------------------
	--Lead Routing is occurring for this Lead
	IF EXISTS (
			SELECT *
			FROM dbo.Process_LeadRouting
			WHERE IdLead = @IdLead
			)
	BEGIN
		--Archive
		INSERT INTO dbo.Archive_LeadRouting (
			IdLead
			,LastActivated
			,VerificationCode
			,NotifiedAgentList
			,LatestNotifiedAgent
			)
		SELECT IdLead
			,GETDATE()
			,VerificationCode
			,NotifiedAgentList
			,LatestNotifiedAgent
		FROM Process_LeadRouting
		WHERE IdLead = @IdLead

		--Remove From Lead Routing
		DELETE
		FROM dbo.Process_LeadRouting
		WHERE IdLead = @IdLead

		--Get IdContact
		SELECT @IdContact = IdContact
		FROM dbo.Lead
		WHERE IdLead = @IdLead

		--Get IdContact
		SET @Comments = COALESCE(NULLIF(@Comments, ''), 'Automated Lead Routing Canceled.');

		--Record Lead Routing Canceled Activity
		EXEC usp_CRM_AppendLeadActivity @IdLead = @IdLead
			,@IdLeadContact = @IdContact
			,@ActivityType = 1130
			,@IdAgent = ''
			,@IdRecord = ''
			,@Comments = @Comments
			,@IdContact = @IdContact

		--Send Routing Ended Notification
		INSERT INTO dbo.Queue_EmailNotification (
			IdNotificationType
			,IdLead
			,IdShowingEvent
			,IdListingAgent
			,Comments
			,ProcessStatus
			)
		SELECT IdNotificationType = 22
			,--Lead Routing Confirmation
			IdLead = @IdLead
			,IdShowingEvent = NULL
			,IdListingAgent = NULL
			,Comments = @Comments
			,ProcessStatus = (
				SELECT IdEmailProcessStatus
				FROM Configuration_EmailProcessStatus
				WHERE [NAME] = 'ReadyToProcess'
				)

		DECLARE @IdNotificationEmail INT = SCOPE_IDENTITY();

		EXEC usp_CRM_Redis_AddNotification @IdNotificationEmail
	END
END
GO

GRANT EXEC
	ON [dbo].usp_Utility_CancelLeadRouting
	TO [crm]