SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_BatchUpdateContactTag]
	--- 'praveen,ragul','229587,229930,230783,230850,230937','9B16B70D-0260-4914-9602-9DCCDBA56083' ,''
	@Tags INTTVP readonly
	,@IdContacts INTTVP readonly
	,@IdAppUserContext INT
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(50)
		,@MinId INT
		,@MaxId INT
		,@TagId INT
		,@MinIdCon INT
		,@MaxIdCon INT
		,@TempContact INT

	SELECT @IdAccountGroup = idaccountgroup
		,@IdAccount = [dbo].[Udf_crm_getprimaryaccount](idaccountgroup, idaccount)
		,@IdAgent = CASE 
			WHEN recordtype = 2
				THEN IdAgent
			ELSE NULL
			END
	FROM [vw_AppUser_AppUserContexts]
	WHERE IdAppUserContext = @IdAppUserContext

	CREATE TABLE #tag (
		idno INT IDENTITY
		,tagId VARCHAR(100)
		)

	INSERT INTO #tag (Tagid)
	SELECT value
	FROM @Tags

	CREATE TABLE #contact (
		idno INT IDENTITY
		,contact INT
		)

	INSERT INTO #contact (contact)
	SELECT value
	FROM @IdContacts

	IF EXISTS (
			SELECT 1
			FROM #tag
			)
	BEGIN
		SELECT @MinIdCon = Min(idno)
			,@MaxIdCon = Max(idno)
		FROM #contact

		WHILE @MinIdCon <= @MaxIdCon
		BEGIN
			SELECT @TempContact = contact
			FROM #contact
			WHERE idno = @MinIdCon

			SELECT @MinId = Min(idno)
				,@MaxId = Max(idno)
			FROM #tag

			WHILE @MinId <= @MaxID
			BEGIN
				SELECT @TagId = TagId
				FROM #tag
				WHERE idno = @MinId

				----UPDATE dbo.Contact SET TAG=CASE WHEN ISNULL(TAG,'')='' THEN @TagValue ELSE TAG+','+@TagValue END AS
				----WHERE IdAccountGroup=@IdAccountGroup AND IdAccount=@IdAccount AND IdAgent=ISNULL(@IdAgent,IdAgent)
				----AND (',' + @IdContacts + ',') LIKE ('%,' + CONVERT(VARCHAR, IdContact) + ',%') 
				----AND ISNULL(TAG,'') NOT LIKE '%'+@TagValue+'%' 
				IF EXISTS (
						SELECT 1
						FROM dbo.contacttag
						WHERE idcontact = @TempContact
							AND IdTag = @TagId
							AND active = 0
						)
					UPDATE contacttag
					SET active = 1
					WHERE idcontact = @TempContact
						AND IdTag = @TagId
						AND active = 0
				ELSE IF NOT EXISTS (
						SELECT 1
						FROM dbo.contacttag
						WHERE idcontact = @TempContact
							AND IdTag = @TagId
						)
					INSERT INTO contacttag (
						IdContact
						,IdTag
						,Active
						)
					VALUES (
						@TempContact
						,@TagId
						,1
						)

				UPDATE Contact
				SET DateModified = Getdate()
				WHERE IdContact = @TempContact
				
				SET @MinId = @MinId + 1
			END

			-------------------------------------------------------------------------------------------------------------------------
			-- Sync in ContactChangeLogs
			-------------------------------------------------------------------------------------------------------------------------
			INSERT INTO ContactChangeLogs(IdContact, [Action], [Source])
			SELECT @TempContact, 'update', 'usp_CRM_BatchUpdateContactTag'

			SET @MinIdCon = @MinIdCon + 1
		END
	END
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_BatchUpdateContactTag
	TO [crm]