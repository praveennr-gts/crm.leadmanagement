IF Not EXISTS(SELECT *
          FROM   INFORMATION_SCHEMA.COLUMNS
          WHERE  TABLE_NAME = 'ContactPreference'
                 AND COLUMN_NAME = 'ResidentialBudget') 
Alter Table ContactPreference add ResidentialBudget decimal (14,2)

IF Not EXISTS(SELECT *
          FROM   INFORMATION_SCHEMA.COLUMNS
          WHERE  TABLE_NAME = 'ContactPreference'
                 AND COLUMN_NAME = 'CommercialBudget') 
Alter Table ContactPreference add CommercialBudget decimal (14,2)

IF Not EXISTS(SELECT *
          FROM   INFORMATION_SCHEMA.COLUMNS
          WHERE  TABLE_NAME = 'RenterPreference'
                 AND COLUMN_NAME = 'Budget') 
Alter Table RenterPreference add Budget  decimal (14,2)

update b
Set b.ResidentialBudget=a.Budget
FROM Contact a 
Inner Join ContactPreference b
on a.idcontact=b.idcontact