UPDATE
  Configuration_Feature
SET
  Configuration = dbo.[fn_UpdateConfiguration](
    Configuration,
    'enableCityRealtyConsultantDisplayOnContactManager',
    'true'
  )
WHERE
  IdAccountGroup = 526