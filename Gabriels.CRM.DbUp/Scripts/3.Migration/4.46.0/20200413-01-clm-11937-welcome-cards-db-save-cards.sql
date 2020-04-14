IF NOT EXISTS(Select 1 FROM TemplatesTags WHERE Name='Welcome Cards')
Insert Into TemplatesTags(IdTemplateTag,Name)
Select 3,'Welcome Cards'