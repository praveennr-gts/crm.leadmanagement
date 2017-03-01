define(["mustache", "uimanager", "addonmanager", "api", "modals/drip-recipient", "backbone", "ckeditor-jquery"],
    function (Mustache, UIManager, AddonManager, api, dripRecipient) {
        return Backbone.View.extend({
            el: "#mainContentView",

            initialize: function (options) {
                var me = this;
                AddonManager.getAddon(options.view, options, function (addon) {
                    api.setViewCache("addon", addon);
                    api.setViewCache("idWorkflow", options["id"]);
                    me.render(options);
                });
            },

            render: function (options) {
                this.renderBrowser(options);
                return this;
            },
            editWorkflow: function () {
                var getWorkflowById = $.proxy(this.getWorkflowById, this);
                var workflow = api.getViewCache("workflow");
                var name = workflow.Name;
                var description = workflow.Description;
                var modal = UIManager.loadModal('modal-create-workflow',
                    { title: "Update Workflow", caption: "Update Workflow", "edit": true },
                    {Name:name, Description:description},
                    function (formData, modalComplete) {
                        var params = $.extend({}, formData, { IdDripMarketingWorkflow: api.getViewCache("idWorkflow") });
                        api.updateDripMarketingWorkflow(params, function (response) {
                            if (response.Status) {
                                getWorkflowById();
                            }
                            modalComplete(response);
                        });
                    }, true);

                modal.modal("show");
              
            },
            getWorkflowById: function (callback) {
                api.getWorkflowById({ id: api.getViewCache("idWorkflow") }, function (response) {
                    if (response.Status) {
                        var workflow = response.Data.workflow;
                        $("#workflowDetails").html(Mustache.render($('#tpl_workflowDetails').html(), workflow));
                        api.setViewCache("workflow", workflow);
                        if (callback)
                            callback(workflow);
                    }
                });
            },
            renderBrowser: function (options) {

                var data = $.extend({}, options);
                this.$el.html(UIManager.getTemplate({ template: "workflowdetail", data: data }));
                UIManager.formatView(this);
                //hide buttons enable only if allow update
                $("#btnAddTask").parent().hide();
                $("#btnEditWorkflow").parent().hide();
                var callback = function (workflow) {
                    var allowUpdate = workflow["AllowUpdate"];
                    if (allowUpdate) {
                        $("#btnAddTask").parent().show();
                        $("#btnEditWorkflow").parent().show();
                    }
                    var oTableTasks = this.$("#workflowTasks table").DataTable({
                        "autoWidth": false,
                        "language": {
                            "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                            "emptyTable": "<span> No records found ...</span>"
                        },
                        "pagingType": "full_numbers",
                        "dom": "t<\"table-footer\"p>",
                        "ajax": function (data, callback) {
                            api.getWorkflowTasks({ id: api.getViewCache("idWorkflow") }, function (result) {
                                if (result.Status) {
                                    api.setViewCache("workflowTasks", result.Data.workflowTasks);
                                    callback({ "data": result.Data.workflowTasks });
                                }
                            });
                        },
                        "columns": [
                            { "data": null, "width": "400px" },
                            { "data": "WorkflowTaskDescription" },
                            { "data": null, "width": "260px" },
                            { "data": null, "width": "120px" }
                        ],
                        "columnDefs": [
                            { "orderable": false, "targets": [1, 2, 3] },
                            { "className": "center", "targets": [3] }
                        ],
                        "rowCallback": function (nRow, aData) {
                            var link = $('td:eq(3)', nRow).length == 1 ? "<a href='javascript:void(0);' data-idtask='" + aData.IdDripMarketingWorkflowTask + "' class='editworkflowtask'>" + aData.CalendarEvent_Title + "</a>" : aData.CalendarEvent_Title;
                            var actionhtml = "<button class='tip btn btn-green editworkflowtask' title='Edit' data-idtask='" + aData.IdDripMarketingWorkflowTask + "'><i class='icon-edit'></i></button>&nbsp;" +
                                             "<button class='tip btn btn-red removeworkflowtask' title='Remove' data-idtask='" + aData.IdDripMarketingWorkflowTask + "' data-idworkflow='" + aData.IdDripMarketingWorkflow + "'><i class='icon-trash'></i></button>";

                            if (!allowUpdate) {
                                actionhtml = "<button class='tip btn btn-blue previewworkflowtask' title='Preview' data-idtask='" + aData.IdDripMarketingWorkflowTask + "'><i class='icon-eye-open'></i></button>&nbsp;";
                            }

                            $('td:eq(0)', nRow).html(aData.TaskType == 10 ? "<i class='icon-envelope-alt'/> " + aData.Email_Subject : "<i class='icon-calendar' /> " + link);
                            $('td:eq(1)', nRow).html(aData.WorkflowTaskDescription);
                            if (api.getViewCache("workflow").FixedDate) {
                                $('td:eq(2)', nRow).html("Starts on " + aData.DisplayScheduledDate);
                            } else {
                                var unit = getValueByKey([{ Key: 10, Value: "day(s)" }, { Key: 20, Value: "week(s)" }, { Key: 30, Value: "month(s)" }, { Key: 40, Value: "year(s)" }], aData.DelayUnit);
                                $('td:eq(2)', nRow).html("Starts in " + aData.DelayValue + " " + unit  );
                            }
                            
                            $('td:eq(3)', nRow).html(actionhtml);

                        },
                        "footerCallback": function (thead, data, start, end, display) {
                            $("#lbl_count_tasks").html(display.length);
                        }
                    });

                    /* if (!allowUpdate) {
                    oTableTasks.column(3).visible(false);
                    }*/

                    var oTableRecipients = this.$("#workflowRecipients table").DataTable({
                        "autoWidth": false,
                        "lengthChange": false,
                        "language": {
                            "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                            "emptyTable": "<span> No records found ...</span>"
                        },
                        "pagingType": "full_numbers",
                        "dom": "<\"table-header\">t<\"table-footer\"ip>",
                        "ajax": function (data, callback) {
                            api.getCampaigns({ campaigntype: CampaignTypeEnum.DRIPMARKETING }, function (response) {
                                if (response.Status) {
                                    var result = response.Data.campaigns;
                                    result = result.filter(function (ele) {
                                        return ele.IdDripMarketingWorkflow == api.getViewCache("idWorkflow");
                                    });
                                    api.setViewCache("recipients", result);
                                    console.log(result);
                                    callback({ "data": result });
                                }
                            });
                        },
                        "columns": [
                            { "data": "LeadName", "width": "400px" },
                            { "data": "DateCreated", "width": "190px" },
                            { "data": "StartDate", "width": "200px" },
                            { "data": null },
                            { "data": "Id", "width": "120px" }
                        ],
                        "columnDefs": [
                            { "orderable": false, "targets": [1, 2, 3] },
                            { "className": "center", "targets": [2, 4] }
                        ],
                        "rowCallback": function (nRow, aData) {
                            var actionhtml = "<button class='tip btn-massemail-detail btn btn-blue' title='Details' data-id='" + aData.Id + "' data-start='" + aData.StartDate + "'><i class='icon-book'></i></button>&nbsp;" +
                                             "<button class='tip btn btn-red delete' title='Remove' data-id='" + aData.Id + "'><i class='icon-trash'></i></button>";
                            $('td:eq(3)', nRow).html(aData.Sequence + " out of " + aData.MaxSequence);
                            $('td:eq(4)', nRow).html(actionhtml);
                            $(nRow).find(".tip").tooltip("destroy").tooltip();
                        },
                        "fnFooterCallback": function (nFoot, aData, iStart, iEnd, aiDisplay) {
                            $("#lbl_count_recipients").html(aiDisplay.length);
                        }
                    });
                    $("#workflowRecipients .table-header").addClass("clearfix").append('<div id="tableFilter" class="clearfix"><label>Search:&nbsp;&nbsp;</label><input type="text" /></div>');
                    $("#tableFilter").on('keyup', 'input', function () {
                        oTableRecipients.column(0).search(this.value).draw();
                    });
                };

                this.getWorkflowById(callback);
            },

            events: {
                "click .removeworkflowtask": "removeTask",
                "click .previewworkflowtask": "previewWorkflowTask",
                "click #btnAddTask": "addTask",
                "click #btnAddRecipient": "addRecipient",
                "click .editworkflowtask": "editTask",
                "click .delete": "inactivateDripMarketingCampaign",
                "click .btn-massemail-detail": "displayWorkflow",
                "click #btnEditWorkflow":"editWorkflow"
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

                                        break;
                                    }
                                case 20:
                                    {
                                        name = wf.Title;
                                        type = "calendar";
                                        color = "gold";
                                        description = wf.Description;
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

                                        calendarEventDetails["EventDescription"] = wf.CalendarEvent_Description;
                                        calendarEventDetails["EventTitle"] = wf.CalendarEvent_Title;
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
                                console.log(Mustache.render($('#tpl_edit').html(), obj));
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
                                            $(".jstitle[data-id='" + api.getViewCache("currentEvent").id + "']").text(o.calendarEventDetails.title);
                                            $(".jsdescription[data-id='" + api.getViewCache("currentEvent").id + "']").text(o.calendarEventDetails.title);

                                            dripMarketing.steps[api.getViewCache("currentEvent").id].calendarEventDetails["EventDescription"] = params.description;
                                            dripMarketing.steps[api.getViewCache("currentEvent").id].calendarEventDetails["EventTitle"] = params.title;

                                            Growl.success({ title: "Success", text: response.Message });
                                        } else {
                                            Growl.error({ title: "Error", text: response.Message });
                                        }
                                    });
                                }
                                ;
                                active(false);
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
                        $("#workflowRecipients table").DataTable().ajax.reload();
                    } else {
                        UIManager.promptResult({ Status: false , Message:""}, "Error Archiving DripMarketing Campaign");
                    }
                });
            },
            addRecipient: function () {

                if (!this.wizardRecipient) {
                    console.log("workflow");
                    console.log(api.getViewCache("workflow"));
                    this.wizardRecipient = new dripRecipient({ workflow: api.getViewCache("workflow") });
                }
                var callback = function () {
                    $("#workflowRecipients table").DataTable().ajax.reload();
                };
                this.wizardRecipient.showWizard({ callback: callback }, $("#btnAddRecipient > span"), $("<span/>").append("<i class='icon-spinner icon-spin'></i>"));
            },
            removeTask: function (e) {
                var getWorkflowById = $.proxy(this.getWorkflowById, this);
                var idTask = $(e.currentTarget).data("idtask");
                var idWorkflow = $(e.currentTarget).data("idworkflow");
                var modal = UIManager.loadModal('modal-confirmation', { title: "Confirm", what: 'task' }, {}, function (formData, modalComplete) {
                    api.removeWorkflowTask({ idWorkflow: idWorkflow, idTask:idTask }, function (response) {
                        if (response.Status) {
                            $("#workflowTasks table").DataTable().ajax.reload();
                            getWorkflowById();
                        }
                        UIManager.promptResult(response, "Remove Workflow Task");
                    });
                });
                modal.modal("show");
            },
            addTask: function () {
                var getWorkflowById = $.proxy(this.getWorkflowById, this);
                var modal = UIManager.loadModal('modal-workflowtask',
                    { title: "Add Workflow Task", updatemode: true, FixedDate:api.getViewCache("workflow").FixedDate },
                    {},
                    function (formData, modalComplete) {

                        var body = api.getViewCache("ckeditor").getData();
                        var params = $.extend({}, { Email_Body: body, IdDripMarketingWorkflow: api.getViewCache("idWorkflow") }, formData);
                        console.log(JSON.stringify(params));
                        api.createDripMarketingWorkflowTask(params, function (response) {
                            if (response.Status) {
                                $("#workflowTasks table").DataTable().ajax.reload();
                                //TODO: adding new task - recipients current scheduled tasks - should it affect the workflow for existing recipients? 
                                $("#workflowRecipients table").DataTable().ajax.reload();
                                getWorkflowById();
                            }
                            modalComplete(response);
                        });
                    }, true);
                if (!modal.loaded) {
                    modal.find("#TaskType").on("change", function () {
                        var selected = $(this).find("option:selected");
                        modal.find("[data-type='10']").hide();
                        modal.find("[data-type='20']").hide();
                        modal.find("[data-type='" + selected.val() + "']").show();
                    });


                }
                api.setViewCache("ckeditor", CKEDITOR.replace("myEditor", {
                    customConfig: '../ckeditor/config_full.js'
                }));
                api.getViewCache("ckeditor").setData("");
                modal.modal("show");

                modal.find("[data-type='20']").hide();

            },
            previewWorkflowTask: function (e) {
                var idTask = $(e.currentTarget).data("idtask");
                var task = api.getViewCache("workflowTasks").filter(function (w) {
                    return w.IdDripMarketingWorkflowTask == idTask;
                });
                var defaults = $.extend({}, task[0]);
                var modal = UIManager.loadModal('modal-workflowtask',
                    { title: "Workflow Task", updatemode: false },
                    defaults,
                    function () {
                        return;
                    }, true);
                if (!modal.loaded) {
                    modal.find("#TaskType").on("change", function () {
                        var selected = $(this).find("option:selected");
                        modal.find("[data-type='10']").hide();
                        modal.find("[data-type='20']").hide();
                        modal.find("[data-type='" + selected.val() + "']").show();
                    });
                    api.setViewCache("ckeditor", CKEDITOR.replace("myEditor", {
                        customConfig: '../ckeditor/config_simple.js'
                    }));
                    //for some reason if you call setReadOnly not all objects are set (for example editable...)
                    CKEDITOR.on('instanceReady', function (ev) {
                        ev.editor.setReadOnly(true);
                    });
                }
                modal.find("[data-type='10']").hide();
                modal.find("[data-type='20']").hide();
                modal.find("[data-type='" + defaults["TaskType"] + "']").show();
                api.getViewCache("ckeditor").setData(defaults["Email_Body"]);
                modal.modal("show");
            },
            editTask: function (e) {
                var getWorkflowById = $.proxy(this.getWorkflowById, this); 
                var idTask = $(e.currentTarget).data("idtask");
                var task = api.getViewCache("workflowTasks").filter(function (w) {
                    return w.IdDripMarketingWorkflowTask == idTask;
                });
                var defaults = $.extend({},  task[0]);
                var modal = UIManager.loadModal('modal-workflowtask',
                    { title: "Edit Workflow Task", updatemode: true, FixedDate: api.getViewCache("workflow").FixedDate },
                    defaults,
                    function (formData, modalComplete) {
                        var params = $.extend({}, { "Email_Body": api.getViewCache("ckeditor").getData(),
                            "IdDripMarketingWorkflow": api.getViewCache("idWorkflow"),
                            "IdDripMarketingWorkflowTask": idTask
                        }, formData);
                        api.updateDripMarketingWorkflowTask(params, function (response) {
                            if (response.Status) {
                                $("#workflowTasks table").DataTable().ajax.reload();                                
                                getWorkflowById();
                            }
                            modalComplete(response);
                        });
                    }, true);
                if (!modal.loaded) {
                    modal.find("#TaskType").on("change", function () {
                        var selected = $(this).find("option:selected");
                        modal.find("[data-type='10']").hide();
                        modal.find("[data-type='20']").hide();
                        modal.find("[data-type='" + selected.val() + "']").show();
                    });
                    api.setViewCache("ckeditor", CKEDITOR.replace("myEditor", {
                        customConfig: '../ckeditor/config_full.js'
                    }));
                }
                modal.find("[data-type='10']").hide();
                modal.find("[data-type='20']").hide();
                modal.find("[data-type='" + defaults["TaskType"] + "']").show();
                api.getViewCache("ckeditor").setData(defaults["Email_Body"]);
                modal.modal("show");
            }

        });
    });