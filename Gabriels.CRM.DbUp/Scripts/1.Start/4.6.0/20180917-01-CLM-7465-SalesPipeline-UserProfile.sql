IF Not EXISTS(SELECT *
          FROM   INFORMATION_SCHEMA.COLUMNS
          WHERE  TABLE_NAME = 'AppUser'
                 AND COLUMN_NAME = 'SalesGoal') 
Alter Table AppUser add SalesGoal Bit Default (0)

GO

IF Not EXISTS(SELECT *
          FROM   INFORMATION_SCHEMA.COLUMNS
          WHERE  TABLE_NAME = 'AppUser'
                 AND COLUMN_NAME = 'RentalsGoal') 
Alter Table AppUser add RentalsGoal Bit Default (0)

GO


IF Not EXISTS(SELECT *
          FROM   INFORMATION_SCHEMA.COLUMNS
          WHERE  TABLE_NAME = 'AppUser'
                 AND COLUMN_NAME = 'SalesCommissionGoal') 
Alter Table AppUser add SalesCommissionGoal Bit Default (0)

GO


IF Not EXISTS(SELECT *
          FROM   INFORMATION_SCHEMA.COLUMNS
          WHERE  TABLE_NAME = 'AppUser'
                 AND COLUMN_NAME = 'RentalCommissionGoal ') 
Alter Table AppUser add RentalCommissionGoal  Bit Default (0)
GO