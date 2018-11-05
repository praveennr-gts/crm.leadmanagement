
IF NOT EXISTS(Select * from sys.tables where name='EmailTemplate_Users')
Create table EmailTemplate_Users(IdEmailTemplate INT,IdAppUser INT)


IF NOT EXISTS(SELECT * FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
         WHERE CONSTRAINT_NAME = 'EmailTemplate_Users_IdEmailTemplate_FK')
ALTER TABLE [dbo].[EmailTemplate_Users]  WITH CHECK ADD  CONSTRAINT [EmailTemplate_Users_IdEmailTemplate_FK] FOREIGN KEY([IdEmailTemplate])
REFERENCES [dbo].[EmailTemplate] ([IdEmailTemplate])


IF NOT EXISTS(SELECT * FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS 
         WHERE CONSTRAINT_NAME = 'EmailTemplate_Users_IdAppUser_FK')
ALTER TABLE [dbo].[EmailTemplate_Users]  WITH CHECK ADD  CONSTRAINT [EmailTemplate_Users_IdAppUser_FK] FOREIGN KEY([IdAppUser])
REFERENCES [dbo].[AppUser] ([IdAppUser])


IF Not EXISTS(SELECT *
          FROM   INFORMATION_SCHEMA.COLUMNS
          WHERE  TABLE_NAME = 'EmailTemplate'
                 AND COLUMN_NAME = 'AdditionalData') 
Alter Table EmailTemplate add AdditionalData VARCHAR(MAX)