SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE dbo.[usp_CRM_SaveFeedback_Inquiries]
	@Name NVARCHAR(500) = NULL,
	@Email NVARCHAR(500) = NULL,
	@Phone NVARCHAR(300) = NULL,
	@RatetheSite NVARCHAR(500) = NULL,
	@Message NVARCHAR(MAX) = NULL,
	@VisitorType NVARCHAR(500)= NULL
AS
BEGIN
	
	INSERT INTO dbo.[Feedback_Inquiries]
	(
		[Name]
		,[Email]
		,[Phone] 
		,[Rate the Site] 
		,[Message] 
		,[Visitor Type] 
		,[DateCreated] 
	)		
	SELECT @Name
			,@Email
			,@Phone
			,@RatetheSite
			,@Message
			,@VisitorType
			,GETDATE()

END
GO

GRANT EXEC
	ON [dbo].usp_CRM_SaveFeedback_Inquiries
	TO [crm]
