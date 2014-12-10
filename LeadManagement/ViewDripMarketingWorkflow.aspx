<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ViewDripMarketingWorkflow.aspx.cs" Inherits="Gabriels.CRM.LeadManagement.ViewDripMarketingWorkflow" %>

<!DOCTYPE html>
<html>
<head>
<meta charset="utf-8">
<script src="//ajax.googleapis.com/ajax/libs/jquery/1.11.1/jquery.min.js"></script>
<script src="http://d3js.org/d3.v3.min.js"></script>
<script src="/includes/js/modals/work-flow.js"></script>
<style>
svg {
  font-family: Arial, sans-serif;
  font-size: 10px;
  background: #646f71; /* Old browsers */
  background: -moz-linear-gradient(top,  #646f71 0%, #4a494e 72%, #302428 100%); /* FF3.6+ */
  background: -webkit-gradient(linear, left top, left bottom, color-stop(0%,#646f71), color-stop(72%,#4a494e), color-stop(100%,#302428)); /* Chrome,Safari4+ */
  background: -webkit-linear-gradient(top,  #646f71 0%,#4a494e 72%,#302428 100%); /* Chrome10+,Safari5.1+ */
  background: -o-linear-gradient(top,  #646f71 0%,#4a494e 72%,#302428 100%); /* Opera 11.10+ */
  background: -ms-linear-gradient(top,  #646f71 0%,#4a494e 72%,#302428 100%); /* IE10+ */
  background: linear-gradient(to bottom,  #646f71 0%,#4a494e 72%,#302428 100%); /* W3C */
  filter: progid:DXImageTransform.Microsoft.gradient( startColorstr='#646f71', endColorstr='#302428',GradientType=0 ); /* IE6-9 */
}

</style>
</head>

<body>
<div id="workFlow" style="width: 550px; height: 750px;"></div>

<script>
    var data = JSON.parse('<%=workflowdata %>');
    console.log(data);

/*        [{ "Day": 1, "Title": "Day 1", "Activity": "Drip Email : Template Greeting New Lead", "Completed": "true" }, { "Day": 2, "Title": "Day 2", "Activity": "Drip Email : Template Featured Listings", "Completed": "true" }, { "Day": 4, "Title": "Day 4", "Activity": "Follow-up : Call New Lead", "Completed": "false" }, { "Day": 7, "Title": "Day 7", "Activity": "Sign Contract", "Completed": "false" }, { "Day": 10, "Title": "Day 10", "Activity": "Close Deal", "Completed": "false"}];*/

    if (!workFlow) {
        var workFlow = new WorkFlow({ selector: "#workFlow", rawData: data });
        workFlow.drawChart();
    }

</script>
</body>
</html>