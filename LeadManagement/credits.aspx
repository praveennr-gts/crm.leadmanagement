<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="credits.aspx.cs" Inherits="LeadManagement.Credits" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Buy Credits</title>
</head>
<body>
    <form id="checkout" method="post" action="/credits.aspx">
        <div id="payment-form"></div>
        <input type="submit" value="charge"/>
    </form>

<script src="https://js.braintreegateway.com/v2/braintree.js"></script>
<script>
    // We generated a client token for you so you can test out this code
    // immediately. In a production-ready integration, you will need to
    // generate a client token on your server (see section below).
    var clientToken = "<%=ClientToken %>";

    braintree.setup(clientToken, "dropin", {
        container: "payment-form"
        
    });
</script>
</body>
</html>
