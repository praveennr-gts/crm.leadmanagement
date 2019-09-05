IF Not Exists(Select Top 1 1 FROM Configuration_ListingDocumentCreationApprovalStatus Where IdWebsite=562)
Insert Into Configuration_ListingDocumentCreationApprovalStatus Values(562,0)

GO

IF Not Exists(Select Top 1 1 FROM Configuration_ListingDocumentCreationApprovalStatus Where IdWebsite=526)
Insert Into Configuration_ListingDocumentCreationApprovalStatus Values(526,0)