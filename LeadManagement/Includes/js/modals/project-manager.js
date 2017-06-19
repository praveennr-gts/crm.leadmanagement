define(["uimanager", "api", "config", "search-listing-suggest"], function (UIManager, api, config) {
    var projectManager = {};   
    var projectStatus;
    var listings = [];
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
        var modalCallback = function (formData, modalComplete) {
            var params = $.extend({}, formData);
            if (typeof params["IdAgent"] == "object") {
                params["IdAgent"] = params["IdAgent"].join(',');
            }            
            api.addProjectTask(params, function (data) {
                modalComplete(data);
                if (callback) callback(data);
            });

        };
        var modalDefaults = {
            Title: "",
            Description: "",
            IdListing: "",
            DueDate: "",
            Status: 10,
            mode: "add",
            CreatedBy: api.getIdAppUser(),
            IdAgent: api.getUserType() == "Agent" ? api.getIdUser().split(","):[]  //questions here - some users have the same iduser - how can we select the value..by idappuser?
        };

        modalDefaults = $.extend({ title: "Add Project" }, modalDefaults, settings);
        loadModal(modalDefaults, function (formData, modalComplete) {
            modalCallback(formData, modalComplete);
        });

     };    

    projectManager.addProjectSubmission = function (settings, callback) {
         var idtask = settings.IdTask;
         var status = settings.Status;
         var modal = UIManager.loadModal('modal-submission', {
             title:"Add Comment",
             projectStatus: projectStatus,
             addmode:true
         }, {}, function (formData, modalComplete) {
             var params = $.extend({}, formData, { IdTask: idtask })
             api.addProjectSubmission(params, function (response) {
                 modalComplete(response);
                 //if (callback) { callback(response) };
             });
                
         }, true);
         modal.find("#Status").val(status);
         modal.find(".uniform").uniform();
         var  selectFile = modal.find(".js-select-file");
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
    }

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
    }
     /*
     projectManager.updateProjectTask = function (settings, callback) {
         var idtask = settings.IdTask;
         var modalCallback = function (formData, modalComplete) {

             api.updateProjectTask($.extend({}, formData), function (data) {
                 modalComplete(data);
                 if (callback) callback(data);
             });

         };
         var modalDefaults = {
             Title: "",
             Description: "",
             IdListing: "",
             DueDate: "",
             mode: "update"
         };

         modalDefaults = $.extend({ title: "Edit Project" }, modalDefaults, settings);
         loadModal(modalDefaults, function (formData, modalComplete) {
             modalCallback(formData, modalComplete);
         });
     };
     */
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
    function  showSelectedListings () {
        var html = "";
        listings.forEach(function (ele) {
            html += '<li><a class="remove js-remove" data-listingid="' + ele.id + '"></a>' + ele.value + '</li>';
        });
        $("#js-selected-listings > ul").html(html);
        $("input[name=IdListing]").val(listings.map(function (l) { return l.id}).join(','));        
    }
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
                var createdBy = api.getUserType() == "Agent" ? data.filter(function (user) { return user.IdAppUser == api.getIdAppUser() }) : data;               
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
                        createdBy: createdBy,
                        agents: agents,
                        CreatedByName: modalDefaults.CreatedByName || "",
                        AssigneeName: modalDefaults.AssigneeName || "",
                        AgentName: agentNames.map(function(a){return a.Value;}),
                        IdParentTask: modalDefaults.IdParentTask || 0
                    }, modalDefaults, modalCallback, true); //importand true!!

                modal.find("#CreatedBy").val(modalDefaults.CreatedBy);
                modal.find("#IdAgent").val(modalDefaults.IdAgent);
                
                if (!modal.loaded) {
                    //showSelectedListings();
                    modal.find(".searchlistingsuggest").searchListingSuggest({ allowAddNew:true});
                    $('.form_datetime').datetimepicker('setStartDate', new Date());
                    /*modal.on("click", ".js-remove", function (e) {
                        listings = $.grep(listings, function (ele) {
                            return ele.id != $(e.currentTarget).data("listingid");
                        });

                        showSelectedListings();
                    });*/
                    
                }

                /*
                var ajaxListingsSource = function (request, response) {
                    api.getCompanyListings({ keyword: request.term, maxRecords: 10 }, function (returndata) {
                        if (returndata.Status) {
                            //remove already selected
                            var selectedIds = listings.map(function (l) { return l.id; });
                            returndata.Data.listings = $.grep(returndata.Data.listings, function (listing) {
                                return $.inArray(listing.IdListing, selectedIds) < 0;
                            });

                            api.setViewCache("listingLookup", $.map(returndata.Data.listings, function (item) {
                                return {
                                    Channel: item.Channel,
                                    ListingPrice: item.PriceUnformatted,
                                    IdMLS: item.IdMLS,
                                    Thumbnail: item.PropertyThumbnail,
                                    IdListing: item.IdListing,
                                    title: item.AddressDisplay
                                };
                            }));

                            response($.map(returndata.Data.listings, function (item) {


                                return {
                                    label: item.AddressDisplay,
                                    value: item.AddressDisplay,
                                    id: item.IdListing
                                };
                            }));
                        }

                    }, modal.find("#loader"), $("<span/>").append("<i class='icon-spinner icon-spin'></i>"));
                };
                modal.find(".autocomplete-listing").one("keydown", function () {
                    modal.find(".autocomplete-listing").autocomplete({
                        source: ajaxListingsSource,
                        minLength: 3,
                        select: function (e, ui) {
                            //$("#js-selected-listings > ul").append("<li><a href='#' class='remove js-remove' data-listingid=" + ui.item.id + "></a>" + ui.item.value + "</li>");
                            var listing = api.getViewCache("listingLookup").filter(function (l) {
                                return l.IdListing == ui.item.id;
                            })[0];
                            api.appendRecordLookup($.extend({}, listing));
                            listings.push({ id: ui.item.id, value: ui.item.value });
                            showSelectedListings();
                            $(this).val("");
                            return false;
                        },
                        appendTo: "#suggestBox",
                        response: function (event, ui) {
                            // ui.content is the array that's about to be sent to the response callback.
                            if (ui.content.length === 0) {
                                modal.find("#empty-message").text("No listings found");
                            } else {
                                modal.find("#empty-message").empty();
                            }
                        }
                    });

                    modal.find(".autocomplete-listing").one("autocompletesearch", function () {
                        modal.find(".autocomplete-listing").autocomplete("option", "source", ajaxListingsSource);
                    });

                });
                */
                modal.modal("show");
                modal.find(".searchlistingsuggest").data("searchListingSuggest").listings(listings);
            });
        });
     
     };
    return projectManager;
});

