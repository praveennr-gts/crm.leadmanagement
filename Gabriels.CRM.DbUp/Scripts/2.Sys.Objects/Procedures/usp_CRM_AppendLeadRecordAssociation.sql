SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_CRM_AppendLeadRecordAssociation] @IdLead INT
	,@IdRecord VARCHAR(50)
	,@Title VARCHAR(4000)
	,@PropertyThumbnail VARCHAR(4000)
	,@Channel VARCHAR(50)
	,@Message NVARCHAR(MAX)
AS
BEGIN
	EXEC dbo.usp_Utility_AppendRecordLookup @IdRecord = @IdRecord
		,-- varchar(50)
		@PropertyThumbnail = @PropertyThumbnail
		,-- varchar(4000)
		@Title = @Title
		,-- varchar(4000)
		@Channel = @Channel
		,-- varchar(50)
		@PropertyLink = '' -- varchar(4000)

	INSERT INTO dbo.LeadRecordAssociation (
		IdLead
		,IdRecord
		,RecordType
		,Message
		,RequestDateTime
		,DateCreated
		,ReferrerUrl
		,IdEntryType
		)
	VALUES (
		@IdLead
		,@IdRecord
		,1
		,@Message
		,''
		,GETDATE()
		,N''
		,2
		)
END
GO

GRANT EXEC
	ON [usp_CRM_AppendLeadRecordAssociation]
	TO CRM