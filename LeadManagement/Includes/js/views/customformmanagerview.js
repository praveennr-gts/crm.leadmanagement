define(["mustache", "uimanager", "addonmanager", "api", "mobile", "config", "backbone"], function (Mustache, UIManager, AddonManager, api, mobile, config) {
    return Backbone.View.extend({
        el: "#mainContentView",

        initialize: function (options) {

            var me = this;
            AddonManager.getAddon(options.view, options, function (addon) {
                api.setViewCache("addon", addon);
                api.setViewCache("idcustomform", options["id"]);
                api.setViewCache("formconfig", []);
                me.render(options);
               
            });
        },
        render: function (options) {
            if (options.isMobile) {
                this.renderMobile(options);
            } else {
                this.renderBrowser(options);
            }
            return this;
        },

        events: {
            "click .btn-form-submit": "submitForm",
            "click .btn-reset": "resetForm"
        },

        renderMobile: function (options) {
            //TODO
        },
        resetForm_: function () {

            var form = $("#frmForm");
            //we need to have reset functionality..
            form.html("");
            $("#reportList").find("li").removeClass("active");
            $("#frmName").html("");
            $("#frmDescription").html("");
           
        },
        resetForm: function () {
            var idcustomform = api.getViewCache("idcustomform");
            var customform = api.getViewCache("customForms").filter(function (ele) {
                return ele.IdCustomForm = idcustomform;
            });           
            var data = JSON.parse(customform[0].FormConfigData);
            this.buildForm(data);
        },
        submitForm: function () {
            var form = $("#frmForm");
            //we can add all the info of the custom form configuration - 
            var formdata = form.serializeObject();
            var params = { IdCustomForm: api.getViewCache("idcustomform"), SubmissionData: JSON.stringify(formdata) };
            console.log(params);

            var resetForm = $.proxy(this.resetForm, this);
            api.pushCustomFormSubmission(params, function (response) {
                //the request has been submitted for processing...
                UIManager.promptResult(response, "Process Form Submission");
                if (response.Status) {
                    resetForm();
                }

            });           

        },
        
        renderBrowser: function (options) {
            var me = this;
            var $el = me.$el;

            /*
            //should we get all forms first? 
            this.$el.html(UIManager.getTemplate({
                template: "customformmanager", data: $.extend({}, options, { formtype: api.getViewCache("customformtype"), FormTypeDisplay: "General Ad/Banner/Signage" })
            }));
           
            api.getFormConfigData({ IdCustomFormType: api.getViewCache("customformtype") }, function (formconfig) {
                    api.setViewCache("formconfig", formconfig);
                    me.buildForm();
                    UIManager.formatView(me);

            });*/

            
            api.getCustomForms({}, function (result) {
                var custforms = result.Data.customForms;               

                var grouplookup = {};
                for (var frm in custforms) {
                    //creating a distinct list of groups - lookup - we don't need the groups but just if we will I am keeping it...

                    if (!grouplookup.hasOwnProperty(custforms[frm]["GroupName"])) grouplookup[custforms[frm]["GroupName"]] = [];
                    grouplookup[custforms[frm]["GroupName"]].push(custforms[frm]);
                }
                var groups = [];
                for (var groupName in grouplookup) {
                    groups.push({ "groupName": groupName, "forms": grouplookup[groupName] });
                }

                console.log(groups);

                api.setViewCache("customForms", custforms);
                var idcustomform = api.getViewCache("idcustomform");
                console.log(idcustomform);
                var customform = custforms.filter(function (ele) {
                    return ele.IdCustomForm ==idcustomform;
                });
                console.log(custforms.length);
                console.log(customform[0]);
                var data = $.extend({}, options, { form: customform[0] });
                //var data = $.extend({}, options, { groups: groups });
                $el.html(UIManager.getTemplate({ template: "customformmanager", data: data }));
                UIManager.formatView(me);

                var data = JSON.parse(customform[0].FormConfigData);
                $("#frmName").html(customform[0].Name);
                $("#frmDescription").html(customform[0].Description);
                me.buildForm(data);

            });           
            $("body").on('click', '.form-name', function () {
                if ($(this).hasClass("active")) return false;
                else {
                    var idcustomform = $(this).children().data("value");
                    $("#reportList").find("li").removeClass("active");
                    $(".datetimepicker").remove();

                    if (idcustomform !== 0) {
                        api.setViewCache("IdCustomForm", idcustomform);
                        var formConfig = api.getViewCache("customForms").filter(function (customform) {
                            return customform.IdCustomForm == idcustomform;
                        });

                        console.log(JSON.parse(formConfig[0].FormConfigData));
                        var data = JSON.parse(formConfig[0].FormConfigData);
                        $("#frmName").html(formConfig[0].Name);
                        $("#frmDescription").html(formConfig[0].Description);
                        me.buildForm(data);
                        $(this).addClass("active");
                        

                    } else {
                        //$("#reportConfig").html("");
                        //$("#reportData").html("");
                        //api.setViewCache("IdReport", null);
                    }

                }
            });
        },
        buildForm: function (formconfig) {
            var me = this;
            //var formconfig = api.getViewCache("formconfig");
            var form = $("#frmForm");
            api.getBrokerAgents(function (result) {
                var agents = $.extend(true, [], result);
                var html = "";
                formconfig.forEach(function (ele) {
                    var template = "#" + ele.template;
                    if (ele.template == "tpl_agent") {
                        ele = $.extend({}, { agents: agents }, ele);
                    }
                    //<button class="btn btn-blue btn-submit">Submit</button>
                    html += (Mustache.render($(template).html(), ele));
                   
                });
                form.html(html).find(".uniform").uniform();

                UIManager.formatView(me);
                
                /*form.deserializeJSON({
                    "headline": "OWN A PIECE OF HISTORY",
                    "property_address": "STAUNTON HILL ESTATE, 1100 Magnolia Lane, Brookneat, VA",
                    "property_list_price": "N/A",
                    "agent1": "1486-4025710",
                    "agent1_headshot": "Y",
                    "providing_photo": "Y",
                    "point_of_contact": "irinak@gabriels.net",
                    "notes": "this is form submission test"
                });

                form.find(".chzn-select").trigger("change");
                form.find(".icheck").iCheck('update');
                form.find(".btn-group .btn input[type='radio']:checked").closest('.btn').addClass("active");

                form.find(".tagsInput").each(function (index, value) {
                    $(this).importTags(defaults[value.name]);
                });

                $.uniform.update();*/

                form.find(".form_datetime").datetimepicker({
                    format: "m/d/yyyy",
                    autoclose: true,
                    startView: "month",
                    minView: "month",
                    maxView: "month",
                    todayBtn: true,
                    minuteStep: 15,
                    startDate: getTodayDate("yyyy-mm-dd"),
                    pickerPosition: "bottom-right"
                });
            });
        }

    });
});
