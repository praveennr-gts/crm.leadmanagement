define(["config", "api", "uimanager"], function (config, api, UIManager) {
    var leaddetailview = {};

    //LEADDETAIL
    leaddetailview.getDripWorkflowTitle = function (options) {
        return "Drip Marketing";
    };    
    //END LEADDETAIL


    return {
        leaddetailview: leaddetailview
    };
});