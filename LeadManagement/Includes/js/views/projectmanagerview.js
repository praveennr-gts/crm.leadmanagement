define(["mustache", "uimanager", "addonmanager", "api", "mobile", "config", "modals/project-manager", , "backbone"],
    function (Mustache, UIManager, AddonManager, api, mobile, config, projectManager) {
        return Backbone.View.extend({
            el: "#mainContentView",
            initialize: function (options) {
                var me = this;

                AddonManager.getAddon(options.view, options, function (addon) {
                    api.setViewCache("addon", addon);
                    api.getProjectStatus(function (status) {
                        api.setViewCache("projectStatus", status);
                        me.render(options);
                    });
                   
                });

            },
            render: function (options) {

                this.renderBrowser(options);
                return this;
            },

            events: {
                "click #toolBar #btnAdd": "addProjectTask",
                "click .btn-detail": "navigateToDetail",
                "click .btn-delete": "deleteProjectTask"
            },

            renderBrowser: function (options) {
                var data = $.extend({}, options);
                this.$el.html(UIManager.getTemplate({ template: "projectmanager", data: data }));
                UIManager.formatView(this);

                var loadRowData = $.proxy(this.loadRowData, this);

               

                var oTable = this.$("#myProjects table").DataTable({
                    "autoWidth": false,
                    "language": {
                        "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                        "emptyTable": "<span> No records found ...</span>"
                    },
                    "pagingType": "full_numbers",
                    "dom": "<\"table-header\">t<\"table-footer\"ip>",
                    "ajax": function (data, callback) {
                        api.getProjects({}, function (result) {
                            if (result.Status) {
                                callback({ "data": result.Data.projects });
                                //add logic for icon - assigned or created or watched?
                            }
                        });
                    },                    
                    "columns": [
                    { "data": "IdTaskRef" },
                    { "data": "Title", "width": "160px" },
                    { "data": "Status", "width": "230px" },
                    { "data": "DateCreated" },
                    { "data": "CreatedByName" },
                    { "data": "AssigneeName" },
                    { "data": "DueDate" },
                    { "data": null, "width": "100px" }
                    ],
                    "columnDefs": [
                    { "orderable": false, "targets": [7] },
                    { "className": "center", "targets": [7] }
                    ],
                    "order": [[ 3, "desc" ]],
                    "rowCallback": function (nRow, aData) {
                        loadRowData(nRow, aData);
                    },
                    "footerCallback": function (thead, data, start, end, display) {
                        $("#lbl_count").html(display.length);
                    }
                });

                $(".dataTables_length select").uniform();                
            },

            navigateToDetail: function (e) {
                var id = $(e.currentTarget).data("id");
                UIManager.navigateTo("ProjectDetail", { id: id });
            },

            loadRowData: function (nRow, aData) {
                console.log(api.getViewCache("projectStatus"));
                console.log(aData.Status);
                $('td:eq(2)', nRow).html(getValueByKey(api.getViewCache("projectStatus"), aData.Status));               
                var actionhtml = "<button style= 'padding:4px 7px; margin-right:2px' class='tip btn btn-blue btn-detail' title='Details' data-id='" + aData.IdTask + "'><i class='icon-book'></i></button>";

                if (api.getViewCache("addon").allowEditDeleteProject(aData.CreatedBy)) {
                    actionhtml += "<button  style= 'padding:4px 7px' class='tip btn btn-red btn-delete' title='Delete' data-id='" + aData.IdTask + "'><i class='icon-trash'></i></button>";
                }                
                $('td:eq(7)', nRow).html(actionhtml);               
                $(nRow).find(".tip").tooltip("destroy").tooltip();
            },           
            addProjectTask: function () {    
                projectManager.addProjectTask({}, function (data) {
                    if (data.Status) {
                        //var oTable = this.$("#myProjects table").DataTable();
                        //oTable.ajax.reload();
                        UIManager.navigateTo("ProjectDetail", { id: data.Data.IdTask });
                    }
                });
            },
            deleteProjectTask: function (e) {
                var id = $(e.currentTarget).data("id");
                console.log(id);
                projectManager.deleteProjectTask(id, function (data) {
                    if (data.Status) {
                        var oTable = this.$("#myProjects table").DataTable();
                        oTable.ajax.reload();
                    }
                });
            }

            
        });
    });



