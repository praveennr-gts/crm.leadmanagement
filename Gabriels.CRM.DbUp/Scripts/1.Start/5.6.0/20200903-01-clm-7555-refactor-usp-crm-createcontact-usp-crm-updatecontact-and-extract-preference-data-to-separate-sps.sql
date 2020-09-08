IF OBJECT_ID('BuyerPreference') IS NULL
BEGIN
	CREATE TABLE [dbo].[BuyerPreference] (
		[IdContact] [int] NOT NULL
		,[Bedrooms] [int] NULL
		,[Bathrooms] [int] NULL
		,[MinPriceResidential] [decimal](18, 0) NULL
		,[MaxPriceResidential] [decimal](18, 0) NULL
		,[MinSqFtResidential] [decimal](18, 0) NULL
		,[MaxSqFtResidential] [decimal](18, 0) NULL
		,[LotAcreage] [nvarchar](25) NULL
		,[IsDoormanRequired] [bit] NULL
		,[PetsAllowed] [bit] NULL
		,[IsPrimaryResidence] [bit] NULL
		,[IsIncomeProperty] [bit] NULL
		,[IsCurrentlyRenting] [bit] NULL
		,[MinCeilingHeight] [decimal](18, 0) NULL
		,[MaxCeilingHeight] [decimal](18, 0) NULL
		,[HasLoadingDock] [bit] NULL
		,[MinPercentageOfOffice] [decimal](18, 0) NULL
		,[MaxPercentageOfOffice] [decimal](18, 0) NULL
		,[MinCapRate] [decimal](18, 0) NULL
		,[MaxCapRate] [decimal](18, 0) NULL
		,[MinPriceCommercial] [decimal](18, 0) NULL
		,[MaxPriceCommercial] [decimal](18, 0) NULL
		,[MinSqFtCommercial] [decimal](18, 0) NULL
		,[MaxSqFtCommercial] [decimal](18, 0) NULL
		,[IdLevelOfInterest] [int] NULL
		,[AutoUpdateProfileDateTime] [datetime] NULL
		,[ResidentialBudget] [decimal](14, 2) NULL
		,[CommercialBudget] [decimal](14, 2) NULL
		,[IdPropertyPurpose] [int] NULL
		,CONSTRAINT [PK_BuyerPreference] PRIMARY KEY CLUSTERED ([IdContact] ASC) WITH (
			PAD_INDEX = OFF
			,STATISTICS_NORECOMPUTE = OFF
			,IGNORE_DUP_KEY = OFF
			,ALLOW_ROW_LOCKS = ON
			,ALLOW_PAGE_LOCKS = ON
			,FILLFACTOR = 100
			) ON [PRIMARY]
		) ON [PRIMARY]

	IF NOT EXISTS (
			SELECT *
			FROM INFORMATION_SCHEMA.CONSTRAINT_TABLE_USAGE
			WHERE TABLE_NAME = 'BuyerPreference'
				AND CONSTRAINT_NAME = 'FK_BuyerPreference_IdContact'
			)
		ALTER TABLE [dbo].[BuyerPreference]
			WITH NOCHECK ADD CONSTRAINT [FK_BuyerPreference_IdContact] FOREIGN KEY ([IdContact]) REFERENCES [dbo].[Contact]([IdContact])
END
GO

IF OBJECT_ID('Archive_BuyerPreference_Upload') IS NULL
BEGIN
	CREATE TABLE [dbo].[Archive_BuyerPreference_Upload] (
		[DateAdded] [datetime] NULL DEFAULT GETDATE()
		,[IdContact] [int] NOT NULL
		,[ResidentialBudget] [decimal](14, 2) NULL
		,[CommercialBudget] [decimal](14, 2) NULL
		)
END
GO


GO