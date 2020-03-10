SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_UpdateContactFamilyMember') IS NOT NULL
	DROP PROCEDURE usp_UpdateContactFamilyMember
GO

CREATE PROCEDURE [dbo].[usp_UpdateContactFamilyMember] @IdContactFamilyMember INT
	,@FirstName VARCHAR(32)
	,@LastName VARCHAR(32)
	,@IdContactRelationshipType INT
	,@Birthday DATE = NULL
	,@Notes VARCHAR(max) = NULL
	,@Email VARCHAR(100) = NULL
AS
BEGIN
	SET NOCOUNT ON;

	BEGIN TRY
		DECLARE @ExistingBirthday DATE
			,@ExistingMemberName VARCHAR(32)
			,@IdContact INT
			,@IdLead INT
			,@ContactName VARCHAR(32)

		SELECT @ExistingBirthday = Birthday
			,@ExistingMemberName = ISNULL(FirstName, '') + ' ' + ISNULL(LastName, '')
			,@IdContact = IdContact
		FROM ContactFamilyMembers
		WHERE IdContactFamilyMember = @IdContactFamilyMember

		UPDATE ContactFamilyMembers
		SET FirstName = IsNull(@FirstName, FirstName)
			,LastName = IsNull(@LastName, LastName)
			,IdContactRelationshipType = @IdContactRelationshipType
			,Birthday = @Birthday
			,Notes = @Notes
			,Email = ISNULL(@Email, Email)
		WHERE IdContactFamilyMember = @IdContactFamilyMember

		SELECT @ContactName = ISNULL(Firstname, '') + ' ' + ISNULL(LastName, '')
		FROM Contact
		WHERE IdContact = @IdContact

		SELECT @IdLead = Idlead
		FROM lead
		WHERE IdContact = @IdContact

		IF ISNULL(@ExistingBirthday, '') <> ''
		BEGIN
			DECLARE @DeleteEventName VARCHAR(200)

			SET @DeleteEventName = @ContactName + '-' + @ExistingMemberName + ' ' + 'Family Member Birthday'

			DELETE
			FROM CalendarEvent
			WHERE Idlead = @IdLead
				AND title = @DeleteEventName
		END

		IF ISNULL(@Birthday, '') <> ''
		BEGIN
			DECLARE @IdAgent VARCHAR(30)
				,@IdAccountGroup INT
				,@IdAccount INT
				,@IdAppUser INT
				,@CalendarTitle VARCHAR(500)

			SELECT @IdAgent = IdAgent
				,@IdAccountGroup = IdAccountGroup
				,@IdAccount = IdAccount
				,@ContactName = ISNULL(Firstname, '') + ' ' + ISNULL(LastName, '')
			FROM Contact
			WHERE IdContact = @IdContact

			SELECT @IdAppUser = IdAppuser
			FROM AppUser
			WHERE IdAccountGroup = @IdAccountGroup
				AND dbo.udf_CRM_GetPrimaryAccount(IdAccountGroup, IdAccount) = @IdAccount
				AND IdRecord = @IdAgent
				AND Active = 'Y'

			IF @IdAppUser > 0
			BEGIN
				DECLARE @CurrentYear INT
					,@CurrentMonth INT
					,@CurrentDay INT
					,@Birthday1 INT
					,@BirthMonth INT
					,@StartDate DATETIME
					,@EndDate DATETIME

				SELECT @CurrentYear = DATEPART(year, getdate())
					,@CurrentMonth = DATEPART(month, getdate())
					,@CurrentDay = DATEPART(day, getdate())

				SELECT @Birthday1 = DATEPART(day, @Birthday)
					,@BirthMonth = DATEPART(month, @Birthday)

				IF @CurrentMonth <= @BirthMonth
				BEGIN
					IF @CurrentDay <= @Birthday1
					BEGIN
						SELECT @StartDate = CONVERT(DATETIME, convert(VARCHAR, @CurrentYear) + '-' + convert(VARCHAR, @BirthMonth) + '-' + convert(VARCHAR, @Birthday1) + ' 09:00:00')

						SELECT @EndDate = CONVERT(DATETIME, convert(VARCHAR, @CurrentYear) + '-' + convert(VARCHAR, @BirthMonth) + '-' + convert(VARCHAR, @Birthday1) + ' 09:30:00')
					END
					ELSE
					BEGIN
						SET @CurrentYear = @CurrentYear + 1

						SELECT @StartDate = CONVERT(DATETIME, convert(VARCHAR, @CurrentYear) + '-' + convert(VARCHAR, @BirthMonth) + '-' + convert(VARCHAR, @Birthday1) + ' 09:00:00')

						SELECT @EndDate = CONVERT(DATETIME, convert(VARCHAR, @CurrentYear) + '-' + convert(VARCHAR, @BirthMonth) + '-' + convert(VARCHAR, @Birthday1) + ' 09:30:00')
					END
				END
				ELSE
				BEGIN
					SET @CurrentYear = @CurrentYear + 1

					SELECT @StartDate = CONVERT(DATETIME, convert(VARCHAR, @CurrentYear) + '-' + convert(VARCHAR, @BirthMonth) + '-' + convert(VARCHAR, @Birthday1) + ' 09:00:00')

					SELECT @EndDate = CONVERT(DATETIME, convert(VARCHAR, @CurrentYear) + '-' + convert(VARCHAR, @BirthMonth) + '-' + convert(VARCHAR, @Birthday1) + ' 09:30:00')
				END

				SET @CalendarTitle = @ContactName + '-' + @FirstName + ' ' + @LastName + ' ' + 'Family Member Birthday'

				EXEC usp_CRM_CreateCalendarEvent @IdAccountGroup = @IdAccountGroup
					,@IdAccount = @IdAccount
					,@IdAgent = @IdAgent
					,@IdAppUser = @IdAppUser
					,@IdEventType = 10
					,@Title = @CalendarTitle
					,@Description = @CalendarTitle
					,@IsAllDay = 'N'
					,@StartDate = @StartDate
					,@EndDate = @EndDate
					,@IsPrivate = 'Y'
					,@IdLead = @IdLead
					,@Return = 0
			END
		END

		RETURN 1
	END TRY

	BEGIN CATCH
		DECLARE @ErrorMessage NVARCHAR(MAX);

		SELECT @ErrorMessage = ERROR_MESSAGE();

		RAISERROR (
				@ErrorMessage
				,16
				,1
				);

		RETURN 0
	END CATCH
END
GO

GRANT EXEC
	ON [dbo].usp_UpdateContactFamilyMember
	TO [crm]