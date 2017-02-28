define(["config", "api", "uimanager"], function (config, api, UIManager) {

    var leadmanagerview = {};
    var contactmanagerview = {};
    contactmanagerview.showDownloadButton = function () {
       return api.getUserType() == "Broker" && api.getPermissionGroup() == 1000;
    };
    //LEADMANAGER
    leadmanagerview.sortDefault = function (oTable) {
        oTable.order([11, 'asc']).draw();
    };

    leadmanagerview.resetCustomFilters = function () {
        if ($("#leadType").find("select").val() !== "") {
            $("#leadType").find("select").val("");
            $.uniform.update();
        }
        if ($("#leadFlag").find("select").val() !== "") {
            $("#leadFlag").find("select").val("");
            $.uniform.update();
        }
        if ($("#refAgents").find("select").val() !== "") {
            $("#refAgents").find("select").val("");
            $.uniform.update();
        }
        if ($("#countries").find("select").val() !== "") {
            $("#countries").find("select").val("");
            $.uniform.update();
        }
    };
    leadmanagerview.showDownloadButton = function () {
        return false;
    };
    leadmanagerview.loadCustomAdvancedSearch = function (leadsTableHeader, oTable) {
        api.getReferralAgents({}, function (response) {
            var countries = $.extend([], COUNTRIES);
            countries.unshift({ "name": "Abidjan", "value": "ABIDJAN" });
            var advancedoptions = {
                "leadtype": api.getLeadType(),
                "leadflag": api.getLeadFlag(),
                "countries": countries,
                "referralAgents": response
            };

            var advancedSearchHtml = UIManager.getTemplate({ path: "misc/", template: "advancedfilters",
                data: advancedoptions
            });
            $("#Reset").after(advancedSearchHtml);
            leadsTableHeader.find(".uniform").uniform();
            //$("#refAgents").off('change.advanced');
            //we aff from all change.advanced on #advanced click event
            $("#refAgents").on('change.advanced', 'select', function () {
                var typeVal = $(this).find("option:selected").val();
                if (typeVal !== "") oTable.column(13).search(typeVal).draw();
                else oTable.column(13).search("").draw();
            });
            $("#countries").on('change.advanced', 'select', function () {
                var typeVal = $(this).find("option:selected").val();
                if (typeVal !== "") oTable.column(12).search(typeVal).draw();
                else oTable.column(12).search("").draw();
            });
            $("#leadType").on('change.advanced', 'select', function () {
                var typeVal = $(this).find("option:selected").val();
                console.log(typeVal);
                if (typeVal !== "") oTable.column(9).search(paddingWithZeros(typeVal)).draw(); //assume column 5 holds the data of lead type
                else oTable.column(9).search("").draw();

            });
            $("#leadFlag").on('change.advanced', 'select', function () {
                var typeVal = $(this).find("option:selected").val();
                if (typeVal !== "") oTable.column(10).search(typeVal).draw();
                else oTable.column(9).search("").draw();
            });

        });
    };

    leadmanagerview.hideLeadTableColumns = function (hideAgentColumn, oTable) {
        if (hideAgentColumn) oTable.column(5).visible(false); // hide agent column for agent login
        oTable.column(8).visible(false); //Tag
        oTable.column(9).visible(false); //LeadType
        oTable.column(10).visible(false); //Flag
        oTable.column(11).visible(false); //LeadStatus
        oTable.column(12).visible(false); //Country
        oTable.column(13).visible(false); //ReferralAgent
    };
    leadmanagerview.getLeadTableCustomColumns = function () {
        return [{ "data": null, "width": "40px", "orderable": false },
                       { "data": "Name", "title": "Name", "orderable": true },
                        { "data": null, "title": "Contact Info", "width": "300px", "orderable": false },
                        { "data": "LeadStatusName", "width": "78px", "title": "Status", "orderable": true },
                        { "data": "LastActive", "width": "103px", "title": "Last Active", "orderable": true },
                        { "data": "AgentName", "title": "Agent Name", "orderable": true },
                        { "data": null, "width": "245px", "title": "Client Listing Portfolio", "orderable": false },
                        { "data": null, "width": "70px", "title": "Action", "orderable": false },
                        { "data": "Tag", "orderable": true },
                        { "data": "LeadType", "orderable": true },
                        { "data": "Flag", "orderable": true },
                        { "data": "LeadStatus", "orderable": true },
                        { "data": "Country", "orderable": true },
                        { "data": "ReferralAgent", "orderable": true }
       ];
    };
    leadmanagerview.preProcessLeadEle = function (ele) {

        ele["Country"] = "";
        ele["ReferralAgent"] = "";
        try {

            if (ele["ExtraInfo"]) {
                var extraInfo = JSON.parse(ele["ExtraInfo"]);
                var extraInfoOther = $.grep(extraInfo, function (o) {
                    return o.control == "other";
                });
                var referralAgent = extraInfoOther.filter(function (o) {
                    return o.othername.toLowerCase() == "otherreferralagents";
                });
                if (referralAgent.length > 0) {
                    ele["ReferralAgent"] = referralAgent[0].othervalue;
                }
                var country = extraInfoOther.filter(function (o) {
                    return o.othername.toLowerCase() == "othercountry";
                });
                if (country.length > 0) {
                    ele["Country"] = country[0].othervalue;
                }
            }

        } catch (ex) {
            console.log("parsing");
            console.log(ex);
        }
    };
    //END LEADMANAGER
    var leaddetailview = {};
    leaddetailview.init = function () {
        api.setViewCache("showExtraInfoOtherFields", true);
    };
    leaddetailview.addCustomLeadData = function (result) {

        var referralAgent = "";
        var country = "";

        try {
            var temp = result.ExtraInfoOther.filter(function (ele) {
                return ele.othername == "otherreferralagents";
            });

            if (temp.length > 0) {
                referralAgent = temp[0].othervalue;
            }

            temp = result.ExtraInfoOther.filter(function (ele) {
                return ele.othername == "othercountry";
            });

            if (temp.length > 0) {
                var countries = $.extend([], COUNTRIES);
                countries.unshift({ "name": "Abidjan", "value": "ABIDJAN" });
                
                country = countries.filter(function (ele) {
                    return ele.value == temp[0].othervalue;
                });
                if (country.length > 0) {
                    country = country[0].name;
                }
            }

        } catch (ex) {
            console.log(ex);
        }
        var html = '<tr>' +
            '<td class="blue"><div class="bold">Referral Agent</div></td>' +
                '<td><div>' + referralAgent + '</div></td> ' +
                    '<td class="blue"><div class="bold">Country</div></td>' +
                        '<td>' + country + '</td>' +
                            '</tr>';
        $("#detailLead .dataTable").append(html);
        var otherinfo = "";
        try {
            otherinfo = result.ExtraInfoOther.filter(function (ele) {
                return ele.othername != "otherreferralagents" && ele.othername != "othercountry";
            });
        } catch (ex) {
            console.log(ex);
        }


        if (otherinfo.length > 0) {
            html = "";
            if (otherinfo.length % 2 == 1) {
                otherinfo.push({ "othername": "", "othervalue": "" });
            }

            for (var i = 0; i < otherinfo.length; i += 2) {
                html += '<tr>' +
                            '<td class="blue"><div class="bold">' + otherinfo[i].othername + '</div></td>' +
                            '<td><div>' + otherinfo[i].othervalue + '</div></td> ' +
                            '<td class="blue"><div class="bold">' + otherinfo[i + 1].othername + '</div></td>' +
                            '<td>' + otherinfo[i + 1].othervalue + '</td>' +
                         '</tr>';

            }
            $(".dataTable").append(html);
        }



    };
    return {
        leadmanagerview: leadmanagerview,
        leaddetailview: leaddetailview,
        contactmanagerview:contactmanagerview
    };
});