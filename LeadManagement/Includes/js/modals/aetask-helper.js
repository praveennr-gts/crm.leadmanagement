define(["uimanager", "api", "config", "search-listing-suggest"], function (UIManager, api, config) {
    var aeTaskHelper = {};
    var aeTaskStatus;
    
    var listings = [];
    aeTaskHelper.aeTaskTypeLookup = null;

    api.getProjectStatus(function (status) {
        aeTaskStatus = status;
    });
    
    api.getAETaskType({}, function (type) {
        
        aeTaskHelper.aeTaskTypeLookup = type;
    });

    


    aeTaskHelper.loadAETaskModal = function (settings, callback) {
       
        var modalDefaults = {
            Title: "",
            Description: "",
            IdListing: "",
            EndDate: "",
            Status: 10,
            mode: "add",
            Reporter: api.getIdAppUser(),
            IdAgent: api.getUserType() == "Agent" ? api.getIdUser().split(",") : []  //questions here - some users have the same iduser - how can we select the value..by idappuser?
        };

        modalDefaults = $.extend({ title: "Add AE Project" }, modalDefaults, settings);

        loadModal(modalDefaults, function (formData, modalComplete) {
            callback(formData, modalComplete);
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
        
        api.getAgents(function (agents) {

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
                var reporters = api.getUserType() == "Agent" ? data.filter(function (user) { return user.IdAppUser == api.getIdAppUser() }) : data;
                //lets lookup names/name of the selected agent or logged agent
                var agentNames = agents.filter(function (a) {
                    return $.inArray(a.Key, modalDefaults["IdAgent"]) > -1;
                });
                var modal = UIManager.loadModal('modal-aetask',
                    {
                        projectStatus: aeTaskStatus,
                        isAdminMode: api.getUserType() == "Broker",
                        addMode: (modalDefaults.mode == "add"),
                        title: (modalDefaults.mode == "add") ? "Add AE Project" : "Edit AE Project",
                        assignee: { agents: agentgroup, admins: admingroup },
                        watchers: data,
                        reporters: reporters,
                        agents: agents,
                        ReporterName: modalDefaults.ReporterName || "",
                        AssigneeName: modalDefaults.AssigneeName || "",
                        AgentName: agentNames.map(function (a) { return a.Value; }),
                        IdParentTask: modalDefaults.IdParentTask || 0,
                        aeTaskTypes: aeTaskHelper.aeTaskTypeLookup
                    }, modalDefaults, modalCallback, true); //importand true!!

                modal.find("#Reporter").val(modalDefaults.Reporter);
                modal.find("#IdAgent").val(modalDefaults.IdAgent);

                if (!modal.loaded) {
                    //showSelectedListings();
                    modal.find(".searchlistingsuggest").searchListingSuggest({ allowAddNew: true });
                    $('.form_datetime').datetimepicker('setStartDate', new Date());
                }
                modal.modal("show");
                modal.find(".searchlistingsuggest").data("searchListingSuggest").listings(listings);
            });
        });

    };

    return aeTaskHelper;
});
