IF OBJECT_ID('Configuration_UserStatus') IS NULL
BEGIN

CREATE TABLE Configuration_UserStatus(IdUserStatus INT,Name VARCHAR(20))

Insert Into Configuration_UserStatus(IdUserStatus,Name)
Select 0,'Inactive'
UNION
Select 1,'Active'
UNION
Select 2,'Unregistered'

END