EXEC sp_rename 'SupportService_Ticket_Comments.DateUpdated'
	,'DateCreated'
	,'COLUMN';
GO

ALTER TABLE SupportService_Ticket_Comments ADD DateUpdated DATETIME
GO
