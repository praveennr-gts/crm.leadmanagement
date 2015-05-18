define(["config", "api", "uimanager"], function (config, api, UIManager) {
    var dashboardview = {};
    var leaddetailview = {};

    leaddetailview.init = function () {

        $("body").on('click', "#btn_toCustomer", function (e) {
            convertToCustomer();
        });
        $("body").on('click', "#btn_toLost", function (e) {
            convertToLost();
        });
        $("body").on('click', "#btn_change_status", function (e) {
            changeStatus();
        });

    };
    dashboardview.init = function () {
        initWidgets($("#widgets"));

        api.getTeams(function (response) {
            if (response.Status) {
                var teams = response.Data.teams;
                var eleTeams = $("#teams");
                eleTeams.append("<label style='margin-right:10px'>Team: </label>");
                var select = $("<select/>").prop("name", "IdTeam").addClass("uniform");

                $.each(teams, function (ind, ele) {
                    select.append("<option value='" + ele.IdTeam + "'>" + ele.Name + "</option>");
                });

                eleTeams.append(select);

                select.uniform();
            }
        });

        $("body").on('change', "select[name='IdTeam']", function (e) {
            getActivityChart();
        });

        window.onresize = function () {
            if ($("#chartArea").is(":visible")) {
                getActivityChart();
            }
        };

        $("#chartReset").on("click", function () {

            $("[name='activitymode']:checked").checked = false;
            $("[name='activitymode']:checked").parent().removeClass("active");

            $("[name='activitymode']")[0].checked = true;
            $($("[name='activitymode']")[0]).parent().addClass("active");

            $("select[name='IdTeam']").val($("select[name='IdTeam'] option:first").val());
            $.uniform.update();
            getActivityChart();
        });

        $("#activitysummary [data-toggle=crm-buttons]").data("action", getActivityChart);
    };

    dashboardview.loadTab = function (tab) {
        if (tab == "#activitysummary") {
            $("#teams").show();
            getActivityChart();
        } else
            $("#teams").hide();

    };

    function initWidgets(parentContainer) {
        api.getWidgetsConfigurations({}, function (response) {
            if (response.Status) {
                var widgetConfigs = response.Data.widgetConfigs;
                if (widgetConfigs.length) {
                    $.each(widgetConfigs, function (ind, configOptions) {
                        //doing it here will allow us to see widget even if toolbars are not available
                        require(["modals/chartwidget-manager"], function (chartWidget) {
                            var widget = new chartWidget($.extend({}, { "parentContainer": parentContainer }, configOptions));
                            widget.init();
                        });
                    });
                }
            }
        });
    }

    function formatActivityData(data, activityArr) {
        var nameLeadLookup = {};
        data.forEach(function (ele) {
            if (!nameLeadLookup[ele.Name]) {
                nameLeadLookup[ele.Name] = ele.LeadCount;
            }
        });
        var agentArr = [];
        //var activityArr = ['Email Sent', 'Called - Conversation', 'Called - Conversation with Decision Maker', 'Called - Left Message', 'Note Added', 'Presentation Scheduled', 'Presentation Delivered', 'Call - Presentation Follow Up', 'Email - Presentation Follow Up', 'Proposal Delivered', 'Documentation Delivered'];
        var splitByName = function (data) {
            return data.reduce(function (a, b) {
                if (!a[b.Name]) { a[b.Name] = []; }
                a[b.Name].push(b);
                return a;
            }, {});
        };

        var agentObj = splitByName(data);

        for (var name in agentObj) {
            var agent = [];
            for (var i = 0; i < activityArr.length; i++) {
                agent.push(0);
            }

            agentObj[name].forEach(function (val, ind) {
                var activity = val.Activity;
                var count = val.Count;
                //var leadCount = val.LeadCount;
                for (var i = 0; i < activityArr.length; i++) {
                    if (activity == activityArr[i]) agent[i] = count;
                }
            });

            var activityTotal = agent.reduce(function (a, b) { return a + b; });

            agent.unshift(activityTotal + " [" + nameLeadLookup[name] + "] " + name);
            agent.push('');
            agentArr.push(agent);
        }
        return agentArr;
    }

    function getActivityChart() {
        var x = $("#chartArea").width();
        var mode = parseInt($("[name='activitymode']:checked").val() || 0);
        var idTeam = 0;
        var params = {};
        if ($("select[name='IdTeam']").length > 0) {
            idTeam = $("select[name='IdTeam']").val();
            $.extend(params, { IdTeam: idTeam });
        }
        api.getAgentActivitySummary($.extend({}, params, { TimeUnit: mode }), function (response) {
            if (response.Status) {
                var result = response.Data.activitySummary;
                if (result.length) {
                    api.getAllActivityType(params, function (resp) {
                        if (resp.Status) {
                            var activities = resp.Data.activityType.map(function (ele) {
                                return ele.Key;
                            });
                            var actvityArr = $.extend(true, [], activities);
                            actvityArr.unshift('Agents');
                            actvityArr.push({ role: 'style' });

                            var agentArr = formatActivityData(result, activities);
                            agentArr.unshift(actvityArr);

                            var data = google.visualization.arrayToDataTable(agentArr);
                            var options = {
                                width: x,
                                height: 280,
                                legend: { position: 'right', maxLines: 4, textStyle: { color: '#707070', fontSize: 11} },
                                bar: { groupWidth: '40%' },

                                colors: ['#9ECAE1',
                                    '#82B6D5',
                                    '#67A4C8',
                                    '#85A9BE',
                                    '#76A2BE',
                                    '#D4EE9F',
                                    '#B7D876',
                                    '#A5C663',
                                    '#89BA28',
                                    '#FFB7AA',
                                    '#DB735F',
                                    '#B0E7C8',
                                    '#E7B0CF',
                                    '#D3D694',
                                    '#9794D6',
                                    '#86DB65',
                                    '#D6A26D',
                                    '#EB88E2',
                                    '#88EB91',
                                    '#99F056',
                                    '#A90050',
                                    '#86DE43',
                                    '#A6DEED',
                                    '#D68A76',
                                    '#C1A5D6',
                                    '#D68A76',
                                    '#0CF2D4',
                                    '#33CCB8',
                                    '#FA8500',
                                    '#AB8C05',
                                    '#E0726C',
                                    '#E3A29F',
                                    '#DDC7ED',
                                    '#CEE8BA',
                                    '#B5ED8A'

                                ],
                                vAxis: { textStyle: { color: '#707070', fontSize: 11, bold: true }, titleTextStyle: { color: '#707070'} },
                                hAxis: { baselineColor: '#707070', textStyle: { color: '#707070', fontSize: 11 }, minValue: 10 },
                                chartArea: { width: '65%', height: '80%', left: 120, top: 30, right: 180 },
                                annotations: { alwaysOutside: true },
                                //animation: { duration: 1000, easing: 'out' },
                                isStacked: true
                            };

                            var chart = new google.visualization.BarChart(document.getElementById('chartArea'));


                            function selectHandler() {
                                var selectItem = chart.getSelection()[0];

                                if (selectItem && selectItem.row == null) {
                                    var col = selectItem.column;

                                    var selectedData = agentArr.map(function (ele, ind) {
                                        if (ind == 0) return ele;
                                        else {
                                            var newEle = [];
                                            var newTot;
                                            for (var i = 0; i < ele.length; i++) {
                                                newEle[i] = (i == col || i == 0) ? ele[i] : 0;
                                                if (i == 0 || i == col) {
                                                    newEle[i] = newTot = ele[i];
                                                } else {
                                                    newEle[i] = 0;
                                                }
                                            }
                                            //TODO: question to Brian
                                            //newEle[0] = newEle[0].replace(/\[(\d+)\]/g, "[" + newTot + "]");
                                            var leadcount = newEle[0].match(/\[(\d+)\]/g);

                                            newEle[0] = newEle[0].replace(/(\d+)\s\[(\d+)\]/g, newTot + " " + leadcount);
                                            return newEle;
                                        }
                                    });

                                    var newData = google.visualization.arrayToDataTable(selectedData);
                                    chart.draw(newData, options);
                                }
                            }

                            google.visualization.events.addListener(chart, 'select', selectHandler);
                            chart.draw(data, options);

                        } else {
                            $('#chartArea').html("No data returned.");
                        }
                    });
                }
            }
        });
    }
    //DASHBOARD

    //LEADDETAIL
    function convertToCustomer() {
        //we will update the lead status to convert to customer
        //and redirect to customer detail page
        var idLead = api.getViewCache("idLead");
        var modal = UIManager.loadModal('modal-convert-customer', { "title": "Convert To Customer" }, {}, function (formData, modalComplete) {
            api.convertToCustomer(idLead, formData, function (result) {
                modalComplete(result);
                if (result.Status) {
                    setTimeout(function () { UIManager.navigateTo("customerdetail", { id: idLead }); }, 500);
                }
            });
        });
        modal.modal("show");
    }
    function convertToLost() {
        var modal = UIManager.loadModal(
            'modal-convert-lost',
            { "title": "Convert To Lost", "reasons": ["Missing Feature", "Too Expensive", "Another Vendor", "Other"],
                competitors: ["Superlative", "Boston Logic", "Union Street", "Tribus", "Delta", "Other"]
            },
            { "Reason": "", Competitor: "", Comments: "" }, function (formData, modalComplete) {
                var params = $.extend({}, formData, { IdLead: api.getViewCache("idLead") });
                api.convertToLost(params, function (response) {
                    modalComplete(response);
                    if (response.Status) {
                        $("body").trigger("loadLeadData.addon");
                    }

                });
            });
        modal.modal("show");

    }

    function changeStatus() {
        var lead = api.getViewCache("leadContext");
        var leadstatus = "";
        if (lead.LeadStatus) {
            leadstatus = getValueByKey(api.getLeadStatus(), lead.LeadStatus);
        }
        var modal = UIManager.loadModal(
            'modal-change-status',
            { "title": "Change Lead Status", "reasons": ["Missing Feature", "Too Expensive", "Another Vendor", "Other"],
                competitors: ["Superlative", "Boston Logic", "Union Street", "Tribus", "Delta", "Other"],
                leadstatus: api.getLeadStatus()
            },
            { "Reason": "", Competitor: "", Comments: "", LeadStatus: leadstatus },
            function (formData, modalComplete) {
                var selectedStatus = getKeyByValue(api.getLeadStatus(), formData["LeadStatus"]);
                console.log(selectedStatus);
                var params = $.extend({}, formData, { IdLead: api.getViewCache("idLead") });
                switch (selectedStatus) {
                    case "Lost":
                        {
                            api.convertToLost(params, function (response) {
                                modalComplete(response);
                                if (response.Status) {
                                    $("body").trigger("loadLeadData.addon");
                                }

                            });
                            break;
                        }
                    case "Closed":
                        {
                            api.convertToCustomer(api.getViewCache("idLead"), formData, function (result) {
                                modalComplete(result);
                                if (result.Status) {
                                    setTimeout(function () { UIManager.navigateTo("customerdetail", { id: api.getViewCache("idLead") }); }, 500);
                                }
                            });
                            break;
                        }
                    default:
                        {

                            var leadData = $.extend({}, { IdLead: api.getViewCache("idLead"), Name: lead.Name, Email: lead.Email, Phone: lead.Phone, LeadType: getValueByKey(api.getLeadType(), lead.LeadType) }, formData);
                            api.updateLead(api.getViewCache("idLead"), leadData, function(response) {
                                if (response.Status) {
                                    $("body").trigger("loadLeadData.addon");
                                }
                            });
                            break;
                        }
                }

            });

        if (!modal.loaded) {
            modal.on("change", "select[name='LeadStatus']", function (e) {
                var status = getKeyByValue(api.getLeadStatus(), $(this).val());
                modal.find(".more-details").hide();
                modal.find(".more-details[data-status='" + status + "']").show();
            });
        }
        modal.find(".more-details").hide();
        modal.modal("show");

    }
    //ENDLEADDETAIL
    return {
        dashboardview: dashboardview,
        leaddetailview: leaddetailview
    };
});