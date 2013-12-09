<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml" >
<head id="Head1" runat="server">
    <title></title>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.4.2/jquery.min.js"></script>
        
    <script type="text/javascript">
        function invokeService() {
            $(document).ready(function () {
                $.ajax({
                    type: "POST",
                    async: "false",
                    url: "http://crm-service-local.gabriels.net/LeadService.svc/rest/crmtestlead",
                    data: 'RecordId=180-l-660-20440169&UserName=irina&UserEmail=irinak%40gabriels.net&UserMessage=using+ajax+call&UserPhone=2123456789&PreferredContactMethod=&Date=12%2f10%2f2013&Time=morning&Date2=12%2f18%2f2013&Time2=afternoon&Date3=&Time3=any&Referrer=http%3a%2f%2firinak.cms.gabriels.net%2feng%2fsales%2fdetail%2f180-l-660-20440169%2fviews-of-north-cove-essex-ct-06426&RecipientAgentIndex=1&RecipientAgentId=180-a-660-4015148&IdWebsite=1038&RecordType=Listing&IdUser=0',
                    contentType: "application/x-www-form-urlencoded",
                    processData: true,
                    success: function (result) {
                        AjaxSucceeded(result);
                    },
                    error: AjaxFailed
                });
            });
        }
        function AjaxSucceeded(result) {
            alert(result);
        }
        function AjaxFailed(result) {
            alert(result.status + ' ' + result.statusText);
        }    
    </script>    
</head>
<body>
    <form id="form2" runat="server">
    <div>
         <input type="button" onclick="javascript:invokeService();" value="Call WCF Service" />
    </div>
    </form>
</body>
</html>
    

