
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_ConvertContactToLead') IS NOT NULL
    DROP PROCEDURE usp_CRM_ConvertContactToLead
GO

CREATE PROCEDURE [dbo].[usp_CRM_ConvertContactToLead]
	@AuthenticationToken VARCHAR(500),
	@IdContact AS INT,
	@ContactTypes ContactTypeTVP readonly
AS
BEGIN
	DECLARE @IdAccount INT
	DECLARE @IdAccountGroup INT
	DECLARE @IdAgent VARCHAR(50)
	
	SELECT
		@IdAccount = IdAccount,
		@IdAccountGroup = IdAccountGroup,
		@IdAgent = CASE WHEN RecordType = 2 THEN IdRecord ELSE NULL END
	FROM dbo.AppUser
	WHERE AuthenticationToken = @AuthenticationToken
	
	SET	@IdAccount = [dbo].[udf_CRM_GetPrimaryAccount](@IdAccountGroup,@IdAccount) 
		
				
	IF @IdAccount IS NOT NULL
		BEGIN
			
			DECLARE @ErrorMessage AS VARCHAR(4000)
			DECLARE @IdLead AS INT
			
			
			IF EXISTS (SELECT *
						FROM dbo.Contact
						WHERE IdContact = @IdContact AND ISNULL(IdParentContact,0) = 0 AND Active = 1 AND (IdAccount = @IdAccount OR @IdAccount = 0) AND IdAccountGroup = @IdAccountGroup)
				BEGIN
					SELECT @IdLead = IdLead
					FROM dbo.Lead
					WHERE IdContact = @IdContact AND IdLeadStatus > 0
					
					
					IF (@IdLead IS NULL)
						BEGIN
							INSERT INTO dbo.Lead
									( IdWebsite ,
									  IdContact ,
									  IdUser ,
									  IdLeadStatus ,
									  IdLeadType
									)
							VALUES  ( 0 , -- IdWebsite - int
									  @IdContact , -- IdContact - int
									  0 , -- IdUser - int
									  10 , -- IdLeadStatus - int
									  10  -- IdLeadType - int
									)
							        
							SET @IdLead = SCOPE_IDENTITY()


							EXEC usp_CRM_AppendLeadActivity
								@IdLead = @IdLead,
								@IdLeadContact = @IdContact,
								@ActivityType = 1000,
								@IdAgent = '',
								@IdRecord = '',
								@Comments = 'AUTO CONTACT CONVERT',
								@IdContact = @IdContact

							Insert into ContactTypes(IdContact,IdContactType)
							Select @IdContact,IdContactType
							FROM @ContactTypes

						END
					
					IF (@IdLead IS NOT NULL) AND (@IdAccountGroup = 514)
						UPDATE Lead
						SET IdLeadStatus = 10
						WHERE IdLead = @IdLead AND IdContact = @IdContact AND IdLeadStatus = 10010 --Confirm that this used to be a BHHS Contact

					-------------------------------------------------------------------------------------------------------------------------
					-- Sync in ContactChangeLogs
					-------------------------------------------------------------------------------------------------------------------------
					INSERT INTO ContactChangeLogs(IdContact, [Action], [Source])
					SELECT @IdContact, 'update', 'usp_CRM_ConvertContactToLead'
				END
			ELSE
				BEGIN
					SET @ErrorMessage = 'No Contact Found'
				END
		END 	
	
	IF @IdLead IS NULL
		BEGIN
			SELECT -1 AS IdLead, @ErrorMessage AS ErrorMessage
		END
	ELSE
		BEGIN
			SELECT @IdLead AS IdLead, '' AS ErrorMessage
		END
END
GO


GRANT EXEC ON [dbo].usp_CRM_ConvertContactToLead TO [crm]


