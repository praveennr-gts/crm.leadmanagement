SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[usp_AQ_UpdateApprovalTask_Email]
@IdTask INT,
@UpdatedBy INT,
@IdContacts VARCHAR(MAX),
@IdStatusGroups VARCHAR(MAX),
@IdTagGroups VARCHAR(MAX),
@IdLeadTypeGroups VARCHAR(MAX),
@IdContactTypeGroups VARCHAR(MAX),
@Body VARCHAR(MAX),
@BCCAddress VARCHAR(500),
@Subject VARCHAR(200),
@FromAddress VARCHAR(500),
@CCAddress VARCHAR(500)

AS
BEGIN

Set NoCount On;

Declare @IdListingDocument INT,@RecordType INT

SELECT @RecordType=RecordType FROM AppUser_Contexts WHERE IdAppUser=@UpdatedBy AND IsDefault = 1

SELECT @IdListingDocument=IdListingDocument
FROM ApprovalQueue_Tasks
WHERE IdTask=@IdTask

UPDATE ApprovalQueue_Tasks_EmailDetails
SET IdContacts=ISNULL(@IdContacts,IdContacts)
,IdStatusGroups=ISNULL(@IdStatusGroups,IdStatusGroups)
,IdTagGroups=ISNULL(@IdTagGroups,IdTagGroups)
,IdLeadTypeGroups=ISNULL(@IdLeadTypeGroups,IdLeadTypeGroups)
,IdContactTypeGroups=ISNULL(@IdContactTypeGroups,IdContactTypeGroups)
,Body=ISNULL(@Body,Body)
,BCCAddress=ISNULL(@BCCAddress,BCCAddress)
,Subject=ISNULL(@Subject,Subject)
,FromAddress=ISNULL(@FromAddress,FromAddress)
,CCAddress=ISNULL(@CCAddress,CCAddress)
WHERE IdTask=@IdTask AND (IdAppUser=@UpdatedBy or @RecordType>2)


UPDATE EmailTemplate
SET Body=ISNULL(@Body,Body),
Subject=ISNULL(@Subject,Subject)
WHERE IdEmailTemplate=@IdListingDocument AND (IdAppUser=@UpdatedBy or @RecordType>2)

END

GO

GRANT EXEC
	ON [dbo].usp_AQ_UpdateApprovalTask_Email
	TO [crm]