define(["mustache", "uimanager", "addonmanager", "api", "modals/drip-recipient", "modals/generate-template-workflow", "backbone", "ckeditor-jquery"],
    function (Mustache, UIManager, AddonManager, api, dripRecipient, generateTemplate) {
        return Backbone.View.extend({
            el: "#mainContentView",

            initialize: function (options) {
                var me = this;
                AddonManager.getAddon(options.view, options, function (addon) {
                    api.setViewCache("addon", addon);
                    api.setViewCache("idWorkflow", options["id"]);
                    me.render(options);
                    api.setViewCache("IdWebsite", options.UserDetail.IdWebsite);
                });
            },

            render: function (options) {
                this.renderBrowser(options);
                return this;
            },

            renderBrowser: function (options) {
                var data = $.extend({}, options);
                this.$el.html(UIManager.getTemplate({ template: "workflowdetail", data: data }));
                UIManager.formatView(this);
                //var modal = UIManager.loadModal('modal-template-workflow');
                //hide add recipient button only if there are tasks
                $("#btnAddRecipient").parent().hide();
                //hide buttons enable only if allow update
                $(".js-add-task").parent().hide();
                $("#btnEditWorkflow").parent().hide();
                var callback = function (workflow) {
                    var isBirthdayWorkflow = workflow["Name"].toUpperCase().indexOf("BIRTHDAY") > -1;
                    var allowUpdate = workflow["AllowUpdate"];
                    if (allowUpdate) {
                        $(".js-add-task").parent().show();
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
                                    var tasks = result.Data.workflowTasks;
                                    if (tasks.length <= 0 || isBirthdayWorkflow)
                                        $("#btnAddRecipient").parent().hide();
                                    else
                                        $("#btnAddRecipient").parent().show();

                                    api.setViewCache("workflowTasks", tasks);
                                    callback({ "data": tasks });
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
                            var link = $('td:eq(3)', nRow).length == 1 ? "<a href='javascript:void(0);' data-idtask='" + aData.IdDripMarketingWorkflowTask + "' class='js-edit-workflowtask'>" + aData.CalendarEvent_Title + "</a>" : aData.CalendarEvent_Title;
                            var actionhtml = "<button class='tip btn btn-green js-edit-workflowtask' title='Edit' data-idtask='" + aData.IdDripMarketingWorkflowTask + "'><i class='icon-edit'></i></button>&nbsp;" +
                                             "<button class='tip btn btn-red removeworkflowtask' title='Remove' data-idtask='" + aData.IdDripMarketingWorkflowTask + "' data-idworkflow='" + aData.IdDripMarketingWorkflow + "'><i class='icon-trash'></i></button>";

                            if (!allowUpdate) {
                                actionhtml = "<button class='tip btn btn-blue previewworkflowtask' title='Preview' data-idtask='" + aData.IdDripMarketingWorkflowTask + "'><i class='icon-eye-open'></i></button>&nbsp;";
                            }

                            $('td:eq(0)', nRow).html(aData.TaskType == 10 ? "<i class='icon-envelope-alt'/> " + aData.Email_Subject : "<i class='icon-calendar' /> " + link);
                            $('td:eq(1)', nRow).html(aData.WorkflowTaskDescription);
                            if (api.getViewCache("workflow").FixedDate) {
                                $('td:eq(2)', nRow).html("Starts on " + aData.DisplayScheduledDate);
                            } else {
                                $('td:eq(2)', nRow).html(aData.DelayInDays);
                            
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
                            var actionhtml = "<button class='tip btn btn-red delete' title='Remove' data-id='" + aData.Id + "'><i class='icon-trash'></i></button>";
                                            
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
                "click .js-add-task": "addTask",
                "click .js-edit-workflowtask": "editTask",
                "click #btnAddRecipient": "addRecipient",
                "click .delete": "inactivateDripMarketingCampaign",
                "click #btnEditWorkflow":"editWorkflow"
            },

            editWorkflow: function () {
                var getWorkflowById = $.proxy(this.getWorkflowById, this);
                var workflow = api.getViewCache("workflow");
                var name = workflow.Name;
                var description = workflow.Description;
                var modal = UIManager.loadModal('modal-create-workflow',
                    { title: "Update Workflow", caption: "Update Workflow", "edit": true },
                    {Name:name, Description:description, FixedDate:workflow.FixedDate? 'Y':'N'},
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
                    modal.modal('hide');
                });
                modal.modal("show");
            },
            previewWorkflowTask: function (e) {
                var idTask = $(e.currentTarget).data("idtask");
                var task = api.getViewCache("workflowTasks").filter(function (w) {
                    return w.IdDripMarketingWorkflowTask == idTask;
                });
                console.log(task[0]);
                var defaults = $.extend({}, task[0]);
                var modal = UIManager.loadModal('modal-workflowtask',
                    { title: "Workflow Task", updatemode: false, FixedDate: api.getViewCache("workflow").FixedDate },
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
            addTask: function () {
                var getWorkflowById = $.proxy(this.getWorkflowById, this),
                    modal = UIManager.loadModal('modal-template-workflow', { 
                        title: "Add Workflow Task", 
                        updatemode: true, 
                        FixedDate:api.getViewCache("workflow").FixedDate,
                        showFirstTwoSteps: true
                    }, {}, function (formData, modalComplete) {
                        //let modal = api.getViewCache("modal"),
                        let params = $.extend(formData, { 
                                IdDripMarketingWorkflow: api.getViewCache("idWorkflow"), 
                            });

                        if (modal.find('.js-email-task').prop('checked')) {
                            //email task
                            var iframe = modal.find(".js-edit-zone").contents();
                                iframe.find('.js-no-content').remove();

                            params = $.extend(params, { 
                                Email_Body: iframe.find('.js-main').html(),
                                TaskType: "10"
                            });
                        } else {
                            //calendar task
                            params = $.extend(params, { 
                                TaskType: "20"
                            });
                        }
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

                modal.modal("show");
                if (!modal.loaded) {
                    generateTemplate.render("add", null, modal);
                };
                modal.modal("show");
            },
            editTask: function (e) {
                var getWorkflowById = $.proxy(this.getWorkflowById, this), 
                    idTask = $(e.currentTarget).data("idtask"),
                    task = api.getViewCache("workflowTasks").filter(function (w) {
                        return w.IdDripMarketingWorkflowTask == idTask;
                    }),
                    defaults = $.extend({},  task[0]),
                    modal = UIManager.loadModal('modal-template-workflow', { 
                        title: "Edit Workflow Task", 
                        updatemode: true, 
                        FixedDate: api.getViewCache("workflow").FixedDate,
                        edit: true,
                        showFirstTwoSteps: (defaults["TaskType"] == 10) ? false : true
                    }, defaults, function (formData, modalComplete) {
                        var iframe = modal.find('.js-edit-zone').contents();
                        iframe.find('.js-no-content').remove();
                        api.setViewCache("iframe", iframe.find('.js-main'));
                        //replace previous html
                        $('.js-iframe').contents().find('html').html(api.getViewCache("iframe"));
                        var params = $.extend({}, { 
                            "Email_Body": api.getViewCache("iframe").html(),
                            "IdDripMarketingWorkflow": api.getViewCache("idWorkflow"),
                            "IdDripMarketingWorkflowTask": idTask,
                            "TaskType": (defaults["TaskType"] == 10) ? 10 : 20
                        }, formData);
                        console.log(params);
                        api.updateDripMarketingWorkflowTask(params, function (response) {
                            if (response.Status) {
                                $("#workflowTasks table").DataTable().ajax.reload();                                
                                getWorkflowById();
                            }
                            modalComplete(response);
                        });
                    }, true);
                if (!modal.loaded) {
                    generateTemplate.render("edit", defaults, modal);
                };
                modal.modal("show");
            }
        });
    });
