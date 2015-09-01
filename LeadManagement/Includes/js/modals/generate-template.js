define(["uimanager", "api", "config"], function (UIManager, api, config) {
    var generateTemplate = {};

    generateTemplate.render = function () {
        var me = this;

        var modal = UIManager.getModal(
            'modal-template',
            { "title": "Add Template", "Name": "", "IdEmailTemplateGroup": 0, "DefaultCC": "", "DefaultBCC": "", "Subject": "", IsShared: api.getUserType() == "Broker" ? "Y" : "N" },
            function (formData, modalComplete) {

                var params = $.extend({ "Body": "", IsShared: $('.isShared').prop('checked') ? "Y" : "N" }, formData);
                params.Subject = modal.find("input[name='Name']").val();

                if (modal.find('.js-write').prop('checked')){
                    api.addTemplate(params, function (result) {
                        modalComplete(result);
                        if (result.Status) {
                            setTimeout(function () { UIManager.navigateTo("TemplateDetail", { id: result.Data.IdEmailTemplate }); }, 500);
                        }
                    });
                } else {
                    //go to step 2
                    //alert("Under construction");
                    me.chooseTheme();
                    
                }
            });

        modal.find('.icheck').prop('checked', (api.getUserType() == "Broker"));
        modal.find(".js-write").prop('checked', true);
        modal.find('.icheck').iCheck('update');
        modal.modal("show");

        api.setViewCache("generateTemplate", modal);
    };

    // 2nd Step
    generateTemplate.chooseTheme = function (){
        var me = this;
        var modal = api.getViewCache("generateTemplate");

        //move first step out of the user view
        modal.find(".js-step-one").attr("position", "right");
        modal.find(".js-modal-body").addClass("no-overflow");

        //show content of the second step
        modal.find(".js-step-two").show();
        modal.find(".js-modal-title").text("Select theme");
        setTimeout(function(){ 
            modal.find(".js-step-one").hide();
            modal.find(".js-step-two").addClass("visible");
        }, 500);

        //select theme
        modal.find(".js-select-theme").on('click', function(){
            modal.find(".js-select-theme[disabled]").removeAttr('disabled').text("Select");
            $(this).prop('disabled', true).text("Selected");

            var image = $(this).parent().parent().find(".js-theme-image").css("background-image");
            if (image == "none"){
                modal.find(".js-theme-preview").empty().css("background-image", "none").html('<span>No preview available</span>');
            } else {
                modal.find(".js-theme-preview").empty().css("background-image", image);
            }

            modal.find(".js-toolbar").attr('visible', true);
            modal.find(".preview-overflow").addClass("smaller");
        });

        //search themes
        modal.find(".js-search-themes").on('keyup', function(){
            var name = modal.find(".js-search-themes").val().toLowerCase();
            modal.find(".js-theme h5").each(function(){ 
                var id = $(this).data("id");
                ($(this).text().toLowerCase().indexOf(name) !== -1) ? modal.find(".js-theme[data-id=" + id + "]").show() : modal.find(".js-theme[data-id=" + id + "]").hide();
            });
        });

        //collapse panel when we don't have enough space to display the information
        modal.find(".js-collapse").on('click', function(){
            ($(this).parent().hasClass("open")) ? $(this).parent().removeClass("open") : $(this).parent().addClass("open");
        });

        //go to 3rd step
        modal.find(".js-next").on('click', function(){
            me.customizeTemplate();
        });
     };

    generateTemplate.customizeTemplate = function(){
        alert("Under construction");
    }

    return generateTemplate;
});
