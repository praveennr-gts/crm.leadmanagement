IF OBJECT_ID('LeadInquiries') IS NULL
CREATE TABLE [dbo].[LeadInquiries](
	[Email] [varchar](150) NULL,
	[Comments] [varchar](500) NULL,
	[Title] [varchar](149) NULL,
	[DateAdded] [datetime] NULL,
UNIQUE  
(
	[Email] ASC,
	[Comments] ASC,
	[DateAdded] ASC,
	[Title] ASC
)
) 

