define(["uimanager", "api", "config", "mustache"], function (UIManager, api, config, Mustache) {
    var orderPrints = {};
    orderPrints.customerProfileId = null;
    orderPrints.paymentProfileId = null;

    orderPrints.validation = false;
    //modal parameters
    var settings = '';
    var modalDefaults = '';
    var modalCallback = function (formData, modalComplete) {
        $("#form_orderPrint .btn-submit").prop("disabled", true);
        var cvv = formData["CVV"];
        var ccardNumber = formData["Card Number"];
        var ccardExpDate = formData["Expiration Date"];
        ccardExpDate = ccardExpDate.replace("/", "");
        var idDocument = formData["Document ID"];
        var ccardSave = formData["Save Card"];

        delete formData["CVV"];
        delete formData["Card Number"];
        delete formData["Expiration Date"];


        var params = { "Body": '',
            "idDocument": idDocument,
            "ccardCVV": cvv,
            "ccardNumber": ccardNumber,
            "ccardExpDate": ccardExpDate,
            "ccardSave": ccardSave,
            "orderMetaData": JSON.stringify(formData),
            "paymentProfileId": orderPrints.paymentProfileId,
            "customerProfileId": orderPrints.customerProfileId
        };
        api.processPrintBrochurePayment(params, function (result) {
            modalComplete(result);
        });
    };

    orderPrints.render = function (source, agent) {
        var me = this;
        source.DocumentMetaData = (typeof (source.DocumentMetaData) == "object") ? source.DocumentMetaData : JSON.parse(source.DocumentMetaData);

        api.getCustomerPaymentProfiles(function (response) {
            var modalcontext = {
                title: 'Order Prints',
                documentDetails: source,
                meta: source.DocumentMetaData,
                agentInformation: agent
            };

            if (response.Status) {
                orderPrints.customerProfileId = response.Data.CustomerProfileId;
                paymentprofile = { "profile": { "expirationDate": response.Data.CCardExpirationDate,
                    "ccardName": response.Data.CCardName,
                    "ccardNumber": response.Data.CCardNumber,
                    "customerPaymentProfileId": response.Data.CustomerPaymentProfileId
                }
                };

            }

            var modal = UIManager.loadModal('modal-order-prints',
                $.extend({}, modalcontext, { profile: { expirationDate: response.Data.CCardExpirationDate,
                    ccardName: response.Data.CCardName,
                    ccardNumber: response.Data.CCardNumber,
                    customerPaymentProfileId: response.Data.CustomerPaymentProfileId
                }
                }),
                modalDefaults, modalCallback, true);

            me.handleRadioButtons(modal);

            me.calendar(modal);
            me.bindEvents(modal, source);
            modal.modal("show");
            if (response.Data.CustomerPaymentProfileId) {
                //if there are saved cards

                modal.find(".js-profile-card").val(response.Data.CustomerPaymentProfileId);
                $.uniform.update();
                $(".js-profile-card").trigger("change");
            }

        });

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
        modal.find(".js-profile-card").on('change', function () {

            var customerPaymentProfileId = $(this).find("option:selected").val();

            if (customerPaymentProfileId) {

                me.paymentProfileId = customerPaymentProfileId;
                var ccNumber = $(this).find("option:selected").data("ccardnumber");
                var expirationDate = $(this).find("option:selected").data("expdate");

                modal.find("input[name='Card Number']").val("XXXXXXXX" + ccNumber).validationEngine('hide', { binded: false });
                modal.find("input[name='Expiration Date']").val(expirationDate).validationEngine('hide', { binded: false });
                modal.find("input[name='CVV']").val("XXX").validationEngine('hide', { binded: false });

            } else { // add new card
                me.paymentProfileId = null;

                modal.find("input[name='Card Number']").val("").validationEngine('hide');
                modal.find("input[name='Expiration Date']").val("").validationEngine('hide');
                modal.find("input[name='CVV']").val("").validationEngine('hide');

                //address fields
            }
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
                            items.push({ name: "Order Total", value: formatMoney(amount, 2, ".", ",", "$"), style: "strong" });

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
