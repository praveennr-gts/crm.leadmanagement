define(["mustache", "uimanager", "addonmanager", "api", "mobile", "config", "backbone"],
    function (Mustache, UIManager, AddonManager, api, mobile, config, serviceProviderManager) {
        return Backbone.View.extend({
            el: "#mainContentView",

            initialize: function (options) {
                var me = this;

                AddonManager.getAddon(options.view, options, function (addon) {
                    api.setViewCache("addon", addon);
                    me.render(options);
                });

            },

            render: function (options) {
                this.renderBrowser(options);

                return this;
            },

            events: {
                "click #btnAdd": "createDripMarketingWorkflow",
                "click .updateworkflow": "updateDripMarketingWorkflow",
                "click .editworkflow": "navigateToDetail",
                "click .copyworkflow": "copyWorkflow",
                "click .deleteworkflow": "deleteWorkflow"
            },

            renderBrowser: function (options) {
                var data = $.extend({}, options);
                this.$el.html(UIManager.getTemplate({ template: "workflowmanager", data: data }));
                UIManager.formatView(this);

                var loadRowData = $.proxy(this.loadRowData, this);



                var oTable = this.$("#myWorkflows table").DataTable({
                    "autoWidth": false,
                    "language": {
                        "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                        "emptyTable": "<span> No records found ...</span>"
                    },
                    "pagingType": "full_numbers",
                    "dom": "t<\"table-footer\"p>",
                    "ajax": function (data, callback) {
                        api.getWorkflows({}, function (result) {
                            if (result.Status) {
                                api.setViewCache("workflows", result.Data.workflows);
                                callback({ "data": result.Data.workflows });
                            }
                        });
                    },
                    "columns": [
                    { "data": "Name", "width": "260px" },
                    { "data": "Description" },
                    { "data": "Duration", "width": "130px" },
                    { "data": null, "width": "120px" },
                    { "data": "CountActiveRecipient", "width": "90px" },
                    { "data": null, "width": "150px" }
                ],
                    "columnDefs": [
                    { "orderable": false, "targets": [2, 3, 4, 5] },
                    { "className": "center", "targets": [5] }
                ],
                    "rowCallback": function (nRow, aData) {
                        loadRowData(nRow, aData);
                    },
                    "footerCallback": function (thead, data, start, end, display) {
                        $("#lbl_count").html(display.length);
                    }
                });


            },
            navigateToDetail: function (e) {
                UIManager.navigateTo("WorkflowDetail", { id: $(e.currentTarget).data("id") });
            },
            copyWorkflow: function (e) {
                var idWorkflow = $(e.currentTarget).data("id");
                console.log(idWorkflow);

                var source = api.getViewCache("workflows").filter(function (w) {
                    return w.IdDripMarketingWorkflow == idWorkflow;
                });

                if (source.length > 0) {
                    source[0]["Name"] += "_Copy";
                    source[0]["FixedDate"] = source[0]["FixedDate"] ? "Y" : "N";
                    api.createDripMarketingWorkflow(source[0], function (response) {
                        UIManager.promptResult(response, "Copy Workflow");
                        //var id = response.Data.id;
                        if (response.Status) {
                            setTimeout(function () {
                                UIManager.navigateTo("WorkflowDetail", { id: response.Data.id });
                            }, 500);

                        }
                    });
                }
            },
            deleteWorkflow: function(e){
                var recipients = $(e.currentTarget).data("recipients");
                var idWorkflow = $(e.currentTarget).data("idworkflow");
                var modal = UIManager.loadModal('modal-confirmation', { title: "Confirm", what: 'workflow', additional: '<div style="color:#a54747; padding-top: 10px;"><b>Note</b>: There are '+recipients+' active recipients in this workflow.</div>' }, {}, function (formData, modalComplete) {
                    api.removeWorkflow({ idWorkflow: idWorkflow }, function (response) {
                        if (response.Status) {
                            $("#myWorkflows table").DataTable().ajax.reload();
                        }
                        UIManager.promptResult(response, "Remove Workflow");
                    });
                });
                modal.modal("show");
            },
            loadRowData: function (nRow, aData) {
                //var disabled = aData.AllowUpdate === false ? " disabled style='visibility:hidden;' " : "";
                //var actionhtml = "<button class='tip btn btn-green editworkflow' title='Detail' data-id='" + aData.IdDripMarketingWorkflow + "'><i class='icon-book'></i></button>&nbsp;" + 
                //                 "<button class='tip btn btn-gold copyworkflow' title='Copy' data-id='" + aData.IdDripMarketingWorkflow + "'><i class='icon-copy'></i></button>&nbsp;" + 
                //                 "<button class='tip btn btn-red deleteworkflow' data-recipients='"+aData.CountActiveRecipient+"' data-idworkflow='" + aData.IdDripMarketingWorkflow + "' title='Delete' " + disabled +" data-id='" + aData.IdDripMarketingWorkflow + "'><i class='icon-trash'></i></button>";                
                var actionhtml = "";
                if (aData.AllowUpdate === false) {
                    actionhtml = "<button class='tip btn btn-green editworkflow' title='Detail' data-id='" + aData.IdDripMarketingWorkflow + "'><i class='icon-book'></i></button>&nbsp;" +
                                    "<button class='tip btn btn-gold copyworkflow' title='Copy' data-id='" + aData.IdDripMarketingWorkflow + "'><i class='icon-copy'></i></button>&nbsp;";
                } else {
                    actionhtml = "<button class='tip btn btn-blue updateworkflow' title='Update Workflow' data-id='" + aData.IdDripMarketingWorkflow + "' data-name='" + aData.Name + "' data-description='" + aData.Description + "' data-fixeddate='" + (aData.FixedDate?'Y':'N') + "' ><i class='icon-edit'></i></button>&nbsp;" +
                                 "<button class='tip btn btn-green editworkflow' title='Detail' data-id='" + aData.IdDripMarketingWorkflow + "'><i class='icon-book'></i></button>&nbsp;" +
                                 "<button class='tip btn btn-gold copyworkflow' title='Copy' data-id='" + aData.IdDripMarketingWorkflow + "'><i class='icon-copy'></i></button>&nbsp;" +
                                 "<button class='tip btn btn-red deleteworkflow' data-recipients='" + aData.CountActiveRecipient + "' data-idworkflow='" + aData.IdDripMarketingWorkflow + "' title='Delete' "  + " data-id='" + aData.IdDripMarketingWorkflow + "'><i class='icon-trash'></i></button>";
                }
                $('td:eq(0)', nRow).html("<a href='javascript:void(0);' data-id='" + aData.IdDripMarketingWorkflow + "' class='editworkflow'>" + aData.Name + (aData.FixedDate ? ' <span class="pull-right label label-blue">Fixed-Date</span>':"") + "</a>");
                $('td:eq(2)', nRow).html(aData.Duration);
                $('td:eq(3)', nRow).html("<i class='icon-envelope-alt'/> " + aData.CountEmail + "<i class='icon-calendar' style='padding-left:20px'/> " + aData.CountCalendarEvent);
                $('td:eq(4)', nRow).html("<i class='icon-user'/> " + aData.CountActiveRecipient);
                $('td:eq(5)', nRow).html(actionhtml);
            },
            updateDripMarketingWorkflow: function (e) {
                var name = $(e.currentTarget).data("name");
                var description = $(e.currentTarget).data("description");
                var fixeddate = $(e.currentTarget).data("fixeddate");
                var id = $(e.currentTarget).data("id");
                var modal = UIManager.loadModal('modal-create-workflow',
                    { title: "Update Workflow", caption:"Update Workflow", "edit":true },
                    {Name:name, Description:description,FixedDate:fixeddate},
                    function (formData, modalComplete) {
                        var params = $.extend({}, formData, { IdDripMarketingWorkflow: id });
                        api.updateDripMarketingWorkflow(params, function (response) {                         
                            modalComplete(response);
                            if (response.Status) {
                                $("#myWorkflows table").DataTable().ajax.reload();
                            }
                            
                        });
                    }, true);
                
                modal.modal("show");
            },
            createDripMarketingWorkflow: function () {
               
                var modal = UIManager.loadModal('modal-create-workflow',
                    { title: "Create Workflow", caption: "Add Workflow"},
                    {},
                    function (formData, modalComplete) {
                        var params = $.extend({}, formData);
                        console.log(params);
                        api.createDripMarketingWorkflow(params, function (response) {
                            modalComplete(response);
                            if (response.Status) {
                                setTimeout(function () {
                                    UIManager.navigateTo("WorkflowDetail", { id: response.Data.id });
                                }, 500);
                            }
                            
                        });
                    }, true);

                modal.modal("show");

            }
        });
    });



