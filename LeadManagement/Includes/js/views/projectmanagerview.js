define(["mustache", "uimanager", "addonmanager", "api", "mobile", "config", "modals/project-manager",   "backbone"],
    function (Mustache, UIManager, AddonManager, api, mobile, config, projectManager) {
        return Backbone.View.extend({
            el: "#mainContentView",
            initialize: function (options) {
                var me = this;
                
                AddonManager.getAddon(options.view, options, function (addon) {
                    api.setViewCache("addon", addon);
                    console.log(typeof(options["id"]));
                    api.setViewCache("idTaskType", options["id"]);                                        
                    projectManager.IdTaskType = options["id"];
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
                var view = this;
                var $el = this.$el;
                var loadRowData = $.proxy(this.loadRowData, this);
                var initWidgets = $.proxy(this.initWidgets, this);
                var loadSelect = $.proxy(this.loadSelect, this);
                var loadAssigneeSelect = $.proxy(this.loadAssigneeSelect, this);
                var addProjectTask = $.proxy(this.addProjectTask, this);
                require(["goog!visualization,1,packages:[corechart]"], function () {
                   var data = $.extend({}, options);
                   $el.html(UIManager.getTemplate({ template: "projectmanager", data: data }));
                   UIManager.formatView(view);
                   if (UIManager.getAction("AddProjectTask")) {
                       addProjectTask();
                   }
                   initWidgets($("#widgets"));

                    var oTable = this.$("#myProjects table").DataTable({
                    "autoWidth": false,
                    "language": {
                        "loadingRecords": "<i class='icon-spinner icon-spin'></i><span> Loading...</span>",
                        "emptyTable": "<span> No records found ...</span>"
                    },
                    "pagingType": "full_numbers",
                    "dom": "<\"table-header\">t<\"table-footer\"ip>",
                    "ajax": function (data, callback) {
                        api.getProjects({ IdTaskType: options["id"] }, function (result) {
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
                
                    $("#myProjects .table-header").append('<div id="tableFilter" class="clearfix"><label>Search:</label><input type="text" /></div>');
                    $("#myProjects .table-header").append('<div id="projectStatus" class="clearfix"><label>Status:</label></div>').addClass("clearfix");
                    $("#projectStatus").append(loadSelect()).find(".title").hide();

                    $("#myProjects .table-header").append('<div id="assignees" class="clearfix" style="width:200px;"><input type="hidden"/></div>');
                    loadAssigneeSelect();

                     $("#tableFilter").on('keyup', 'input', function () {
                         oTable.column(1).search(this.value).draw();
                     });
                     $("#assignees").on('change', 'input[type="hidden"]', function () {
                         var agent = $("#assignees").find("input").select2("data").id;
                         oTable.column(5).search(agent).draw();
                     });
                    $("#projectStatus").on('click.toggleStatus', 'li', function () {
                    var title = $.trim($("#projectStatus").find(".title").text());
                    console.log(title);
                    var status = $(this).find("a").data("status");
                    var statusdisplay = $(this).find("a").text();
                    console.log(statusdisplay);
                    if (status !== title) {
                        $("#projectStatus").find(".title").text(statusdisplay).show();
                        $("#projectStatus").find(".icon-magic").hide();
                        $("#projectStatus").find(".icon-check").removeClass("icon-check").addClass("icon-check-empty");
                        $(this).find("i").removeClass("icon-check-empty").addClass("icon-check");

                        if (status === "") {
                            $("#projectStatus").find(".icon-magic").show();
                            $("#projectStatus").find(".title").hide();
                        }
                        oTable.column(2).search(status).draw();
                    }
                });
                $(".dataTables_length select").uniform();
                });
            },

            initWidgets:function (parentContainer) {
                api.getWidgetsConfigurations({}, function (response) {
                    console.log(response);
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
            },
            loadSelect: function () {
                var r = '<div class="btn-group"><button class="btn btn-default dropdown-toggle" data-toggle="dropdown"><span class="title">All</span><i class="icon-magic"></i>  <span class="caret"></span></button><ul class="dropdown-menu">';
                              
                $.each(api.getViewCache("projectStatus"), function (ind, ele) {
                    r += '<li><a data-status="' + ele.Key + '"><i class="icon-check-empty"></i>' + ele.Value + '</a></li>';
                });
                var dropDownHtml = (r + '<li class="divider"></li><li><a data-status=""><i class="icon-check"></i>All</a></li></ul></div>');
               
                return dropDownHtml;
            },
            loadAssigneeSelect: function () {
                var callback = function (result) {                

                        
                    var assignees = $.extend(true, [], result);                   
                    

                    var data = [];
                    data.push({ id: "", text:"[All]" });
                    for (var i = 0; i < assignees.length; i++) {
                        var name = assignees[i]["FirstName"] + " " + assignees[i]["LastName"];

                        data.push({ id: name, text: name });
                    }
                    console.log(data);
                    $("#assignees > input").select2({ data: data, placeholder: "Select Assignee" });
                   

                };
                api.getProjectUsers(callback)

            },
            navigateToDetail: function (e) {
                var id = $(e.currentTarget).data("id");
                UIManager.navigateTo("ProjectDetail", { id: id });
            },

            loadRowData: function (nRow, aData) {
                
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
                        var oTable = this.$("#myProjects table").DataTable();
                        oTable.ajax.reload();
                       //UIManager.navigateTo("ProjectDetail", { id: data.Data.IdTask });
                    }
                });
                
            },
            deleteProjectTask: function (e) {
                var id = $(e.currentTarget).data("id");               
                projectManager.deleteProjectTask(id, function (data) {
                    if (data.Status) {
                        var oTable = this.$("#myProjects table").DataTable();
                        oTable.ajax.reload();
                    }
                });
            }

            
        });
    });



