UPDATE
  Configuration_Feature
SET
  Configuration = dbo.[fn_UpdateConfiguration](
    Configuration,
    'enableSalesPipelineWidget',
    'false'
  )
WHERE
  IdAccountGroup = 279