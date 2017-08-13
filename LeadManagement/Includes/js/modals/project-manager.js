define(["uimanager", "api", "config", "modals/aetask-helper", "modals/aodtask-helper", "search-listing-suggest"], function (UIManager, api, config, aeTaskHelper, aodTaskHelper) {
    var projectManager = {};   
    var projectStatus;
    var listings = [];


    projectManager.IdTaskType = 0; //WE NEED DEFAULT HERE FOR THE REST OF THE CLIENTS...

    api.getProjectStatus(function (status) {
        projectStatus = status;
    });

    projectManager.deleteProjectTask = function (id, callback) {
        var modal = UIManager.loadModal('modal-confirmation',
            { title: "Delete Project Task", what: "project task", additional: "Deleting the project..." },
            {},
            function (formData, modalComplete) {
                api.deleteProjectTask({ "IdTask": id }, function (response) {
                    modalComplete(response);
                    if (callback) callback(response);
                });
            });
        modal.modal("show");
        
    };
    projectManager.editProjectTask = function (settings, callback) {
        console.log(settings);
        var idtask = settings.IdTask;
        listings = [];
        try{
            if (settings.IdListing) {
                settings.IdListing.split('^').forEach(function (ele) {
                    listings.push({ id: ele.split("|")[0], value: ele.split("|")[1] });

                });
            }
        } catch (ex) {
            console.log(ex);
        }     
        
        var modalCallback = function (formData, modalComplete) {
            var params = $.extend({},{idtask:idtask}, formData);
            if (typeof (params["Watchers"]) != "string") {
                params["Watchers"] = params["Watchers"].join(",");
            };
            if (typeof formData["IdAgent"] == "object") {
                params["IdAgent"] = params["IdAgent"].join(',');
            }
            params["UpdatedBy"] = api.getIdAppUser();           
            console.log(params);

            api.updateProjectTask(params, function (data) {
                modalComplete(data);
                if (callback) callback(data);
            });

        };
        var modalDefaults = {
            Title: "",
            Description: "",
            IdListing: "",
            DueDate: "",            
            mode: "edit",
            CreatedByName: "",
            AssigneeName: ""
        };

        modalDefaults = $.extend({ title: "Edit Project" }, modalDefaults, settings);
        modalDefaults["Watchers"] = modalDefaults["Watchers"].split(",");
        modalDefaults["IdAgent"] = modalDefaults["IdAgent"].split(",");

        loadModal(modalDefaults, function (formData, modalComplete) {
            modalCallback(formData, modalComplete);
        });

    };

    projectManager.addProjectTask = function (settings, callback) {
        
        listings = [];
         //include current IdTask to create subtask on task detail page.
       

        if (projectManager.IdTaskType == 1) {
            aeTaskHelper.loadAETaskModal(settings,
                function (formData, modalComplete) {
                var params = $.extend({}, formData, { IdTaskType: projectManager.IdTaskType });
                if (typeof params["IdAgent"] == "object") {
                    params["IdAgent"] = params["IdAgent"].join(',');
                }
                api.addAEProjectTask(params, function (data) {
                    modalComplete(data);
                    if (callback) callback(data);
                });

            });
        } else if (projectManager.IdTaskType == 2) {
            aodTaskHelper.loadAODTaskModal(settings, function (formData, modalComplete) {
                var params = $.extend({}, formData, { IdTaskType: projectManager.IdTaskType });
                api.addProjectTask(params, function (data) {
                    modalComplete(data);
                    if (callback) callback(data);
                });

            });
        } else {
            var modalDefaults = {
                Title: "",
                Description: "",
                IdListing: "",
                DueDate: "",
                Status: 10,
                mode: "add",
                Reporter: api.getIdAppUser(),
                IdAgent: api.getUserType() == "Agent" ? api.getIdUser().split(",") : []  //questions here - some users have the same iduser - how can we select the value..by idappuser?
            };
            modalDefaults = $.extend({ title: "Add Project" }, modalDefaults, settings);
            loadModal(modalDefaults, function (formData, modalComplete) {
                modalCallback(formData, modalComplete);
            });
        }       


     };    
    projectManager.addProjectSubmission = function (settings, callback) {
        var idtask = settings.IdTask;
        var status = settings.Status;
        var modal = UIManager.loadModal('modal-submission', {
            title: "Add Comment",
            projectStatus: projectStatus,
            addmode: true
        }, {}, function (formData, modalComplete) {
            var params = $.extend({}, formData, { IdTask: idtask })
            api.addProjectSubmission(params, function (response) {
                modalComplete(response);
                //if (callback) { callback(response) };
            });

        }, true);
        modal.find("#Status").val(status);
        modal.find(".uniform").uniform();
        var selectFile = modal.find(".js-select-file");
        selectFile.on('click', function () {
            $(this).val("");
        });

        selectFile.on('change', function () {
            for (var i = 0; i < this.files.length; i++) {
                var file = this.files[i];

                //if type is image lets pass parameter to generatefilecallback to include the image...
                //UIManager.generateFile(this, file, generateFileCallback);
                UIManager.generateFile(this, file, function (filename, url, type) {
                    modal.find("#url").val(url);
                });

            }
        });

        modal.find(".drag-drop").on("click", ".js-remove-file", function (e) {
            console.log(e);
            $(e.currentTarget).closest("li.js-ae-file").remove();
        });

        modal.modal("show");
    };
    projectManager.updateProjectSubmission = function (settings, callback) {

        var idsumission = settings.IdSubmission;

        var modal = UIManager.loadModal('modal-submission', {
            title: "Edit Comment",
            addmode: false
        },
        { Comments: settings.Comments }, function (formData, modalComplete) {
            var params = $.extend({}, formData, { IdSubmission: settings.IdSubmission })
            api.updateProjectSubmission(params, function (response) {
                modalComplete(response);
                if (callback) { callback(response) };
            });

        }, true);

        modal.modal("show");
    };    
    projectManager.reassignProjectTask = function (settings, callback) {
         var task = settings;
         api.getProjectUsers(function (data) {
             var agentgroup = data.filter(function (ele) {
                 return ele.RecordType == 2;
             }).sort(function (a, b) {
                 return (a.FirstName <= b.FirstName) ? -1 : 1;
             });
             var admingroup = data.filter(function (ele) {
                 return ele.RecordType > 2;
             }).sort(function (a, b) {
                 return (a.FirstName <= b.FirstName) ? -1 : 1;
             });
             //var assignees = api.getUserType() == "Agent" ? data.filter(function (user) { return user.IdAppUser == api.getIdAppUser() }) : data;
             var modal = UIManager.loadModal('modal-reassign-project', {
                 title: "Reassign Project",                 
                 assignees: { agents: agentgroup, admins: admingroup }
             }, { Assignee : settings.Assignee }, function (formData, modalComplete) {
                 var params = $.extend({}, task, formData);
                 console.log(params);
                 api.updateProjectTask(params, function (response) {
                     modalComplete(response);
                     if (callback) { callback(response) };
                 });

             }, true);
             modal.find("#Assignee").val(settings.Assignee);
             modal.find(".uniform").uniform();
             modal.modal("show")
         });
     };
    function showSelectedListings() {
        var html = "";
        listings.forEach(function (ele) {
            html += '<li><a class="remove js-remove" data-listingid="' + ele.id + '"></a>' + ele.value + '</li>';
        });
        $("#js-selected-listings > ul").html(html);
        $("input[name=IdListing]").val(listings.map(function (l) { return l.id }).join(','));
    };
    function loadModal(modalDefaults, modalCallback) {
        console.log(modalDefaults);
        api.getAgents(function (agents) {
            
            api.getProjectUsers(function (data) {
                console.log(data);
                var agentgroup = data.filter(function (ele) {
                    return ele.RecordType == 2;
                }).sort(function (a, b) {
                    return (a.FirstName <= b.FirstName) ? -1 : 1;
                });
                var admingroup = data.filter(function (ele) {
                    return ele.RecordType > 2;
                }).sort(function (a, b) {
                    return (a.FirstName <= b.FirstName) ? -1 : 1;
                });
                var reporters = api.getUserType() == "Agent" ? data.filter(function (user) { return user.IdAppUser == api.getIdAppUser() }) : data;               
                //lets lookup names/name of the selected agent or logged agent
                var agentNames = agents.filter(function (a) {
                    return $.inArray(a.Key, modalDefaults["IdAgent"]) > -1;
                    });
                var modal = UIManager.loadModal('modal-project',
                    {
                        projectStatus: projectStatus,
                        isAdminMode:api.getUserType() == "Broker",
                        addMode: (modalDefaults.mode == "add"),
                        title: (modalDefaults.mode == "add") ? "Add Project" : "Edit Project",
                        assignee: { agents: agentgroup, admins: admingroup },
                        watchers: data,
                        reporters: reporters,
                        agents: agents,
                        ReporterName: modalDefaults.ReporterName || "",
                        AssigneeName: modalDefaults.AssigneeName || "",
                        AgentName: agentNames.map(function(a){return a.Value;}),
                        IdParentTask: modalDefaults.IdParentTask || 0
                    }, modalDefaults, modalCallback, true); //importand true!!

                modal.find("#Reporter").val(modalDefaults.Reporter);
                modal.find("#IdAgent").val(modalDefaults.IdAgent);
                
                if (!modal.loaded) {
                    //showSelectedListings();
                    modal.find(".searchlistingsuggest").searchListingSuggest({ allowAddNew:true});
                    $('.form_datetime').datetimepicker('setStartDate', new Date());
                   
                    
                }               
                modal.modal("show");
                modal.find(".searchlistingsuggest").data("searchListingSuggest").listings(listings);
            });
        });
     
    };
    return projectManager;
});

