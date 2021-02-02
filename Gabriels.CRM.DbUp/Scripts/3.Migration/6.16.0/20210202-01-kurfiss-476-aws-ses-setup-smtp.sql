UPDATE Configuration_CustomSMTP
SET ConnectionString = '{"host": "email-smtp.us-east-1.amazonaws.com", "port": 587, "secure": true, "auth": {"user": "AKIATVDX2V4TWFI3AO54","pass": "BO8v1laEltW3FE4QgL57h7Q2SlPk74wSj4nzuWPQIjz+"}}'
WHERE IdAccountGroup = 10
	AND IdAccount = 749
GO