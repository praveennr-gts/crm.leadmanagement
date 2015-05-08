define(["uimanager", "api", "backbone"], function (UIManager, api) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            this.render(options);
        },

        render: function (options) {
            if (options.isMobile) {
                this.renderMobile(options);
            }
            else {
                this.renderBrowser(options);
            }

            return this;
        },

        renderBrowser: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "dripmarketingmanager", data: options }));
            UIManager.formatView(this);

            var tableDefaults = {
                "autoWidth": false,
                "lengthChange": false,
                "language": {
                    "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "emptyTable": "<span> No records found ...</span>"
                },
                "pagingType": "full_numbers",
                "dom": "<\"table-header\">t<\"table-footer\"ip>"
            };

            var listTableConfig = $.extend(tableDefaults, {
                "ajax": function (data, callback) {
                    api.getCampaigns({ campaigntype: CampaignTypeEnum.DRIPMARKETING }, function (response) {
                        if (response.Status) {
                            var result = response.Data.campaigns;
                            callback({ "data": result });
                        }
                    });
                },
                "columns": [
                    { "data": "Name" },
                    { "data": "DateCreated", "width": "120px" },
                    { "data": "StartDate", "width": "100px" },
                    { "data": null },
                    { "data": "Id", "width": "120px" }

                ],
                "columnDefs": [
                    { "orderable": false, "targets": [2, 3] },
                    { "className": "center", "targets": [2, 3, 4] }

                ],
                "rowCallback": function (nRow, aData) {
                    $('td:eq(3)', nRow).html(aData.Sequence + " out of " + aData.MaxSequence);
                    var actionhtml = "<button class='tip btn-massemail-detail btn btn-blue' title='Details' data-id='" + aData.Id + "' data-start='" + aData.StartDate + "'><i class='icon-book'></i></button> <button class='tip btn btn-red delete' title='Archive' data-id='" + aData.Id + "'><i class='icon-remove'></i></button>";
                    $('td:eq(4)', nRow).html(actionhtml);
                    $(nRow).find(".tip").tooltip("destroy").tooltip();
                },
                "fnFooterCallback": function (nFoot, aData, iStart, iEnd, aiDisplay) {
                    $("#lbl_count").html(aiDisplay.length);
                }
            });

            var dripMarketingTable = $("#myDripMarketing table").DataTable(listTableConfig);
            $("#myDripMarketing .table-header").addClass("clearfix").append('<div id="tableFilter" class="clearfix"><label>Search:</label><input type="text" /></div>');

            $("#tableFilter").on('keyup change', 'input', function () {
                dripMarketingTable.column(0).search(this.value).draw();
            });
        },

        renderMobile: function (options) {
            this.$el.html(UIManager.getTemplate({ template: "massemailmanager", data: options }));
            UIManager.formatView(this);

            var tableDefaults = {
                "autoWidth": false,
                "lengthChange": false,
                "language": {
                    "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                    "emptyTable": "<span> No records found ...</span>"
                },
                "pagingType": "full_numbers",
                "dom": "<\"table-header\">t<\"table-footer\"ip>"
            };

            var listTableConfig = $.extend(tableDefaults, {
                "ajax": function (data, callback) {
                    api.getCampaigns({ campaigntype: CampaignTypeEnum.DRIPMARKETING }, function (response) {
                        if (response.Status) {
                            var result = response.Data.campaigns;
                            callback({ "data": result });
                        }
                    });
                },
                "columns": [
                   { "data": "Name" },
                   { "data": "StartDate", "width": "100px" },
                   { "data": null },
                   { "data": "Id", "width": "120px" }
                ],
                "columnDefs": [
                    { "orderable": false, "targets": [2] },
                    { "className": "center", "targets": [2, 3] }

                ],
                "rowCallback": function (nRow, aData) {
                    $('td:eq(2', nRow).html(aData.Sequence + " out of " + aData.MaxSequence);
                    var actionhtml = "<button class='tip btn-massemail-detail btn btn-blue' title='Details' data-id='" + aData.Id + "' data-start='" + aData.StartDate + "'><i class='icon-book'></i></button><button class='tip btn btn-red delete' title='Archive' data-id='" + aData.Id + "'><i class='icon-remove'></i></button>";
                    $('td:eq(3)', nRow).html(actionhtml);
                    $(nRow).find(".tip").tooltip("destroy").tooltip();
                },
                "fnFooterCallback": function (nFoot, aData, iStart, iEnd, aiDisplay) {
                    $("#lbl_count").html(aiDisplay.length);
                }
            });

            var dripMarketingTable = $("#myDripMarketing table").DataTable(listTableConfig);
            $("#myDripMarketing .table-header").addClass("clearfix").append('<div id="tableFilter" class="clearfix"><label>Search:</label><input type="text" /></div>');

            $("#tableFilter").on('keyup change', 'input', function () {
                dripMarketingTable.column(0).search(this.value).draw();
            });
        },

        events: {
            //"click .btn-massemail-detail": "navigateToDetail",
            "click .btn-massemail-detail": "displayWorkflow",
            "click .delete": "inactivateMassEmailCampaign"
        },

        //        navigateToDetail: function (e) {
        //            var id = $(e.currentTarget).closest("button").data("id");
        //            UIManager.navigateTo("DripMarketingDetail", { id: id });
        //        },

        displayWorkflow: function (e) {
            //console.log($(e.currentTarget).data("id"));
            var idcampaign = $(e.currentTarget).data("id");
            var startdate = $(e.currentTarget).data("start");
            var fromStart = new Date(startdate);

            var dripMarketing = {};
            dripMarketing.steps = [];
            var templates = [];
            api.getWorkflowData({ "idcampaign": idcampaign }, function (response) {

                if (response.Status) {
                    $.each(response.Data.workflowdata, function (ind, wf) {
                        var date = new Date();
                        date.setDate(fromStart.getDate() + wf.DelayInDays);
                        date = getShortDateString(date) + " " + getShortTimeString(date);
                        var name = "";
                        var type = "";
                        var description = "";
                        var color = "";
                        switch (wf.TaskType) {
                            case 10:
                                {
                                    name = wf.Title;
                                    type = "email";
                                    description = wf.Description;
                                    break;
                                }
                            case 20:
                                {
                                    name = wf.CalendarEvent_Title;
                                    type = "calendar";
                                    color = "gold";
                                    description = wf.CalendarEvent_Description;
                                    break;
                                }
                            default:
                                {
                                    name = wf.Title;
                                    type = "email";
                                    color = "beige";
                                    description = wf.Description;
                                    break;
                                }
                        }
                        dripMarketing.steps.push({
                            "id": ind,
                            "eventtype": type,
                            "name": name,
                            "description": description,
                            "date": date,
                            "idemailtemplate": wf.Email_IdEmailTemplate
                        });


                        templates.push({
                            "id": ind,
                            "time": wf.TaskTime == 0 ? "Same Day" : wf.TaskTime + (wf.TaskTime > 1 ? " days" : " day"),
                            "figure": type,
                            "color": color,
                            "name": name
                        });
                    });

                    var modalDefaults = '';
                    var modalCallback = function (formData, modalComplete) {
                        //modal callback
                    };


                    /*                     dripMarketing.steps = [{
                    "id": 0,
                    "eventtype": "calendar",
                    "name": "recap event",
                    "description": "Introducing agent, discussing any questions about inquired property and criteria in general. Email available open houses that match clients criteria.",
                    "date": "11/23/2015"
                    }, {
                    "id": 1,
                    "eventtype": "email",
                    "name": "event summary email",
                    "image": ""
                    }, {
                    "id": 2,
                    "eventtype": "calendar",
                    "name": "paper offer",
                    "description": "Sed ut perspiciatis unde omnis iste natus error sit voluptatem accusantium doloremque laudantium, totam rem aperiam, eaque ipsa quae ab illo inventore veritatis et quasi architecto beatae vitae dicta sunt explicabo. Nemo enim ipsam voluptatem quia voluptas sit aspernatur aut odit aut fugit, sed quia consequuntur magni dolores eos qui ratione voluptatem sequi nesciunt.",
                    "date": "11/23/2015"
                    }];
                    "Template": [{ id: 0, time: "5 days", figure: "calendar", color: "gold", name: "recap event" },
                    { id: 1, time: "2 days", figure: "email", color: "beige", name: "event summary email" },
                    { id: 2, time: "4 hours", figure: "calendar", color: "gold", name: "paper offer"}]*/

                    var modal = UIManager.loadModal('modal-drip-workflow',
                { title: 'Drip Marketing Workflow', "Template": templates },
                 modalDefaults,
                 modalCallback);

                    modal.modal("show");
                    if (!modal.loaded) {
                        $(".js-event-figure").on('click', function () {

                            var obj = dripMarketing.steps[this.id];

                            var html = '';
                            if (obj.eventtype == 'calendar') {
                                //TODO: rdumitrescu test if values are available
                                html += '<h1 class="gold">' + obj.name + '</h1>' +
                                '<div class="details__description details__common">' +
                                    '<h2>Decription:</h2>' +
                                    '<div>' + obj.description + '</div>' +
                                '</div>' +
                                '<div class="details__date details__common">' +
                                    '<h2>Date:</h2>' +
                                    '<div>' + obj.date + '</div>' +
                                '</div>' +
                                '<div class="details__type details__common">' +
                                    '<h2>Type:</h2>' +
                                    '<div>' + obj.eventtype + '</div>' +
                                '</div>';
                                $(".js-marketing-details").empty().append(html).addClass("visible");
                                $(".js-marketing-notice").hide();
                            } else {
                                var imgSrc = "/includes/images/templatescreen-sample.png";
                                var name = obj.name;
                                console.log("template id is " + obj.idemailtemplate);

                                api.getTemplate({ IdEmailTemplate: 176 }, function (data) {
                                    if (data.Status) {
                                        var temp = data.Data.template;
                                        console.log(temp);
                                        if (temp.PreviewImageUrl) {
                                            imgSrc = temp.PreviewImageUrl;
                                            name = temp.Subject;
                                        }
                                    }
                                    html += '<h1 class="beige">' + name + '</h1>' +
                                    '<div class="details__image">' +
                                    '<img src="' + imgSrc + '">' +
                                    '</div>';
                                    $(".js-marketing-details").empty().append(html).addClass("visible");
                                    $(".js-marketing-notice").hide();
                                });

                            };

                        });
                    }
                }
            });

            /*var id = $(e.currentTarget).closest("button").data("id");
            window.open('/ViewDripMarketingWorkflow.aspx?idcampaign=' + id, 'WorkflowChart', "width=550, height=750, scrollbars=yes");*/
        },

        inactivateDripMarketingCampaign: function (e) {
            var id = $(e.currentTarget).closest("button").data("id");
            var params = $.extend({}, { idcampaign: id, status: false, campaigntype: CampaignTypeEnum.DRIPMARKETING });
            api.updateCampaignStatus(params, function (response) {
                if (response.Status) {
                    UIManager.promptResult({ Status: true }, "Success Archiving DripMarketing Campaign");
                    var oTable = $("#myDripMarketing table").DataTable();
                    oTable.ajax.reload();
                } else {
                    UIManager.promptResult({ Status: false }, "Error Archiving DripMarketing Campaign");
                }
            });
        }
    });
});