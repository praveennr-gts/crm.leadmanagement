SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_BatchUpdateContactFlag] 
	@Flags NVarCharTVP readonly
	,@IdContacts INTTVP readonly
	,@IdAppUserContext INT
AS
BEGIN
	DECLARE @IdAccountGroup INT
		,@IdAccount INT
		,@IdAgent VARCHAR(50)
		,@MinId INT
		,@MaxId INT
		,@FlagName VARCHAR(200)
		,@MinIdCon INT
		,@MaxIdCon INT
		,@TempContact INT

	SELECT @IdAccountGroup = IdAccountGroup
		,@IdAccount =  dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount)
		,@IdAgent = IdAgent
	FROM dbo.AppUser_Contexts
	WHERE IdAppUserContext = @IdAppUserContext


	CREATE TABLE #flag (
		idno INT IDENTITY
		,flagname VARCHAR(200)
		)

	INSERT INTO #flag (flagname)
	SELECT value
	FROM @Flags

	CREATE TABLE #contact (
		idno INT IDENTITY
		,contact INT
		)

	INSERT INTO #contact (contact)
	SELECT value
	FROM @IdContacts

	IF EXISTS (
			SELECT 1
			FROM #flag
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
			FROM #flag

			WHILE @MinId <= @MaxID
			BEGIN
				SELECT @FlagName = Flagname
				FROM #flag
				WHERE idno = @MinId

				IF NOT EXISTS (
						SELECT 1
						FROM Lead WITH (NOLOCK)
						WHERE IdContact = @TempContact
							AND LeadFlag LIKE '%' + @FlagName + '%'
						)
					UPDATE Lead
					SET LeadFlag = CASE 
							WHEN ISNULL(LeadFlag, '') <> ''
								THEN LeadFlag + ',' + @FlagName
							ELSE @FlagName
							END
					WHERE IdContact = @TempContact

					Update Contact
					SET DateModified = Getdate()
					WHERE IdContact = @TempContact

				SET @MinId = @MinId + 1
			END

			-------------------------------------------------------------------------------------------------------------------------
			-- Sync in ContactChangeLogs
			-------------------------------------------------------------------------------------------------------------------------
			INSERT INTO ContactChangeLogs(IdContact, [Action], [Source])
			SELECT @TempContact, 'update', 'usp_CRM_BatchUpdateContactFlag'

			SET @MinIdCon = @MinIdCon + 1
		END
	END
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_BatchUpdateContactFlag
	TO [crm]