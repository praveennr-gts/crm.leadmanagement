define(["config", "api", "uimanager"], function (config, api, UIManager) {
   
    var leadmanagerview = {};
    //LEADMANAGER
    leadmanagerview.sortDefaultByLeadStatus = function () {
        $("#myLeads table").DataTable().order([10, 'asc']).draw();
    };
    //END LEADMANAGER
    
    return {
        leadmanagerview: leadmanagerview
    };
});