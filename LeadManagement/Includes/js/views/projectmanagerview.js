define(["mustache", "uimanager", "addonmanager", "api", "mobile", "config", "modals/project-manager", , "backbone"],
    function (Mustache, UIManager, AddonManager, api, mobile, config, projectManager) {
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
                "click #toolBar #btnAdd": "addProjectTask",
                "click .btn-detail": "navigateToDetail"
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
                            }
                        });
                    },                    
                    "columns": [
                    { "data": "Title", "width": "160px" },
                    { "data": "Description", "width": "160px" },
                    { "data": "Status", "width": "130px" },
                    { "data": null },
                    { "data": null },
                    { "data": "Assignee" },
                    { "data": "DueDate", "width": "135px" },
                    { "data": null, "width": "160px" }
                    ],
                    "columnDefs": [
                    { "orderable": false, "targets": [7] },
                    { "className": "center", "targets": [7] }
                    ],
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
                $('td:eq(3)', nRow).html(aData.DateCreated + "  " + aData.CreatedBy);
                $('td:eq(4)', nRow).html(aData.DateUpdated + "  " + aData.UpdatedBy);
                var actionhtml = "<button class='tip btn btn-blue btn-detail' title='Details' data-id='" + aData.IdTask + "'><i class='icon-book'></i></button>";
                $('td:eq(7)', nRow).html(actionhtml);
               
                $(nRow).find(".tip").tooltip("destroy").tooltip();
            },           
            addProjectTask: function () {    
                projectManager.addProjectTask({}, function (data) {
                    if (data.Status) {
                        var oTable = this.$("#myProjects table").DataTable();
                        oTable.ajax.reload();
                    }
                });
            }

            
        });
    });



