
IF NOT EXISTS (  SELECT * FROM INFORMATION_SCHEMA.TABLES
			     WHERE TABLE_NAME ='RequestLeadUpdateActivityLog' )


	BEGIN
	
	      CREATE TABLE RequestLeadUpdateActivityLog
		  ( 
		    IdRequestLeadUpdateActivityLog INT IDENTITY(1,1)  PRIMARY KEY NOT NULL,
            IdLeadActivity INT NOT NULL,
			IdNotificationEmail INT NOT NULL,
			IdLeadActivity_ReplyToRequestUpdate INT,
			IdNotificationEmail_Reply INT 
           )
   
   END
   GO