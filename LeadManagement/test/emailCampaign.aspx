<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="emailCampaign.aspx.cs" Inherits="LeadManagement.test.emailCampaign" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Test Campaign Email</title>
  <link href="../Includes/css/application.css" media="screen" rel="stylesheet" type="text/css" />
  </head>
<body>
  <script src="../Includes/js/libs/application-min.js" type="text/javascript"></script>
  <script src="../Includes/js/custom/extension.js" type="text/javascript"></script> 
  <script src="../Includes/js/libs/mustache.js" type="text/javascript"></script>
  <div style="width:600px; margin: 50px">
      <%if(!String.IsNullOrEmpty( ConfirmationMessage))
          {
              Response.Write(ConfirmationMessage);
    }%> 
  </div> 
   <form action="emailCampaign.aspx" method="post">
    <div id="lstSearches" style="width:600px; margin: 50px"></div>
    <div id="lstListings" style="width:600px; margin: 50px"></div>
       <input type="submit" value="Send Campaign Email" style="margin-left: 50px"/>
    </form>
    <script id="searches" type="text/html">        
        <label>Campaigns:</label>
        <select class="chzn-select"  name="id" >
        {{#listingsearches}}
        <option value="{{Id}}">{{Name}} -- Id:{{Id}}</option>
        {{/listingsearches}}
        </select>
    </script>
     <script id="listings" type="text/html">
        <label>Listings (first 20 for the logged in user) :</label>
        <select class="chzn-select" multiple="multiple" name="idlistings" data-placeholder="Listings">
        {{#listings}}
        <option value="{{IdListing}}">{{AddressDisplay}} -- Id:{{IdListing}}</option>
        {{/listings}}
        </select>
    </script>
    <script type="text/javascript">
        function apiRequest(url, action, params, callback, sync) {
            // Add UI Loading Logic -- e.g. Add Spinning
            $.ajax({
                async: (sync) ? false : true,
                url: url,
                method: "POST",
                dataType: "json",
                data: {
                    "action": action,
                    "params": JSON.stringify(params)
                }
            }).success(function (result) {
                callback(result);
            }).complete(function () {
                $(".chzn-select").select2();
            });
        };

        $(document).ready(function () {
            apiRequest("../ajax/listings.aspx", "ViewAll", { count: 20 }, function (result) {
                var context = { 'listings': result };
                var template = document.getElementById('listings').innerHTML;
                var html = Mustache.to_html(template, context);
                $("#lstListings").append(html);

            });
           apiRequest("../ajax/campaigns.aspx", "ViewAll", {campaigntype: 0 }, function (result) {
                var context = { 'listingsearches': result };
                var template = document.getElementById('searches').innerHTML;
                var html = Mustache.to_html(template, context);
                $("#lstSearches").append(html);
            });
            
        });

    </script>
   
</body>
</html>
