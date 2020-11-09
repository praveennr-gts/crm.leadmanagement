SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

IF OBJECT_ID('usp_CRM_AutoProcessMissedLeads') IS NOT NULL
	DROP PROCEDURE usp_CRM_AutoProcessMissedLeads
GO

CREATE PROCEDURE [dbo].[usp_CRM_AutoProcessMissedLeads]
AS
BEGIN
	DECLARE @MissedLeads AS TABLE (
		IdNo INT IDENTITY(1, 1)
		,IdSaveLeadLog INT
		)

	INSERT INTO @MissedLeads (IdSaveLeadLog)
	SELECT top 5 Id
	FROM SaveLead_Log WITH (NOLOCK)
	WHERE ISNULL(IdLead, 0) = 0
		AND IsSpam = 0
		AND IsDuplicate = 0
		AND IsInValid = 0
		AND IsReProcessed = 0
		AND LeadCreateddate >= dateadd(dd, - 10, getdate()) AND LeadCreateddate <dateadd(hh, - 1, getdate())
		order by Id desc

	DECLARE @Min INT
		,@Max INT
		,@IdWebsite INT
		,@IdAccount INT
		,@Name NVARCHAR(100)
		,@Email NVARCHAR(150)
		,@Phone NVARCHAR(100)
		,@Message NVARCHAR(MAX)
		,@IdRecord NVARCHAR(50)
		,@ContactIdAgent NVARCHAR(50)
		,@Title VARCHAR(4000)
		,@PropertyThumbnail VARCHAR(4000)
		,@Channel VARCHAR(50)
		,@PropertyLink VARCHAR(4000)
		,@ListingPrice MONEY
		,@SEOUrl NVARCHAR(MAX)
		,@RecordType INT
		,@RequestDateTime NVARCHAR(50)
		,@IdUser INT
		,@IdLeadType INT
		,@ExtraInfo VARCHAR(MAX)
		,@LeadFlag VARCHAR(MAX)
		,@DateCreated DATETIME
		,@Tag VARCHAR(MAX)
		,@IdLogMPSEmail INT
		,@Address VARCHAR(4000)
		,@BedRooms INT = NULL
		,@BathRooms INT = NULL
		,@SqFeetInterior INT = NULL
		,@AppointmentType NVARCHAR(64) = NULL
		,@IsFromMobileApp BIT = 0
		,@IdSaveLeadLog INT

	SELECT @Min = Min(IdNo)
		,@Max = Max(IdNo)
	FROM @MissedLeads

	WHILE @Min <= @Max
	BEGIN
		SELECT @IdSaveLeadLog = IdSaveLeadLog
		FROM @MissedLeads
		WHERE IdNo = @Min

		SELECT @IdWebsite = IdWebsite
			,@IdAccount = IdAccount
			,@Name = Name
			,@Email = Email
			,@Phone = Phone
			,@Message = Message
			,@IdRecord = IdRecord
			,@ContactIdAgent = ContactIdAgent
			,@Title = Title
			,@PropertyThumbnail = PropertyThumbnail
			,@Channel = Channel
			,@PropertyLink = PropertyLink
			,@ListingPrice = ListingPrice
			,@SEOUrl = SEOUrl
			,@RecordType = RecordType
			,@RequestDateTime = RequestDateTime
			,@IdUser = IdUser
			,@IdLeadType = IdLeadType
			,@ExtraInfo = ExtraInfo
			,@LeadFlag = LeadFlag
			,@DateCreated = DateCreated
			,@Tag = Tag
			,@IdLogMPSEmail = IdLogMPSEmail
			,@Address = Address
			,@BedRooms = BedRooms
			,@BathRooms = BathRooms
			,@SqFeetInterior = SqFeetInterior
			,@AppointmentType = AppointmentType
			,@IsFromMobileApp = IsFromMobileApp
		FROM SaveLead_Log
		WHERE Id = @IdSaveLeadLog

		EXEC [usp_CRM_SaveLead] @IdWebsite = @IdWebsite
			,@IdAccount = @IdAccount
			,@Name = @Name
			,@Email = @Email
			,@Phone = @Phone
			,@Message = @Message
			,@IdRecord = @IdRecord
			,@ContactIdAgent = @ContactIdAgent
			,@Title = @Title
			,@PropertyThumbnail = @PropertyThumbnail
			,@Channel = @Channel
			,@PropertyLink = @PropertyLink
			,@ListingPrice = @ListingPrice
			,@SEOUrl = @SEOUrl
			,@RecordType = @RecordType
			,@RequestDateTime = @RequestDateTime
			,@IdUser = @IdUser
			,@IdLeadType = @IdLeadType
			,@ExtraInfo = @ExtraInfo
			,@LeadFlag = @LeadFlag
			,@DateCreated = @DateCreated
			,@Tag = @Tag
			,@IdLogMPSEmail = @IdLogMPSEmail
			,@Address = @Address
			,@BedRooms = @BedRooms
			,@BathRooms = @BathRooms
			,@SqFeetInterior = @SqFeetInterior
			,@AppointmentType = @AppointmentType
			,@IsFromMobileApp = @IsFromMobileApp

		UPDATE SaveLead_Log
		SET IsReProcessed = 1
		WHERE Id = @IdSaveLeadLog

		SET @Min = @Min + 1
		SET @IdSaveLeadLog = 0
	END
END

GO

GRANT EXEC
	ON [dbo].usp_CRM_AutoProcessMissedLeads
	TO [crm]