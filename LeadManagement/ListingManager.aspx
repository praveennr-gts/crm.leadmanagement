<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ListingManager.aspx.cs" Inherits="LeadManagement.ListingManager" MasterPageFile="Site.Master" %>
<%@ MasterType virtualpath="~/Site.master" %>

<asp:Content ID="Content1" runat="server" ContentPlaceHolderID="MainContent">

<div class="container">
    <div class="row">
        <div class="area-top clearfix">
            <div class="pull-left header">
                <h3 class="title"><i class="icon-home"></i>Listings</h3>
                <h5><span>Welcome <b><%=Master.curLoginUser.GetName() %></b><br/></span></h5>
            </div>
        </div>
    </div>
</div>

<div class="container padded">
    <div class="row">

        <!-- Breadcrumb line -->
        <div id="breadcrumbs">
            <div class="breadcrumb-button blue">
                <span class="breadcrumb-label"><i class="icon-inbox"></i> Home</span>
                <span class="breadcrumb-arrow"><span></span></span>
            </div>      

            <div class="breadcrumb-button">
                <span class="breadcrumb-label">
                <i class="icon-home"></i> Listings
                </span>
                <span class="breadcrumb-arrow"><span></span></span>
            </div>
        </div>
    </div>
</div>

<div class="container">
    
    <div class="box">
        <div class="box-header">
            <span class="title">Active Listings</span>
        </div>

        <div class="box-content">
            <div id="myListings">
                <table cellpadding="0" cellspacing="0" border="0">
                    <thead>
                        <tr>
                            <th></th>
                            <th><div>Listing Id</div></th>
                            <th><div>Thumbnail</div></th>
                            <th><div>Address</div></th>
                            <th><div>Zip Code</div></th>
                        </tr>
                    </thead>
                    <tbody></tbody>
                </table>
            </div>
        </div>   
    </div>

</div>

          
<script type="text/javascript">

    var myListings;

    $(document).ready(function () {

        myListings = $("#myListings table").dataTable({
            "bJQueryUI": false,
            "bAutoWidth": false,
            "bLengthChange": false,
            "sPaginationType": "full_numbers",
            "sDom": "<\"table-header\"fl>t<\"table-footer\"ip>",
            "bServerSide": false,
            "sAjaxSource": "/Includes/ajax/listings.aspx",
            "fnServerData": function (sSource, aoData, fnCallback) {
                $.getJSON(sSource, aoData, function (json) {
                    map = {};
                    map["aaData"] = json;
                    fnCallback(map);
                })
            },
            "aoColumns": [
                { "mData": null, "sWidth": "40px" },
                { "mData": "IdListing", "sWidth": "150px" },
                { "mData": "PropertyThumbnail", "sWidth": "84px" },
                { "mData": "Address" },
                { "mData": "AddrZip", "sWidth": "100px" }
            ],
            "aoColumnDefs": [
                { "bSearchable": false, "aTargets": [0, 2, 3, 4] },
                { "bSortable": false, "aTargets": [0, 2, 3] },
                { "sClass": "center", "aTargets": [2] }
            ],
            "fnRowCallback": function (nRow, aData, iDisplayIndex, iDisplayIndexFull) {
                $('td:eq(0)', nRow).html('<input type="checkbox" class="icheck" id="' + aData.IdListing + '">');
                if ($('td', nRow).length == 3) {
                    $('td:eq(2)', nRow).html('<a href="' + aData.SeoURL + '" target="_blank">' + aData.Address + '</a>');
                } else {
                    if (aData.PropertyThumbnail == "") {
                        $('td:eq(2)', nRow).html('<div class="no-image"><i class="icon-picture icon-4x"></i></div>');
                    } else {
                        $('td:eq(2)', nRow).html('<img src="' + aData.PropertyThumbnail + '" class="thumb">');
                    }
                    $('td:eq(3)', nRow).html('<a href="' + aData.SeoURL + '" target="_blank">' + aData.Address + '</a>');
                    $('td:eq(4)', nRow).html(aData.AddrZip);
                }
            }
        });

        //responsive table
        var checkRes = true;
        var resizeTables = function () {
            if ($(window).width() < 767) { checkRes = false; }
            else if ($(window).width() > 767) { checkRes = true; }
            setCol(myListings, [2, 4], checkRes);
        };

        $(window).load(resizeTables);
        $(window).bind("resize", resizeTables);


    });

 
    function setCol(oTable, arr, bool) {
        for (var i = 0; i < arr.length; i++) {
            oTable.fnSetColumnVis(arr[i], bool);
        }
    }
 
</script> 
    
</asp:Content>
  
