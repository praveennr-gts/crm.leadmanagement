
/****** Object:  StoredProcedure [dbo].[usp_CRM_DeleteContact]    Script Date: 5/22/2018 1:44:02 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


IF OBJECT_ID('usp_CRM_DeleteContact') IS NOT NULL
    DROP PROCEDURE usp_CRM_DeleteContact
GO


CREATE PROCEDURE [dbo].[usp_CRM_DeleteContact]
	@IdContact INT
AS
BEGIN

	--------------------------------------
	-- Deactivate Contact & Lead
	--------------------------------------

	DECLARE @IdLead INT
	
	SELECT @IdLead = IdLead
	FROM dbo.Lead
	WHERE IdContact = @IdContact
	
	UPDATE dbo.Lead
	SET IdLeadStatus = -10
	WHERE IdLead = @IdLead
	
	UPDATE dbo.Contact
	SET Active = 0, 
	DateModified = GETDATE()
	WHERE IdContact = @IdContact

	Update CalendarEvent set IdEventStatus=-10 where IdLead=@IdLead	

	Delete from ContactListings  Where IdContact=@IdContact

	Delete from ContactPhones  Where IdContact=@IdContact

	Delete from ContactEmails   Where IdContact=@IdContact

	Delete from ContactAddresses   Where IdContact=@IdContact


	Delete from ContactFamilyMembers   Where IdContact=@IdContact

	Delete from ContactFamilyMembers   Where IdContact=@IdContact







	--------------------------------------
	-- Update Signature
	--------------------------------------

	--DECLARE @IdAccountGroup INT,
	--		@IdAccount INT,
	--		@IdAgent VARCHAR(50)
	
	--SELECT
	--	@IdAccountGroup	= IdAccountGroup,
	--	@IdAccount		= IdAccount,
	--	@IdAgent		= IdAgent
	--FROM dbo.Contact
	--WHERE IdContact = @IdContact


	--IF (@IdAccountGroup IS NOT NULL
	--		AND @IdAccount IS NOT NULL)
	--	BEGIN

	--		--Update four related signatures (Lead + Agent, Lead + No Agent, Contact + Agent, Contact + No Agent)
	--		DECLARE @IdAccountGroupList VARCHAR(MAX) = CONVERT(VARCHAR,@IdAccountGroup)
	--													+ REPLICATE('^' + CONVERT(VARCHAR,@IdAccountGroup),3),
	--				@IdAccountList VARCHAR(MAX) = CONVERT(VARCHAR,@IdAccount)
	--												+ REPLICATE('^' + CONVERT(VARCHAR,@IdAccount),3),
	--				@IdAgentList VARCHAR(MAX) = ISNULL(@IdAgent,'') + '^^' + ISNULL(@IdAgent,'') + '^',
	--				@IdCacheTypeList VARCHAR(MAX) = '100^100^200^200',
	--				@SignatureList VARCHAR(MAX) = CONVERT(VARCHAR(100),NEWID())
	--												+ '^' + CONVERT(VARCHAR(100),NEWID())
	--												+ '^' + CONVERT(VARCHAR(100),NEWID())
	--												+ '^' + CONVERT(VARCHAR(100),NEWID())


	--		EXEC usp_Utility_UpdateCacheSignatureList
	--				@IdAccountGroupList = @IdAccountGroupList,
	--				@IdAccountList = @IdAccountList,
	--				@IdAgentList = @IdAgentList,
	--				@IdCacheTypeList = @IdCacheTypeList,
	--				@SignatureList = @SignatureList

	--	END 


END
GO

GRANT EXEC ON [dbo].[usp_CRM_DeleteContact] TO [crm]


