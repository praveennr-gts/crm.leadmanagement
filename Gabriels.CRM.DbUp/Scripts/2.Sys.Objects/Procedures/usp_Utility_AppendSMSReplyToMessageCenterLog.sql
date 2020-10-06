SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_Utility_AppendSMSReplyToMessageCenterLog') IS NOT NULL
	DROP PROCEDURE usp_Utility_AppendSMSReplyToMessageCenterLog
GO

CREATE PROCEDURE [dbo].[usp_Utility_AppendSMSReplyToMessageCenterLog]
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
	DECLARE @FromIdAgent VARCHAR(50)	
	
	SELECT @IdAccountGroup = IdAccountGroup,
	@IdAccount = IdAccount 
	FROM dbo.Configuration_TwilioSMSService 
	WHERE TwilioAccountSID = @AccountSid	
	
	SELECT @FromIdAgent = IdAgent 
	FROM dbo.Cache_Agent
	WHERE IdAccountGroup = @IdAccountGroup AND dbo.udf_FormatPhoneNumber(AgentPhoneMobile) = @From -- Assume the agent number format is standard +1xxxxxxxxxx		

	IF @FromIdAgent IS NULL
		SELECT @FromIdAgent = IdAgent
		FROM dbo.vw_AppUser_AppUserContexts
		WHERE IdAccountGroup = @IdAccountGroup AND dbo.udf_FormatPhoneNumber(ContactMobile) = @From
	
	Print @IdAccountGroup
	Print @IdAccount
	Print @FromIdAgent

	INSERT INTO dbo.Log_MessageCenter
	        ( IdAccountGroup ,
	          IdAccount ,
	          FromIdAgent ,
	          ToIdAgent ,
	          Body ,
	          MessageVia ,
	          DateCreated
	        )
	VALUES  ( @IdAccountGroup , -- IdAccountGroup - int
	          @IdAccount , -- IdAccount - int
	          ISNULL(@FromIdAgent, '[NO/MATCH]'), -- FromIdAgent - varchar(50) --Different from Admin
	          '' , -- ToIdAgent - varchar(50) -- Leave Empty for group reply
	          '[' + @From + ']' + @Body , -- Body - varchar(max)
	          20, -- MessageVia - int
	          GETDATE()
	        )
END	

GO

GRANT EXEC
	ON [dbo].usp_Utility_AppendSMSReplyToMessageCenterLog
	TO [crm]