define(["uimanager", "api", "config", "mustache"], function (UIManager, api, config, Mustache) {
    var orderPrints = {};

    orderPrints.validation = false;
    //modal parameters
    var settings = '';
    var modalDefaults = '';
    var modalCallback = function (formData, modalComplete) {
        var cvv = formData["CVV"];
        var ccardNumber = formData["Card Number"];
        var ccardExpDate = formData["Expiration Date"];
        ccardExpDate = ccardExpDate.replace("/", "");
        //var amount = 0.1 * formData["Ship Quantity"];
        var idDocument = formData["Document ID"];

        delete formData["CVV"];
        delete formData["Card Number"];
        delete formData["Expiration Date"];


        var params = { "Body": '',
            "idDocument": idDocument,
            "ccardCVV": cvv,
            "ccardNumber": ccardNumber,
            "ccardExpDate": ccardExpDate,
            //"amount": amount,
            "orderMetaData": JSON.stringify(formData)
        };
        api.processPrintBrochurePayment(params, function (result) {
            modalComplete(result);
        });
    };

    orderPrints.render = function (source, agent) {
        var me = this;

        source.DocumentMetaData = (typeof(source.DocumentMetaData) == "object") ? source.DocumentMetaData : JSON.parse(source.DocumentMetaData);
        var modal = UIManager.loadModal('modal-order-prints',
            {
                title: 'Order Prints',
                documentDetails: source,
                meta: source.DocumentMetaData,
                agentInformation: agent
            },
            modalDefaults, modalCallback, true);

        me.handleRadioButtons(modal);
        me.calendar(modal);
        me.bindEvents(modal, source);
        modal.modal("show");
        /*if (!modal.loaded) {

        }*/
    };

    orderPrints.handleRadioButtons = function (modal) {
        var radioOne = modal.find('.js-icheck-one'), val;

        //set default to 'business' for radio two
        modal.find('#radio-4, #radio-1').iCheck('check');
        //modal.find('#radio-1').iCheck('check');
        /*radioOne.iCheck('disable');

        //enable and change radio state only when ship quantity is != from 0
        modal.find('.js-ship-quantity').on('input change', function () {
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
        radioOne.on('ifClicked', function (event) {
            val = true;
        });*/
    };

    orderPrints.calendar = function (modal) {
        modal.find(".js-calendar").datetimepicker({
            format: "mm/yy",
            startView: "year",
            minView: "year"
        });
    };

    orderPrints.bindEvents = function (modal, source) {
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

    orderPrints.partialValidation = function (modal) {
        var me = this;

        var order = $("#form_orderPrint"); //modal.find("form:first");

        var orderMetaData = $.extend({}, order.serializeObject());
        delete orderMetaData["CVV"];
        delete orderMetaData["Card Number"];
        delete orderMetaData["Expiration Date"];

        order.validationEngine('attach', {
            onValidationComplete: function (form, status) {
                if (status && me.validation == false) {

                    api.calculatePrintOrderAmount({ "orderMetaData": JSON.stringify(orderMetaData) }, function (response) {
                        if (response.Status) {
                            var amount = response.Data.amount;
                            
                            var items = order.serializeArray();
                            items.push({ name: "Order Total", value: formatMoney(amount, 2, ".", ",", "$") , style: "strong"});
                            var html = Mustache.render($('#order-print-list').html(), { 'items': items });
                            modal.find(".js-order-details").empty().append(html);
                            modal.find(".js-cover").show();
                            me.validation = true;
                        } else {
                            //what do we do here...
                            me.validation = false;

                        }

                    });
                }
                return status;
            }
        });
    };

    return orderPrints;
});
