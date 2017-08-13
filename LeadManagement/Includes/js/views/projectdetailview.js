define(["mustache", "uimanager", "addonmanager", "api", "mobile", "config", "modals/upload-manager", "modals/project-manager", "backbone"],
    function (Mustache, UIManager, AddonManager, api, mobile, config, fileUpload, projectManager) {        
        return Backbone.View.extend({
            el: "#mainContentView",
            initialize: function (options) {
                var me = this;
                AddonManager.getAddon(options.view, options, function (addon) {
                    api.setViewCache("addon", addon);
                    api.setViewCache("idTask", options["id"]);
                    api.setViewCache("attachments", []);
                    api.setViewCache("subtasks", []);
                    api.getProjectStatus(function (status) {
                        api.setViewCache("projectStatus", status);
                        me.render(options);
                    });
                });

            },
            render: function (options) {
                this.$el.html(UIManager.getTemplate({ template: "projectdetail", data: options }));
                
                $("#btn_deleteProject").parent().hide();
                $("#btn_editProject").parent().hide();                
                $("#btn_complete").parent().hide();
                $("#btn_addTask").parent().hide();
                $("#btn_reassignProject").parent().hide();

                UIManager.formatView(this);
                this.getProjectDetails();
                var showAttachments = function () {
                    var html = "";
                    api.getViewCache("attachments").forEach(function (ele) {
                        html += '<li><a class="remove js-remove-file" data-url="' + ele.url + '"></a>' + ele.name + '</li>';
                    });
                    $("#attachments").html(html);                   
                }
                $("body").on('click', '.closable-chat-box textarea', function (e) {                
                    $(this).closest(".closable-chat-box").addClass("open");
                    
                });
                //

                $("body").on("change", ".js-select-file", function () {
                    for (var i = 0; i < this.files.length; i++) {
                        var file = this.files[i];
                        var filename = file.name;
                        UIManager.generateFile(this, file, function (filename, url, type) {
                            api.getViewCache("attachments").push({ url: url, name: filename });
                            showAttachments();
                        });

                    }
                });

                $("body").on("click", ".js-remove-file", function (e) {
                    console.log(e);
                    
                    var temp = $.grep(api.getViewCache("attachments"), function (ele) {
                        return ele.url != $(e.currentTarget).data("url");
                    });
                    api.setViewCache("attachments", temp);
                    showAttachments();
                });

                $("body").on("click", ".btn-attachement", function () {
                    $(".js-select-file").trigger('click');
                });

                $("body").on("focus", "#quickComment", function (e) {
                    $(e.currentTarget).closest(".box-content").addClass("selected");
                });
                $("body").on("blur", "#quickComment", function (e) {
                    $(e.currentTarget).closest(".box-content").removeClass("selected");
                });
                return this;
            },
            events: {
                "click .btn-listing-detail": "navigateToDetail",
                "click #btn_addSubmission": "addSubmission",
                "click #btn_reassignProject": "reassignProjectTask",
                "click #btn_editProject": "editProjectTask",
                "click .btn-edit-comments": "updateComment",
                "click  #btn_addTask": "addProjectTask",
                "click .btn-quick-comment": "addQuickComment",
                "click #btn_complete": "completeProjectTask",
                "click #btn_deleteProject": "deleteProject",
                "click #btn_action_complete": "_actionComplete"
            },
            _actionComplete: function (e) {
                
                //var action = "this." + $(e.currentTarget).data("action") + "()";
                var action =  $(e.currentTarget).data("action");
                if (action) {
                    try {
                        //eval(action);
                        this[action].apply(this);                        
                    } catch (ex) { console.log(ex); }
                } else {
                    this.completeProjectTask();
                }
            },
            completeWithModal: function () {
                var modal = UIManager.loadModal('modal-confirm',
                    {
                        title: "Test dinamic action",
                        what: "We can do here something and then complete the project",
                        additional: "",
                        buttonOK: "Submit",
                        buttonCancel: "Cancel",
                        buttonColor: "red"
                    },
                    {},
                    function (formData, modalComplete) {
                        api.completeProjectTask({ idTask: api.getViewCache("idTask") }, function (data) {
                            modalComplete(data);
                            if (data.Status) {                                
                                
                                getProjectDetails();
                                $("#btn_editProject").parent().hide();
                                $("#btn_complete").parent().hide();
                                $("#btn_addTask").parent().hide();
                                $("#btn_reassignProject").parent().hide();
                            }                           
                            
                        });
                    });
                modal.modal("show");
            },
            completeProjectTask: function () {
                api.completeProjectTask({ idTask: api.getViewCache("idTask") }, function (data) {
                    if (data.Status) {
                        UIManager.promptResult(data, "Complete Status");
                        getProjectDetails();
                        $("#btn_editProject").parent().hide();
                        $("#btn_complete").parent().hide();
                        $("#btn_addTask").parent().hide();
                        $("#btn_reassignProject").parent().hide();
                    }
                    else {
                        UIManager.promptResult(data, "Complete Status");
                    }
                });
            },
            deleteProject: function () {                
                //You cannot delete this task as it has sub-tasks. Delete the sub-tasks first.
                projectManager.deleteProjectTask(api.getViewCache("idTask"), function (response) {
                    if (response.Status) {
                        //ask Brian if we should navigate to Parent Task when deleting the subtask?
                        if (api.getViewCache("projectDetail").IdParentTask) {
                            setTimeout(function () { UIManager.navigateTo("ProjectDetail", { id: api.getViewCache("projectDetail").IdParentTask }); }, 500);
                        } else {
                            setTimeout(function () { UIManager.navigateTo("ProjectManager"); }, 500);
                        }
                        
                    }                        
                });               
            },
            addProjectTask: function () {
                var settings = api.getViewCache("projectDetail");
                var getProjectDetails = $.proxy(this.getProjectDetails, this);
                projectManager.addProjectTask({ IdParentTask: settings.IdTask }, function (data) {
                    if (data.Status) {
                        getProjectDetails();
                    }
                });
            },
            editProjectTask: function () {
                var settings = api.getViewCache("projectDetail");
                var getProjectDetails = $.proxy(this.getProjectDetails, this);
                projectManager.editProjectTask(settings, function (data) {
                    if (data.Status) {
                        getProjectDetails();
                    }
                });
            },
            updateComment: function (e) {
                var id = $(e.currentTarget).data("id");
                console.log(id);
                var submission = api.getViewCache("projectSubmissions").filter(function (s) { return s.IdSubmission == id; })[0];
                console.log(submission);
                var getProjectDetails = $.proxy(this.getProjectDetails, this);
                projectManager.updateProjectSubmission(submission, function (response) {
                    getProjectDetails();
                });
            },
            navigateToDetail: function (e) {
                var id = $(e.currentTarget).data("id");
                var detailpage = $(e.currentTarget).data("type") == "listing" ? "ListingDetail" : "ProjectDetail"
                UIManager.navigateTo(detailpage, { id: id });
            },
            reassignProjectTask: function () {
                var getProjectDetails = $.proxy(this.getProjectDetails, this);
                projectManager.reassignProjectTask(api.getViewCache("projectDetail"), function (response) {
                    getProjectDetails();
                });
            },
            getProjectDetails: function () {
                var allowEdit = false;
                api.getAgents(function (agentdata) {
                    api.getProjectUsers(function (userlookup) {
                        api.getProjectDetail({ IdTask: api.getViewCache("idTask") }, function (response) {
                            if (response.Status) {
                                var project = response.Data.project;
                                var actions = response.Data.actions;                              

                                $("#toolBar .row").append(Mustache.render($("#tpl_action_buttons").html(), { actions: actions }))

                                project["WatchersDisplay"] = [];
                                var watchers = project["Watchers"].split(",");
                                for (var i = 0; i < watchers.length; i++) {
                                    var user = userlookup.filter(function (u) { return u.IdAppUser == watchers[i]; })[0];
                                    if (user) {
                                        project["WatchersDisplay"].push(user);
                                    }
                                }
                                project["Listings"] = [];
                                try{
                                    if (project.IdListing) {
                                        project.IdListing.split("^").forEach(function (l) {
                                            project["Listings"].push({ IdListing: l.split("|")[0], Address: l.split("|")[1] });
                                        });
                                    }
                                } catch (ex) { console.log(ex);}
                               

                                project["AgentDisplay"] = [];
                                var agnts = project["IdAgent"].split(",");
                                var agentNames = agentdata.filter(function (a) {
                                    return $.inArray(a.Key, agnts) > -1;
                                });
                                if (agentNames.length > 0) {
                                    project["AgentDisplay"] = agentNames.map(function (n) { return n.Value });
                                };

                                api.setViewCache("projectDetail", project);
                                var isCompleted = (getValueByKey(api.getViewCache("projectStatus"), response.Data.project.Status) == "Completed");

                                /*response.Data.submissions.sort(function (a, b) {
                                    var x = new Date(a.DateUpdated);
                                    var y = new Date(b.DateUpdated);
                                    return (x <= y) ? 1 : -1;
                                });*/

                                api.setViewCache("projectSubmissions", response.Data.submissions);

                                if (api.getViewCache("addon").allowEditDeleteProject(response.Data.project.CreatedBy)) {
                                    $("#btn_deleteProject").parent().show();
                                    if (!isCompleted) {
                                        $("#btn_editProject").parent().show();
                                        $("#btn_complete").parent().show();
                                    }
                                }
                                if (!isCompleted) {
                                    $("#btn_reassignProject").parent().show();
                                }
                                var html = UIManager.getTemplate({
                                    path: "misc/", template: "projectTask", data: $.extend({}, response.Data.project,
                                        {
                                            "ProfileImageUrl": api.getProfileImageUrl(),
                                            "UserName": api.getUserName(),
                                            "DisplayStatus": getValueByKey(api.getViewCache("projectStatus"), response.Data.project.Status)
                                        })
                                });
                                $("#projectData").html(html);
                                                             

                                if (!isCompleted && !project.IdParentTask)
                                    $("#btn_addTask").parent().show();
                                
                                if (!project.IdParentTask) {
                                    $("#subtasks").hide();
                                    api.getProjectSubtasks({ IdTask: api.getViewCache("idTask") }, function (response) {

                                        if (response.Status && response.Data.subtasks.length > 0) {
                                            response.Data.subtasks.forEach(function (s) {
                                                s["DisplayStatus"] = getValueByKey(api.getViewCache("projectStatus"), s.Status);
                                            });
                                            api.setViewCache("subtasks", response.Data.subtasks);
                                            $("#subtasks").show();
                                            var html = UIManager.getTemplate({ path: "misc/", template: "subtasks", data: { subtasks: response.Data.subtasks } });
                                            $("#subtasks").html(html);
                                        }
                                    });

                                }


                                if (response.Data.submissions.length > 0) {
                                    var display = "right";
                                    var createdBy = 0;
                                    response.Data.submissions.forEach(function (s) {
                                        var user = userlookup.filter(function (user) { return user.IdAppUser == s.CreatedBy });
                                        var agentPhoto = user[0].AgentPhoto == "" ? "../Includes/Images/default-placeholder.png" : user[0].AgentPhoto;
                                        if (createdBy != s.CreatedBy) {

                                            if (display == "left")
                                                display = "right";
                                            else
                                                display = "left";

                                            s["AgentPhoto"] = agentPhoto;
                                        }
                                        console.log(s);
                                        s["display"] = display;
                                        createdBy = s.CreatedBy;
                                    });
                                    console.log(response.Data.submissions);
                                    var submissions = $("#projectSubmission .chat-box.timeline");
                                    var html = UIManager.getTemplate({ path: "misc/", template: "projectsubmission", data: { submissions: response.Data.submissions } });
                                    submissions.html(html);
                                }

                            }
                        });
                    });
                });
              
            },
            addSubmission_: function () {
                var getProjectDetails = $.proxy(this.getProjectDetails, this);

                projectManager.addProjectSubmission({ IdTask: api.getViewCache("idTask") }, function (response) {
                    getProjectDetails();
                });
            },
            addSubmission: function () {
                $("#quickComment").trigger("click");
                $("#quickComment").select();
                $("html, body").animate({ scrollTop: $(document).height() }, 1000);               
                
            },           
            addQuickComment: function () {
                var getProjectDetails = $.proxy(this.getProjectDetails, this);
                
                api.addProjectSubmission({
                    IdTask: api.getViewCache("idTask"),
                    Status: $("#status>input").val(),
                    Comments: $("#quickComment").val(),
                    AttachmentUrl: api.getViewCache("attachments").map(function (ele) { return ele.url; }).join(","),
                    AttachmentName: api.getViewCache("attachments").map(function (ele) { return ele.name; }).join(",")
                }, function (response) {
                    api.setViewCache("attachments", []);
                    getProjectDetails();
                    $("html, body").animate({ scrollTop: $(document).height() }, 1000);
                });
            }

        });
    });