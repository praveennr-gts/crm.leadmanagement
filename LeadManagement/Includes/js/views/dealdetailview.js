define(["mustache", "uimanager", "addonmanager", "api", "mobile", "config", "modals/upload-protected-manager", "modals/deal-manager", "backbone"], function (Mustache, UIManager, AddonManager, api, mobile, config, protectedUpload, dealManager) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {
            var me = this;
            AddonManager.getAddon(options.view, options, function (addon) {
                api.setViewCache("addon", addon);
                api.setViewCache("idDeal", options["id"]);
                //global values for Edit Commission Modal
                api.setViewCache("contractPrice", null);
                api.setViewCache("commissionPrice", null);
                api.setViewCache("commissionRate", null);
                api.setViewCache("sliderValue", null);
                api.setViewCache("commissionSign", "currency");
                api.setViewCache("recordLookup", null);
                me.render(options);
            });

        },

        render: function (options) {
            api.getViewCache("addon").init();
            var data = $.extend(options, { showSendTestimonials:api.getViewCache("addon").showSendTestimonialsButton(), showEdit: api.getUserType() == "Broker" });
            this.$el.html(UIManager.getTemplate({ template: "dealdetail", data: data }));
            UIManager.formatView(this);

            this.getDealData();

            var generateFileCallback = $.proxy(this.generateFileCallback, this);
           
            //docs
            $("body").on("mouseover", ".doc", function () {
                $(this).find(".download").show();
            }).on("mouseout", ".doc", function () {
                $(this).find(".download").hide();
            }).on("click", ".doc", function () {
                var iddealfile = $(this).data("id");
                var isPasswordProtected = $(this).data("protected");
                api.getViewCache("file").getFile(iddealfile, isPasswordProtected);
            });

            $("body").on("click", ".btn-addDoc", function () {
                api.getViewCache("file").showFileUpload();
            });

            $("body").on("refresh.protectedUpload", function () {
                api.getViewCache("file").getFiles();
            });

            //we will drag and drop later...
            $("body").on('click', ".js-dotted", function () {
                console.log("click the plus");                
                $(".js-select-file").trigger('click');
                event.preventDefault();
            });
            $("body").on('click',".js-select-file", function () {
                $(this).val("");
            });

            $("body").on('change', ".js-select-file", function () {
                for (var i = 0; i < this.files.length; i++) {
                    var file = this.files[i];
                    UIManager.generateFile(this, file, generateFileCallback);                    
                }
            });
           
            $("body").on("click", ".js-remove-file", function (e) {                
                $(e.currentTarget).closest("li.js-thumbnail-file").remove();
                var fileContainer = $(".js-file-container");                            
                fileContainer.find("li").first().show();
                event.preventDefault();
                //we do not remove the property thumbnail from record lookup we only update it...
            });
            
           
            return this;
        },

        events: {
            "click #btn_editCommission": "addCommission",
            "click #btn_editDeal": "editDeal",
            "click #btn_deleteDeal": "deleteDeal",
            "click .btn-lead-detail": "navigateToDetail",
            "click #btn_requestestimonial": "requestTestimonial",
            "click .leadinfo": "resetLeadInfo",
            "click #detailLead .btn-new": "showNewLeadForm",
            "click .btn-save-new-lead": "saveNewLead",
            "click #detailLead .btn-search-lead": "searchLead",
            "click .js-deallead": "selectLead"
        },
        selectLead: function (e) {
            var leadselected = $(e.currentTarget)
            var leadDetail = $("#detailLead");
            leadDetail.find("[name='leadName']").val(leadselected.text());
            leadDetail.find(".search-leads").find(".form-group").html("").end().hide();
            leadDetail.find("[name='idlead']").val(leadselected.data("id"));
            $(".btn-save-new-lead").removeClass('disabled');
        },
        searchLead: function (e) {
            
            var leadDetail = $("#detailLead");
            leadDetail.find("#newLeadInfo").hide();
            var term = leadDetail.find("[name=leadName]").val();
            if (term) {
                api.lookupLeadService({ match: term, mode: 0 }, function (returndata) {
                    if (returndata.Status) {
                        if (returndata.Data.leads.length == 0) {
                            leadDetail.find(".search-leads").find(".form-group").html("<p>No matching listings found.</p>").end().show();
                        } else {
                            var leaddata = "";
                            $.each(returndata.Data.leads, function (ind, lead) {
                                leaddata += ("<li class='js-deallead' data-id='" + lead.IdLead + "'><a >" + lead.Name + " [" + lead.Email + "]" + "</a></li>");
                            });
                            if (leaddata.length > 0) {                               
                                leadDetail.find(".search-leads").find(".form-group").html("<ul>" + leaddata + "</ul>").end().show();
                            }
                        }
                    }

                });      
                
            }
        },
        showNewLeadForm: function (e) {
            var leadDetail = $("#detailLead");
            leadDetail.find("[name='leadName']").val("");
            leadDetail.find("[name='idlead']").val("");
           

            if ($("#newLeadInfo").is(':visible')) {
                $("#newLeadInfo").hide();
                $(".btn-save-new-lead").addClass('disabled');
            } else {
                $(".btn-save-new-lead").removeClass('disabled');
                $("#newLeadInfo").show();
               
            }            
        },       
        saveNewLead: function (e) {
            var callback = $.proxy(this.getDealData, this);
            var idlead = $("#detailLead").find("[name='idlead']").val();
            if (idlead) {
                api.updateDeal({ "IdDeal": api.getViewCache("idDeal"), "IdLead": idlead}, function (result) {
                    UIManager.promptResult(result, "Save new client info", callback);
                });
            } else {
                //validate form if not valid
                var formdata = $("#newLeadInfo").serializeObject();
                if ($("#detailLead").find("[name='Email']").val()=="" || $("#detailLead").find("[name='Name']").val()=="") {
                    $("#newLeadInfo").validationEngine('showPrompt', 'Name and Email are required', 'load');
                    return false;
                }                
                api.createLead($.extend({}, formdata, { LeadType: getValueByKey(api.getLeadType(), "Others"), LeadStatus: getValueByKey(api.getLeadStatus(), "Closed") }), function (response) {
                    if (response.Status) {
                        api.updateDeal({ "IdDeal": api.getViewCache("idDeal"), "IdLead": response.Data.IdLead }, function (result) {
                            UIManager.promptResult(result, "Save new client info", callback);
                        });
                    }
                });
            } 
        },
        resetLeadInfo: function (e) {
            var callback = $.proxy(this.getDealData, this);
            var modal = UIManager.loadModal('modal-confirm',
            { title: "Reset Lead", what: "Are you sure you want to reset lead info?", additional: "", buttonOK: "Submit", buttonCancel: "Cancel", buttonColor:"red" },
            {},
            function (formData, modalComplete) {
                api.updateDeal({ "IdDeal": api.getViewCache("idDeal"), "IdLead":null }, function (response) {
                    modalComplete(response);
                    if (callback) callback(response);
                });
            });
            modal.modal("show");
        },        
        requestTestimonial: function () {
            
            var modal = {};
            var iddeal = api.getViewCache("idDeal");
           
            var buttonLabel = ["Request Testimonial", "Resend"];
            
            var showTestimonialStatusSection = function (testimonialData, message) {
                modal.find("[data-status='TESTIMONIAL']").hide();
                modal.find(".testimonial-status").each(function () {
                    $(this).hide();
                });
                
                var processStatus = testimonialData.ProcessStatus;
                

                modal.find(".btn-create").html(buttonLabel[0]);
                console.log(testimonialData);
                switch (processStatus) {
                    case -10:
                        {
                            modal.find("div[data-status='NO_TESTIMONIAL']").show();
                            modal.find(".btn-create").show();
                            modal.find(".btn-create").html(buttonLabel[0]);
                            modal.find(".btn-create").data("submittype", "create");
                            break;
                        }
                    case -1:
                        {
                            modal.find("div[data-status='ERROR']").show();
                            modal.find(".btn-create").hide();
                            break;
                        }                 
                    case 0:
                    case 2:
                    case 1:
                        {
                            modal.find("div[data-status='IN_PROGRESS']").show();                            
                            modal.find(".btn-create").html(buttonLabel[1]);
                            modal.find(".btn-create").show();
                            modal.find(".btn-create").data("submittype", "resend");
                            break;
                        }                    
                    case 10:
                        {
                            modal.find("[data-status='TESTIMONIAL']").show();
                            console.log(testimonialData);
                            if (buttonLabel[1]) {
                                modal.find(".btn-create").hide();                               
                            }
                            break;
                        }
                    default: {
                        break;
                    }
                }
            };           
          
            api.getTestimonial({ iddeal: iddeal }, function (response) {
                //if (response.Status) {
                console.log(response);
                var testimonialData = response.Data.testimonial;               
                var idTestimonial = testimonialData.IdTestimonial;
                modal = UIManager.loadModal(
                         "modal-testimonial",
                         $.extend({}, {
                             title: "Request Testimonial",
                             IdDeal: iddeal
                         }, testimonialData),
                         {},
                         function (formData, modalComplete) {
                             var params = { IdDeal: iddeal };
                             showTestimonialStatusSection({ ProcessStatus: 0 });
                             if (formData.submittype == "create") {
                                 api.requestTestimonial(params, function (data) {
                                     modalComplete(data);
                                     showTestimonialStatusSection(data.Data.testimonial);
                                 });
                             }
                             else {//resend 
                                 api.resendTestimonial($.extend({}, { IdTestimonial: idTestimonial }, params), function (data) {
                                     modalComplete(data);
                                     showTestimonialStatusSection(data.Data.testimonial);
                                 });
                             }
                             
                            

                         }, true);
                var el = modal.find('#rating-input');
                el.rating({
                    disabled:true,
                    min: 0,
                    max: 5,
                    step: 1,
                    value:testimonialData.Rating,
                    size: 'sm',
                    showClear: true,
                    starCaptions: {
                        1: 'Awful!',
                        2: 'Not Good',
                        3: 'It\'s Ok',
                        4: 'Pretty Good',
                        5: 'Perfect!'
                    }
                });
                showTestimonialStatusSection(testimonialData);
                modal.modal("show");
            });

        },
        generateFileCallback: function (filename, url, filetype, timeout) {
            if (!url) return;

            var fileContainer = $("#dataDeal").find(".js-file-container");
            var loadhandle;
            var completeLoad = function (e) {
                var fileContainer = $("#dataDeal").find(".js-file-container");
                clearInterval(loadhandle);
                fileContainer.find("li").last().after('<li class="js-thumbnail-file">' + '<div class="dotted" style="position:relative;"><a class="remove js-remove-file"></a><img src="' + e.path[0].src + '" class="thumbnail"/></div></li>');
                fileContainer.find(".loader").hide();
                fileContainer.find(".plus").show();
                fileContainer.find("li").first().hide();
                var recordLookup = api.getViewCache("recordLookup");
                
            };
            var tryToLoad = function (url, timeout) {
                loadhandle = setInterval(function () {
                    console.log(url);
                    var tempimg = new Image();
                    tempimg.src = "http://gimagesr.gabriels.net/RENO/ImageReader.aspx?W=140&H=140&BestFit=true&ImageURL=" + url;
                    tempimg.onload = completeLoad;
                }, timeout);
            };           
            var i = 0;
            timeout = timeout || 6000;
            //trying to load the image first time...
            var tempimg = new Image();
            tempimg.src = "http://gimagesr.gabriels.net/RENO/ImageReader.aspx?W=140&H=140&BestFit=true&ImageURL=" + url;

            tryToLoad(url, timeout);

            //we should call api.recordlookup to store url...
            fileContainer.find(".loader").show();
            fileContainer.find(".plus").hide();
            var params = $.extend({},  api.getViewCache("recordlookup"), {update:true, thumbnail:url});
            api.appendRecordLookup(params);
        },
        getDealData: function () {
            var generateFileCallback = $.proxy(this.generateFileCallback, this);
            api.getDeal({ "idDeal": api.getViewCache("idDeal"), "forcerefresh": true }, function (response) {
                var agents = [];
                if (response.Status) {
                    
                    var result = response.Data.deal;
                    if (result.NameAgentList !== "") agents.push(result.NameAgentList);
                    if (result.NameAgentBuy !== "") agents.push(result.NameAgentBuy);
                    result.DisplayDealStatus = getKeyByValue(api.getDealStatus(), result.IdDealStatus);
                    if (agents.length == 0) agents = "";
                    else agents = agents.join(", ");
                    var url;
                    if (result.PropertyThumbnail != '') {
                        generateFileCallback("", result.PropertyThumbnail, 0, 500);
                    } 
                    result = $.extend({}, result, { Agents: agents, ContractPriceFormatted: formatMoney(result.ContractPrice, 0, "", ",", "$") });
                    api.setViewCache("idlisting", result.IdListing);
                    var dealhtml = UIManager.getTemplate({ path: "misc/", template: "deal", data: result });
                    $("#dataDeal").html(dealhtml);
                    api.setViewCache("recordlookup", { idlisting: result.IdListing, channel: result.Channel, title: result.DisplayAddress, thumbnail: result.PropertyThumbnail });
                    var leadData = result.LeadContactData;
                    if (leadData) {
                        var regexPhoneUsa = /^\(?([0-9]{3})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$/;
                        if (leadData.Phone) {
                            if (regexPhoneUsa.test(leadData.Phone)) {
                                leadData.PhoneDisplay = leadData.Phone.replace(regexPhoneUsa, "($1) $2-$3");
                            } else
                                leadData.PhoneDisplay = leadData.Phone;
                        }
                        var extraInfo = [];
                        try {
                            if (leadData.ExtraInfo)
                                extraInfo = JSON.parse(leadData.ExtraInfo);
                        } catch (err) {
                            console.log(err);
                            // potential ExtraInfo serialization bug
                            // ignore all Extrainfo.
                        }
                        try {
                            $.each(extraInfo, function (ind, control) {
                                switch (control.control) {
                                    
                                    case "address":
                                        {
                                            //TODO: add function to render the address nicely 
                                            //if some of the address values are missed 
                                            leadData.ExtraInfoAddresses = $.grep(extraInfo, function (o) {
                                                return o.control == "address";
                                            });
                                            $.each(leadData.ExtraInfoAddresses, function (i, ele) {
                                                ele.displayAddress = "";
                                                var temp = [];
                                                temp.push(ele.address1);
                                                temp.push(ele.address2);
                                                temp.push(ele.city);
                                                temp.push((ele.state + " " + ele.zip).trim());
                                                temp.push(ele.country);
                                                //remove empty or undefined
                                                temp = temp.filter(function (e) {
                                                    return e;
                                                });
                                                ele.displayAddress = temp.join(", ");
                                            });
                                            break;
                                        }                                    
                                    default:
                                        {
                                            //add here user created extra info
                                            break;
                                        }
                                }
                            });



                        } catch (e) {
                            console.log(e);
                            console.log(extraInfo);
                        }

                    }
                    var leadhtml = UIManager.getTemplate({ path: "misc/", template: "deal_lead", data: result.LeadContactData });
                    $("#leadinfo").html(leadhtml);
                    
                    var file = new protectedUpload({ IdSource: api.getViewCache("idDeal"), IdFileType: FileTypeEnum.DEAL, "displayFilesEle": $("#dataDeal").find("#Docs") });
                    api.setViewCache("file", file);
                    api.getViewCache("file").getFiles();
                    $(".tip").tooltip();
                }

            });
        },

        checkType: function (val) {
            switch (val) {
                case "List":
                case null:
                    $(".agents").hide();
                    $(".buy-agent .uniform").val("");
                    $(".list-agent").show();
                    break;
                case "Buy":
                    $(".agents").hide();
                    $(".list-agent .uniform").val("");
                    $(".buy-agent").show();
                    break;
                case "Both":
                    $(".agents").show();
                    break;
            }
        },

        addCommission: function (e) {
            var getDealData = $.proxy(this.getDealData, this);
            var checkType = $.proxy(this.checkType, this);
            var processCommission = $.proxy(this.processCommission, this);

            api.getAgents(function (result) {
                api.getDeal({ "idDeal": api.getViewCache("idDeal") }, function (response) {
                    if (response.Status) {
                        var dealInfo = response.Data.deal;
                        var sign = "currency"; //default active state
                        var price = dealInfo.ContractPrice; //integer 
                        var commissionList = dealInfo.CommissionList; //integer
                        var commissionPrice = commissionList + dealInfo.CommissionBuy; //integer
                        var commissionRate = formatMoney(commissionPrice / price, 4, ".", ""); //4 decimal points
                        var sliderValue = formatMoney(commissionList / commissionPrice, 2, ".", ""); //2 decimal points

                        api.setViewCache("contractPrice", price);
                        api.setViewCache("commissionPrice", commissionPrice);
                        api.setViewCache("commissionRate", commissionRate);
                        api.setViewCache("sliderValue", sliderValue);

                        var dealData = $.extend({ }, dealInfo, { ContractPrice: formatMoney(price, 2) });
                        if (commissionPrice > 0) {
                            dealData = $.extend({}, dealInfo, { Commission: formatMoney(commissionPrice, 2),
                                PercentList: formatMoney(commissionList / price * 100, 2, ".", ""),
                                PercentBuy: commissionRate * 100 - dealInfo.PercentList,
                                CommissionList: formatMoney(commissionList, 2),
                                CommissionBuy: formatMoney(dealInfo.CommissionBuy, 2)
                            });
                          
                        }


                        var modal = UIManager.loadModal('modal-add-commission', { "agents": result },
                        $.extend({ title: "Edit Commission" }, dealData),
                        function (formData, modalComplete) {
                            formData["ContractPrice"] = formData["ContractPrice"].replace(/[^0-9\.]+/g, '');
                            formData["CommissionBuy"] = formData["CommissionBuy"].replace(/[^0-9\.]+/g, '');
                            formData["CommissionList"] = formData["CommissionList"].replace(/[^0-9\.]+/g, '');

                            var params = $.extend({ IdDeal: dealInfo.IdDeal }, formData);

                            api.updateDeal(params, function (result) {
                                modalComplete(result);
                                if (result.Status) {
                                    getDealData();
                                }
                            });
                        }, true);

                        if (!modal.loaded) {
                            modal.find(".ranged-slider-ui.commission-slide").slider({
                                range: "min",
                                min: 0,
                                max: 100,
                                step: 5,
                                value: sliderValue * 100, // between 0 - 100
                                stop: function (event, ui) {
                                    processCommission("slider", "", ui.value);
                                }
                            });

                            modal.on("change", ".deal-type", function () {
                                checkType($(this).val());
                            });

                            modal.on("click", ".comm-sign", function (e) {
                                if ($(this).hasClass("active")) {
                                    return false;
                                } else {
                                    var sign = $(this).data("sign");
                                    $(".comm-sign").removeClass("active");
                                    $(this).addClass("active");
                                    api.setViewCache("commissionSign", sign);


                                    if (sign == "percent") {
                                        $("input[name='Commission']").val(formatMoney(api.getViewCache("commissionRate") * 100, 2));
                                    } else {
                                        $("input[name='Commission']").val(formatMoney(api.getViewCache("commissionPrice"), 2));
                                    }
                                }
                            });

                            modal.on("change", ".deal-info", function () {
                                // validationEngine returns inversed for fields
                                if (!$(this).validationEngine("validate")) {
                                    var value = $(this).val();
                                    var name = $(this).attr("name");
                                    var sign = api.getViewCache("commissionSign");

                                    if (name == "ContractPrice" && value < 0) {
                                        $(this).validationEngine("showPrompt", "Contract price must be greater than 0", "load");
                                        $(".overlay").addClass("oncover");
                                        return false;
                                    }

                                    if (name == "Commission") {
                                        var price = api.getViewCache("contractPrice");

                                        if (sign == "currency") {
                                            if (parseFloat(value) < 0 || parseFloat(value) > price) {
                                                $(this).validationEngine("showPrompt", "Commission price must be between 0 - " + price, "load");
                                                $(".overlay").addClass("oncover");
                                                return false;
                                            }
                                        } else {
                                            if (parseFloat(value) < 0 || parseFloat(value) > 100) {
                                                $(this).validationEngine("showPrompt", "Commission percent must be between 0% - 100%", "load");
                                                $(".overlay").addClass("oncover");
                                                return false;
                                            }
                                        }
                                    }

                                    value = value.replace(/[^0-9\.]+/g, '');
                                    processCommission("deal", name, value);
                                    $(".overlay").removeClass("oncover");

                                } else {
                                    $(".overlay").addClass("oncover");
                                }
                            });

                            modal.on("change", ".percent-info", function () {
                                // validationEngine returns inversed for fields                        
                                if (!$(this).validationEngine("validate")) {
                                    var value = $(this).val();
                                    var name = $(this).attr("name");
                                    var commissionrate = api.getViewCache("commissionRate");

                                    if (parseFloat(value) < 0 || parseFloat(value) > commissionrate * 100) {
                                        $(this).validationEngine("showPrompt", "Percentage must be between 0% - " + commissionrate * 100 + "%", "load");
                                        return false;
                                    }

                                    value = value.replace(/[^0-9\.]+/g, '');
                                    processCommission("percent", name, value);
                                }
                            });

                            modal.on("change", ".price-info", function () {
                                // validationEngine returns inversed for fields 
                                if (!$(this).validationEngine("validate")) {
                                    var value = $(this).val();
                                    var name = $(this).attr("name");
                                    var price = api.getViewCache("commissionPrice");

                                    if (parseFloat(value) < 0 || parseFloat(value) > price) {
                                        $(this).validationEngine("showPrompt", "Price must be between 0 - " + price, "load");
                                        return false;
                                    }

                                    value = value.replace(/[^0-9\.]+/g, '');
                                    processCommission("price", name, value);
                                }
                            });

                            modal.on("focusin", ".formatMoney", function () {
                                $(this).val($(this).val().replace(/[^0-9\.-]+/g, ''));
                            });

                            modal.on("focusout", ".formatMoney", function () {
                                if (!$(this).validationEngine("validate")) {
                                    $(this).val(formatMoney($(this).val(), 2));
                                }
                            });

                        }

                        checkType(dealInfo.DealSide);

                        if (commissionPrice > 0) {
                            $(".overlay").removeClass("oncover");
                        } else {
                            $(".overlay").addClass("oncover");
                        }

                        modal.modal("show");
                    }
                }, true);

            });
        },

        processCommission: function (type, name, value) {

            var commissionObj = {};
            var contractprice = api.getViewCache("contractPrice");
            var commissionprice = api.getViewCache("commissionPrice");
            var commissionrate = api.getViewCache("commissionRate");
            var slidervalue = api.getViewCache("sliderValue");
            var commissionlist, commissionbuy, percentlist, percentbuy;
            var sign = api.getViewCache("commissionSign");

            switch (type) {
                case "deal":
                    {
                        if (name == "ContractPrice") {
                            contractprice = value;
                            commissionprice = contractprice * commissionrate;

                            commissionObj["ContractPrice"] = contractprice; // leave formatMoney to focusout event
                            commissionObj["Commission"] = (sign == "currency") ? formatMoney(commissionprice, 2) : formatMoney(commissionrate * 100, 2);
                            api.setViewCache("contractPrice", contractprice);

                        } else {
                            if (sign == "percent") {
                                commissionrate = value / 100;
                                commissionprice = contractprice * commissionrate;
                            } else {
                                commissionprice = value;
                                commissionrate = commissionprice / contractprice;
                            }

                            commissionObj["ContractPrice"] = formatMoney(contractprice, 2);
                            commissionObj["Commission"] = (sign == "currency") ? commissionprice : commissionrate * 100; // leave formatMoney to focusout event
                            api.setViewCache("commissionRate", commissionrate);
                        }
                        api.setViewCache("commissionPrice", commissionprice);

                        commissionlist = commissionprice * slidervalue;
                        commissionbuy = commissionprice - commissionlist;
                        percentlist = commissionlist / contractprice;
                        percentbuy = commissionbuy / contractprice;

                        commissionObj["CommissionList"] = formatMoney(commissionlist, 2);
                        commissionObj["CommissionBuy"] = formatMoney(commissionbuy, 2);

                        break;
                    }
                case "price":
                    {
                        if (name == "CommissionList") {
                            commissionlist = value;
                            commissionbuy = commissionprice - commissionlist;
                            commissionObj["CommissionList"] = commissionlist; // leave formatMoney to focusout event
                            commissionObj["CommissionBuy"] = formatMoney(commissionbuy, 2);
                        } else {
                            commissionbuy = value;
                            commissionlist = commissionprice - commissionbuy;
                            commissionObj["CommissionBuy"] = commissionbuy; // leave formatMoney to focusout event
                            commissionObj["CommissionList"] = formatMoney(commissionlist, 2);
                        }
                        percentlist = commissionlist / contractprice;
                        percentbuy = commissionrate - percentlist;
                        slidervalue = commissionlist / commissionprice;

                        commissionObj["ContractPrice"] = formatMoney(contractprice, 2);
                        commissionObj["Commission"] = (sign == "currency") ? formatMoney(commissionprice, 2) : formatMoney(commissionrate * 100, 2);

                        $(".ranged-slider-ui.commission-slide").slider("option", "value", slidervalue * 100);
                        api.setViewCache("sliderValue", slidervalue);

                        break;
                    }
                case "percent":
                    {
                        if (name == "PercentList") {
                            percentlist = value / 100;
                            percentbuy = commissionrate - percentlist;
                        } else {
                            percentbuy = value / 100;
                            percentlist = commissionrate - percentbuy;
                        }
                        commissionlist = contractprice * percentlist;
                        commissionbuy = commissionprice - commissionlist;
                        slidervalue = commissionlist / commissionprice;

                        commissionObj["ContractPrice"] = formatMoney(contractprice, 2);
                        commissionObj["Commission"] = (sign == "currency") ? formatMoney(commissionprice, 2) : formatMoney(commissionrate * 100, 2);
                        commissionObj["CommissionList"] = formatMoney(commissionlist, 2);
                        commissionObj["CommissionBuy"] = formatMoney(commissionbuy, 2);

                        $(".ranged-slider-ui.commission-slide").slider("option", "value", slidervalue * 100);
                        api.setViewCache("sliderValue", slidervalue);

                        break;
                    }
                case "slider":
                    {
                        slidervalue = value / 100;
                        commissionlist = commissionprice * slidervalue;
                        commissionbuy = commissionprice - commissionlist;
                        percentlist = commissionlist / contractprice;
                        percentbuy = commissionbuy / contractprice;

                        commissionObj["ContractPrice"] = formatMoney(contractprice, 2);
                        commissionObj["Commission"] = (sign == "currency") ? formatMoney(commissionprice, 2) : formatMoney(commissionrate * 100, 2);
                        commissionObj["CommissionList"] = formatMoney(commissionlist, 2);
                        commissionObj["CommissionBuy"] = formatMoney(commissionbuy, 2);

                        $(".ranged-slider-ui.commission-slide").slider("option", "value", value);
                        api.setViewCache("sliderValue", slidervalue);
                        break;
                    }
                default:
                    {
                        break;
                    }
            }

            commissionObj["PercentList"] = formatMoney(percentlist * 100, 2);
            commissionObj["PercentBuy"] = formatMoney(percentbuy * 100, 2);


            $(".modal-dynamic").deserializeJSON(commissionObj);

        },

        deleteDeal: function () {
            api.deleteDeal({ iddeal: api.getViewCache("idDeal") }, function (result) {
                UIManager.promptResult(result, "Delete Deal", function () {
                    window.setTimeout(function () { UIManager.navigateTo("DealManager"); }, 2000);
                });

            });
        },

        editDeal: function () {
            var getDealData = $.proxy(this.getDealData, this);

            api.getDeal({ "idDeal": api.getViewCache("idDeal") }, function (response) {
                if (response.Status) {
                    var dealInfo = response.Data.deal;

                    var settings = {
                        DisplayAddress: dealInfo.DisplayAddress,
                        IdListing: dealInfo.IdListing,
                        PropertyThumbnail: dealInfo.PropertyThumbnail,
                        Channel: dealInfo.Channel,
                        ListingPrice: formatMoney(dealInfo.ListingPrice, 0, ""),
                        MLSId: dealInfo.MLSId,
                        leadName: dealInfo.LeadName,
                        idlead: dealInfo.IdLead,
                        ContractPrice: formatMoney(dealInfo.ContractPrice, 0, ""),
                        ClosingDate: getShortDateString(new Date(dealInfo.ClosingDate)),
                        iddealstatus: dealInfo.IdDealStatus,
                        iddealtype:dealInfo.IdDealType,
                        source: "dealdetailview"
                    };
                    dealManager.editDeal(api.getViewCache("idDeal"), settings, getDealData);
                }
            });
        },

        navigateToDetail: function (e) {
            var id = $(e.currentTarget).data("id");
            UIManager.navigateTo("LeadDetail", { id: id }, config.enableGTS);
        }

    });
});