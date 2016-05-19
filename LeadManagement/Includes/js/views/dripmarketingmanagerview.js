define(["uimanager", "addonmanager", "api", "mustache", "ckeditor-jquery", "backbone"], function (UIManager, AddonManager, api, Mustache) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            var me = this;

            AddonManager.getAddon(options.view, options, function (addon) {
                api.setViewCache("addon", addon);
                api.setViewCache("currentEvent", null);
                me.render(options);
            });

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

            $("#tableFilter").on('keyup', 'input', function () {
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

            $("#tableFilter").on('keyup', 'input', function () {
                dripMarketingTable.column(0).search(this.value).draw();
            });
        },

        events: {
            //"click .btn-massemail-detail": "navigateToDetail",
            "click .btn-massemail-detail": "displayWorkflow",
            "click .delete": "inactivateDripMarketingCampaign",
            "click #testupdate": "updateDripMarketingCampaign"
        },

        //        navigateToDetail: function (e) {
        //            var id = $(e.currentTarget).closest("button").data("id");
        //            UIManager.navigateTo("DripMarketingDetail", { id: id });
        //        },
        updateDripMarketingCampaign: function () {
            api.updateDripMarketingCampaign({ "subject": "TEST SUBJECT", "body": "body body body", "IdDripEmail": "2581" }, function (result) {
                console.log(result);
            });
        },
        displayWorkflow: function (e) {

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

                        var today = new Date();
                        today.setHours(0, 0, 0, 0);

                        var name = "";
                        var type = "";
                        var description = "";
                        var color = "";
                        var dripEmailDetails = null;
                        var calendarEventDetails = null;
                        switch (wf.TaskType) {
                            case 10:
                                {
                                    name = wf.Title;
                                    type = "email";
                                    color = "beige";
                                    description = wf.Description;
                                    dripEmailDetails = {};
                                    dripEmailDetails["IdDripEmail"] = wf.IdDripEmail;
                                    dripEmailDetails["ScheduledDate"] = wf.DripEmail_ScheduledDate;
                                    dripEmailDetails["Body"] = wf.DripEmail_Body;
                                    dripEmailDetails["Subject"] = wf.DripEmail_Subject;
                                    dripEmailDetails["ProcessStatus"] = wf.DripEmail_ProcessStatus;
                                    //dripEmailDetails["IdEmailTemplate"] = wf.Email_IdEmailTemplate;
                                    break;
                                }
                            case 20:
                                {
                                    name = wf.CalendarEvent_Title != '' ? wf.CalendarEvent_Title : wf.Title;
                                    type = "calendar";
                                    color = "gold";
                                    description = wf.CalendarEvent_Description;
                                    calendarEventDetails = {};
                                    var cStartdate = new Date(wf.Calendar_StartDate);
                                    var cEnddate = new Date(wf.Calendar_EndDate);
                                    calendarEventDetails["StartDate"] = getShortDateString(cStartdate) + " " + getShortTimeString(cStartdate);
                                    calendarEventDetails["EndDate"] = getShortDateString(cEnddate) + " " + getShortTimeString(cEnddate);
                                    var eventstatus = {};
                                    if (wf.Calendar_IdEventStatus == 10) {
                                        if (cStartdate.getDate() < today.getDate()) {
                                            eventstatus["label"] = "label-warning";
                                            eventstatus["title"] = "Past Due";
                                        } else if (cStartdate.getDate() == today.getDate()) {
                                            eventstatus["label"] = "label-primary";
                                            eventstatus["title"] = "Current";
                                        } else {
                                            eventstatus["label"] = "label-primary";
                                            eventstatus["title"] = "Future";
                                        }
                                    } else if (wf.Calendar_IdEventStatus == 100) {
                                        eventstatus["label"] = "label-success";
                                        eventstatus["title"] = "Completed";
                                    } else // -10
                                    {
                                        eventstatus["label"] = "label-error";
                                        eventstatus["title"] = "Deleted";
                                    }
                                    calendarEventDetails["eventstatus"] = eventstatus;
                                    calendarEventDetails["IdCalendarEvent"] = wf.IdCalendarEvent;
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
                            //"idemailtemplate": wf.Email_IdEmailTemplate,
                            "dripEmailDetails": dripEmailDetails,
                            "calendarEventDetails": calendarEventDetails
                        });


                        templates.push({
                            "id": ind,
                            "time": wf.TaskTime == 0 ? "Same Day" : wf.TaskTime + (wf.TaskTime > 1 ? " days" : " day"),
                            "description": description,
                            "figure": type,
                            "color": color,
                            "name": name,
                            "allowUpdate": wf.AllowUpdate,
                            "dripEmailDetails": dripEmailDetails
                        });
                    });

                    var modalDefaults = '';
                    var modalCallback = function (formData, modalComplete) {
                        //modal callback
                    };


                    var modal = UIManager.loadModal('modal-drip-workflow',
                                { title: 'Workflow', "Template": templates },
                                modalDefaults,
                                modalCallback, true);

                    modal.modal("show");
                    if (!modal.loaded) {

                        var active = function (active) {
                            //hide or show edit panel
                            var one = modal.find(".js-one");
                            var two = modal.find(".js-two");
                            if (active) {
                                one.hide(); two.show();
                            } else {
                                one.show(); two.hide();
                            };
                        }

                        modal.find(".js-edit-event").on('click', function () {
                            var obj = dripMarketing.steps[this.id];
                            modal.find(".js-edit-page").empty().append(Mustache.render($('#tpl_edit').html(), obj));
                            active(true);
                            if (obj.eventtype == 'email') {
                                CKEDITOR.replace("textarea-edit", { customConfig: '../ckeditor/config_generate-template.js' });
                            }
                            api.setViewCache("currentEvent", obj);
                        });

                        modal.find(".js-back").on('click', function () {
                            active(false);
                        });

                        modal.find(".js-save").on('click', function () {
                            var o = api.getViewCache("currentEvent");
                            if (o.eventtype == 'email') {
                                var params = {
                                    "subject": modal.find('.js-subject').val(),
                                    "body": CKEDITOR.instances['textarea-edit'].getData(),
                                    "IdDripEmail": o.dripEmailDetails.IdDripEmail
                                };
                                api.updateDripMarketingCampaign(params, function (result) {
                                    if (response.Status) {
                                        UIManager.promptResult({ Status: true }, "Updating campaign");

                                        dripMarketing.steps[api.getViewCache("currentEvent").id].dripEmailDetails.Body = params.body;
                                        dripMarketing.steps[api.getViewCache("currentEvent").id].dripEmailDetails.Subject = params.subject;

                                    } else {
                                        UIManager.promptResult({ Status: false }, "Updating campaign");
                                    }
                                });
                            } else {
                                var params = {
                                    "idevent": o.calendarEventDetails.IdCalendarEvent,
                                    "title": modal.find('.js-title').val(),
                                    "description": modal.find('.js-description').val()
                                };
                                api.editCalendarEvent(params, function (response) {
                                    
                                    if (response.Status) {
                                        UIManager.promptResult({ Status: true }, "Updating campaign");
                                        $(".jstitle[data-id='" + api.getViewCache("currentEvent").id + "']").text(params.title);
                                        $(".jsdescription[data-id='" + api.getViewCache("currentEvent").id + "']").text(params.description);

                                        dripMarketing.steps[api.getViewCache("currentEvent").id].description = params.description;
                                        dripMarketing.steps[api.getViewCache("currentEvent").id].name = params.title;
                                        
                                        console.log(dripMarketing.steps[api.getViewCache("currentEvent").id]);
                                    }
                                });
                            };
                            active(false);
                        })
                    }
                }
            });

            /*var id = $(e.currentTarget).closest("button").data("id");
            window.open('/ViewDripMarketingWorkflow.aspx?idcampaign=' + id, 'WorkflowChart', "width=550, height=750, scrollbars=yes");*/
        },

        inactivateDripMarketingCampaign: function (e) {
            var id = $(e.currentTarget).closest("button").data("id");
            var oTable = $("#myDripMarketing table").DataTable();
            var nRow = $(e.currentTarget).closest("tr")[0];
            var params = $.extend({}, { idcampaign: id, status: false, campaigntype: CampaignTypeEnum.DRIPMARKETING });
            api.updateCampaignStatus(params, function (response) {
                if (response.Status) {
                    UIManager.promptResult({ Status: true }, "Success Archiving DripMarketing Campaign");
                    oTable.row(nRow).remove().draw();
                } else {
                    UIManager.promptResult({ Status: false }, "Error Archiving DripMarketing Campaign");
                }
            });
        }
    });
});