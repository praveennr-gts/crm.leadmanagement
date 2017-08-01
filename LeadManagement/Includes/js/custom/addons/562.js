define(["config", "api", "uimanager"], function (config, api, UIManager) {
    //warburg
    var listingdetailview = {};
    var templatedetailview = {};

    listingdetailview.requestPrintApprovalButton = function (IdAppUser, IdDocument) {
        
        if (IdAppUser == api.getIdAppUser() && api.getUserType() == "Agent") {
            return '<button class="tip btn btn-gold js-approve-print" title="Submit to marketing for approval" data-id="' + IdDocument + '"><i class="icon-print"></i></button>';
        } else {
            return "";
        }
    }
    
    templatedetailview.getCKEditorCustomConfig =  function () {
        return '../ckeditor/config_edit_template_simple.js';
    }

    return {
        listingdetailview: listingdetailview,
        templatedetailview: templatedetailview
    };
});