UPDATE
  Configuration_Feature
SET
  Configuration = dbo.[fn_UpdateConfiguration](
    Configuration,
    'enableSearchContactsByConsultant',
    'true'
  )
WHERE
  IdAccountGroup = 526