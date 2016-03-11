define(["uimanager", "api", "config", "mustache"], function (UIManager, api, config, Mustache) {
    var orderPrints = {};

    orderPrints.validation = false;

    //modal parameters
    var settings = '';
    var modalDefaults = '';
    var modalCallback = function (formData, modalComplete) {
        //var params = $.extend({ "Body": '' }, formData);

        /*api.test(params, function (result) {
            modalComplete(result);
            if (result.Status) {

            }
        });*/
    };

    orderPrints.render = function (source, agent) {
        var me = this;

        var modal = UIManager.loadModal('modal-order-prints',
            {
                title: 'Order Prints',
                documentDetails: source,
                agentInformation: agent
            },
            modalDefaults, modalCallback);

        me.handleRadioButtons(modal);
        me.calendar(modal);
        me.bindEvents(modal, source);
        modal.modal("show");
        /*if (!modal.loaded) {

        }*/
    };

    orderPrints.handleRadioButtons = function(modal){
        var radioOne = modal.find('.js-icheck-one'), val;

        //set default to 'business' for radio two
        modal.find('#radio-4').iCheck('check');
        radioOne.iCheck('disable');

        //enable and change radio state only when ship quantity is != from 0
        modal.find('.js-ship-quantity').on('input change', function(){
            if ($(this).val() == 0) {
                radioOne.iCheck('uncheck');
                radioOne.iCheck('disable');
                val = false;
            } else {
                radioOne.iCheck('enable');
                if (!val) modal.find('#radio-1').iCheck('check');
            }
        });

        //we need to know if any radio button was clicked in order to set the default to #radio-1
        radioOne.on('ifClicked', function(event){
            val = true;
        });
    };

    orderPrints.calendar = function(modal){
        modal.find(".js-calendar").datetimepicker({
            format: "mm/yy",
            startView: "year", 
            minView: "year"
        });
    };

    orderPrints.bindEvents = function(modal, source){
        var me = this;

        modal.find(".js-view-proof").on('click', function () {
            me.viewProof(source);
        });
        modal.find(".js-check-out").on('click', function () {
            me.partialValidation(modal);
            modal.find("form").validationEngine('validate');
        });
        modal.find(".js-back").on('click', function () {
            modal.find(".js-cover").hide();
            me.validation = false;
        });
    };

    orderPrints.viewProof = function (source) {
        var w = window.open("", 'printFlyer', "width=800, height=500, scrollbars=yes");
        w.document.write(source.DocumentContent);
    };

    orderPrints.partialValidation = function(modal){
        var me = this;

        modal.find("form").validationEngine('attach', {
          onValidationComplete: function(form, status){
            if(status && me.validation == false){
                var html = Mustache.render($('#order-print-list').html(), {'items': modal.find("form").serializeArray()});
                modal.find(".js-order-details").empty().append(html);
                modal.find(".js-cover").show(); 
                me.validation = true;
            }
          }  
        });
    };

    return orderPrints;
});
