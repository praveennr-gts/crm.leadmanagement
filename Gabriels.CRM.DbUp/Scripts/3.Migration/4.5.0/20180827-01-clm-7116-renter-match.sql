IF EXISTS (
		SELECT *
		FROM sys.tables
		WHERE NAME = 'RenterPreference'
		)
BEGIN
	DROP TABLE RenterPreference
END

BEGIN
	CREATE TABLE [dbo].[RenterPreference] (
		[IdContact] [int] NOT NULL
		,[IdListing] [nvarchar](25) NULL
		,[Address1] [nvarchar](150) NOT NULL
		,[Address2] [nvarchar](150) NULL
		,[Country] [nvarchar](30) NOT NULL
		,[State] [nvarchar](50) NULL
		,[City] [nvarchar](50) NOT NULL
		,[Zip] [nvarchar](20) NOT NULL
		,[Bedrooms] [int] NOT NULL
		,[Bathrooms] [int] NOT NULL
		,[MinPrice] [decimal](18, 0) NULL
		,[MaxPrice] [decimal](18, 0) NULL
		,PRIMARY KEY CLUSTERED ([IdContact] ASC) WITH (
			PAD_INDEX = OFF
			,STATISTICS_NORECOMPUTE = OFF
			,IGNORE_DUP_KEY = OFF
			,ALLOW_ROW_LOCKS = ON
			,ALLOW_PAGE_LOCKS = ON
			) ON [PRIMARY]
		) ON [PRIMARY]
END

IF EXISTS (
		SELECT *
		FROM sys.tables
		WHERE NAME = 'LandlordPreference'
		)
BEGIN
	DROP TABLE LandlordPreference
END

BEGIN
	CREATE TABLE [dbo].[LandlordPreference] (
		[IdContact] [int] NOT NULL
		,[IdListing] [nvarchar](25) NULL
		,[Address1] [nvarchar](150) NOT NULL
		,[Address2] [nvarchar](150) NULL
		,[Country] [nvarchar](30) NOT NULL
		,[State] [nvarchar](50) NULL
		,[City] [nvarchar](50) NOT NULL
		,[Zip] [nvarchar](20) NOT NULL
		,[Bedrooms] [int] NOT NULL
		,[Bathrooms] [int] NOT NULL
		,[MinPrice] [decimal](18, 0) NULL
		,[MaxPrice] [decimal](18, 0) NULL
		,PRIMARY KEY CLUSTERED ([IdContact] ASC) WITH (
			PAD_INDEX = OFF
			,STATISTICS_NORECOMPUTE = OFF
			,IGNORE_DUP_KEY = OFF
			,ALLOW_ROW_LOCKS = ON
			,ALLOW_PAGE_LOCKS = ON
			) ON [PRIMARY]
		) ON [PRIMARY]
END



