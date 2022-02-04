SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_Utility_SMSAcknowledgeLeadRouting]
	@MessageSid VARCHAR(50),
	@AccountSid VARCHAR(50),
	@MessageServiceSid VARCHAR(50),
	@From VARCHAR(50),
	@To VARCHAR(50),
	@Body VARCHAR(MAX)
AS
BEGIN
	DECLARE @IdAccountGroup INT
	DECLARE @IdAccount INT
	DECLARE @FromIdAgent VARCHAR(50),
	@IdLead INT	
	
	SELECT @IdAccountGroup = IdAccountGroup,
	@IdAccount = IdAccount 
	FROM dbo.Configuration_TwilioSMSService 
	WHERE TwilioAccountSID = @AccountSid	

	SELECT @FromIdAgent = IdAgent FROM [vw_AppUser_AppUserContexts]
	WHERE RecordType = 2
	AND IdAccountGroup = @IdAccountGroup 
	AND dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = @IdAccount
	AND dbo.udf_FormatPhoneNumber(PrimaryPhone) = @From
	
	IF @FromIdAgent IS NULL
		SELECT @FromIdAgent = IdAgent FROM dbo.Cache_Agent
		WHERE IdAccountGroup = @IdAccountGroup 
		AND dbo.udf_FormatPhoneNumber(AgentPhoneMobile) = @From

	IF @FromIdAgent IS NOT NULL
		AND @Body = 'YES' 
	BEGIN
		DECLARE @VerificationCode VARCHAR(4000) 

		-- acknolwedge the latest notification
		SELECT @VerificationCode = VerificationCode,@IdLead=IdLead
		FROM dbo.Process_LeadRouting
		WHERE LatestNotifiedAgent = @FromIdAgent
		ORDER BY LastActivated DESC

		SET @VerificationCode = @VerificationCode + '~' + @FromIdAgent

		IF @VerificationCode IS NOT NULL
			EXEC dbo.usp_Notification_AcknowledgeLeadRouting 
				@VerificationCode = @VerificationCode -- varchar(4000)
	END

	IF @VerificationCode IS NOT NULL
	SELECT @IdAccountGroup as IdAccountGroup,@IdAccount as IdAccount,@IdLead as IdLead,
	'Claimed! You''ll receive lead contact information and inquiry detail shortly.' as ResultMessage
	ELSE
	SELECT @IdAccountGroup as IdAccountGroup,@IdAccount as IdAccount,-1 as IdLead,
	'Oops, you missed the lead! Try to be a bit faster next time?' as ResultMessage

		   
END
GO
GRANT EXEC ON dbo.usp_Utility_SMSAcknowledgeLeadRouting TO crm