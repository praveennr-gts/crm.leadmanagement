define(["uimanager", "api", "config", "mustache"], function (UIManager, api, config, Mustache) {
    var generateBrochure = {};

    generateBrochure.documentTypes = [{ Title: "Print Marketing", Subtitle: "Property Flyer, Brochure, Postcards" },
    //{ Title: "Property Brochure", Subtitle: "Folding Print" },
                                      {Title: "Email Marketing", Subtitle: "Property Campaign, HTML Newsletter"}];

    generateBrochure.menu = [{ option: "Header", class: "option-header" },
                             { option: "Image", class: "option-images" },
                             { option: "Text", class: "option-text" },
                             { option: "Agent", class: "option-agent" },
                             { option: "Footer", class: "option-footer" },
                             { option: "Theme", class: "option-theme"}];

    generateBrochure.steps = [{ value: "Select document type" },
                              { value: "Customize document" },
                              { value: "Print/Email document"}];

    generateBrochure.Step = { currentStep: 0 }; //set first step to 0 as default  
    generateBrochure.StepOne = { currentDocument: 0, enableNext: false, selectedDocumentType: '' }; //enableNext is true if user can proceed to the next step
    generateBrochure.StepTwo = { enableNext: false, visited: false }; //use this to load listing and agent data only once

    generateBrochure.template = ''; //storing the current template e.g 001.js
    generateBrochure.imgTemp = '';  //store current dragged image
    generateBrochure.navigationCreated = false;
    generateBrochure.templateContent = '';
    generateBrochure.listingData = '';
    generateBrochure.agentData = '';
    generateBrochure.agentDataCustom = '';
    //multipleEdits will have inside an array which will be used to store the value of the edited text; structure [{id: 0, data: "data"},{id: 1, data: "data"}] 
    generateBrochure.flyerContent = { agentDetail: '', propertyDetail: '', multipleEdits: '' };
    generateBrochure.editTextButton = '<div class="js-button-edit placeholder"><span class="text" title="Edit Text"><i class="icon-pencil"></i></span></div>';
    generateBrochure.paginationCurrentPage = '';
    generateBrochure.lastKnownHeight = '';
    generateBrochure.themeIdOverride = [288,514,525,170,530];// id websites that need theme override -- 170 included for Olive Luxury Real Estate Demo
    generateBrochure.overrideTheme = false;
    generateBrochure.rotation = 0;
    generateBrochure.menuOptions = '';
    generateBrochure.modal = '';
    generateBrochure.cachedImages = '';
    //similar to multipleEdits; this stores all type of text (it's not limited only to property description); structure [{id: 0, data: "data"},{id: 1, data: "data"}]
    generateBrochure.textEditorStorage = '';
    generateBrochure.currentTemplateId = '';
    generateBrochure.keptSections = '';

    //modal parameters
    var settings = '';
    var modalDefaults = '';
    var modalCallback = function (formData, modalComplete) {
        //TODO add IsShared: $('.isShared').prop('checked') ? "Y" : "N" },
        var params = $.extend({ "Body": generateBrochure.templateContent, IsShared: "N" }, formData);

        api.addTemplate(params, function (result) {
            modalComplete(result);
            if (result.Status) {
                setTimeout(function () { UIManager.navigateTo("TemplateDetail", { id: result.Data.IdEmailTemplate }); }, 500);
            }
        });
    };

    generateBrochure.render = function (listingData, agentData, agentDataCustom) {
        var me = this;

        me.listingData = listingData;
        me.agentData = agentData;
        me.agentDataCustom = agentDataCustom;
        var modal = UIManager.loadModal('modal-brochure',
            {
                id: agentData.IdWebsite,
                title: 'Generate Template',
                documentTypes: me.documentTypes,
                steps: me.steps,
                options: me.menu,
                photos: me.encodeImageURL(me.listingData.Photos),
                enablePremiumBrochureProcessing: config.enablePremiumBrochureProcessing
            },
            modalDefaults, modalCallback);

        me.modal = modal;
        modal.modal("show");
        if (!modal.loaded) {
            me.selectStep();
            me.privateTemplates();
            me.bindEvents();
            me.selectDocumentType();
        }

    };

    generateBrochure.encodeImageURL = function (photos) {
        //fix to listing enhancement double encoding problem
        //lets not encode original images.-- Irina
        var temp = $.extend(true, [], photos);
        for (i = 0; i < temp.length; i++) {
            temp[i].Value = encodeURIComponent(temp[i].Value);
        }
        return temp;
    };

    generateBrochure.selectStep = function (index) {
        var me = this;
        var item = $(".js-subheader-item");

        //remove current state 
        if (index != undefined && index != me.Step.currentStep) {
            $(item[me.Step.currentStep]).removeClass("current");
            me.Step.currentStep = index;
            me.changeStep();
        }

        //add current state 
        $(item[me.Step.currentStep]).addClass("current");

        //display available buttons for each step
        me.buttonSelection();
    };

    generateBrochure.selectDocumentType = function (index) {
        var me = this;
        var item = $(".js-document-type");

        //remove current state 
        if (index != undefined && index != me.StepOne.currentDocument) {
            $(item[me.StepOne.currentDocument]).removeAttr("active");
            me.StepOne.currentDocument = index;
            this.changeDocumentType();
        }

        $(item[me.StepOne.currentDocument]).attr('active', 'true');
    };

    generateBrochure.triggerMenuClick = function (i) {
        $($(".js-subheader-item")[i]).trigger('click');
    };

    /*generateBrochure.privateTemplates = function (){
    var me = this;
    var subtype = $(".js-select-type");

    subtype.each(function(index) {
    if ($(this).attr("private") != undefined && $(this).attr("private") != me.agentData.IdWebsite){
    $(this).hide();
    }
    })
    };*/

    generateBrochure.privateTemplates = function () {
        var me = this;
        var subtype = $(".js-select-type");

        subtype.each(function (index) {

            var privateId = $(this).attr("private");
            var privateIdsArray = [];

            if (privateId != undefined && privateId.indexOf(",") > -1) {
                privateIdsArray = privateId.split(",");
            } else {
                privateIdsArray.push(privateId);
            }
            for (var i = 0; i < privateIdsArray.length; i++) {

                if (privateIdsArray[i] != undefined && !(JSON.stringify(privateIdsArray).indexOf(('"' + (me.agentData.IdWebsite).toString() + '"')) > -1)) {

                    $(this).hide();
                }
            }
        })
    };

    generateBrochure.bindEvents = function () {
        var me = this;
        var subtype = $(".js-select-type"); //document type subcategory

        $(".js-subheader-item").on('click', function () {
            //test if first step is completed 
            if (me.StepOne.enableNext == true || me.StepTwo.enableNext == true) {
                var index = $(".js-brochure-subheader").children().index($(this).parent());
                me.selectStep(index);
            } else {
                //display error message 
                $(".js-step-error").attr('visible', 'true');
            };
        });

        $(".js-document-type").on('click', function () {
            me.selectDocumentType($(".js-document-types").children().index($(this).parent().parent()));
        });

        $(".js-next-step").on('click', function () {
            if ((me.StepOne.enableNext == true && me.Step.currentStep == 0)) {
                var p = me.modal.find(".js-preloader");
                //show overlay
                p.addClass('active');
                //load Mustache layouts
                me.getLayouts(me.currentTemplateId);

                //load template with AJAX
                $.getScript("/includes/js/templates/" + me.currentTemplateId + '.js')
                    .done(function (data, textStatus, jqxhr) {
                        me.template = template;
                        //hide overlay
                        p.removeClass('active');
                        //go to the next step
                        me.triggerMenuClick(1);
                    })
                    .fail(function (jqxhr, settings, exception) {
                        p.removeClass('active');
                        Growl.error({ title: "Error", text: "Template is not available at this time" });
                    });
            }
            if ((me.StepTwo.enableNext == true && me.Step.currentStep == 1)) {
                me.triggerMenuClick(2);
            }
        });

        //select one document
        subtype.on('click', function (event) {
            me.currentTemplateId = event.currentTarget.id;

            /*  example id == 234   2-- represents the document type, in this case newsletter
            -34 represents the newsletter #34 */
            me.StepTwo.visited = false; //make sure listing data is loaded again if another document type is selected
            me.navigationCreated = false; //make sure option layouts are created again
            me.active(subtype, $(this));

            //reset pagination value
            me.paginationCurrentPage = '';
            me.lastKnownHeight = '';

            //enable next step    
            me.StepOne.enableNext = true;

            //save name for the next step
            me.StepOne.selectedDocumentType = $(this).attr('type');

            //for the case when you get back and select another document type
            if ($(".js-preview-area[active='true']").length > 0) {
                me.modifyTarget($(".js-preview-area"), "active", $(this).attr('type'));
            };

            //remove disabled from the next button
            $(".js-next-step").removeClass("disabled");

            //remove error message if the user does not close it
            $(".js-step-error").removeAttr('visible');
        });

        $(".js-close-error").on('click', function () {
            $(this).parent().removeAttr('visible');
        });

        $(".js-preview-print").on('click', function () {
            me.printableFlyer();
        });

        $(".js-download-pdf").on('click', function () {
            me.downloadPdf();
        });

        $(".js-share-pdf").on('click', function (e) {
            if (e.target !== this)
                return;
            me.sharePdf();
        });

        $(".js-email-pdf").on('click', function () {
            me.emailPdf();
        });
    };

    generateBrochure.modifyTarget = function (target, targetAttr, index) {
        target.removeAttr(targetAttr);
        $(target[index]).attr(targetAttr, true);
    };

    generateBrochure.modifySource = function (currentSource, source, sourceAttr) {
        source.removeAttr(sourceAttr);
        currentSource.attr(sourceAttr, true);
    };

    generateBrochure.changeStep = function () {
        var me = this;

        var step = $(".js-brochure-step");

        //initialize step 3
        if (me.Step.currentStep == 2) {
            this.initializeStepThree(me.StepOne.selectedDocumentType);
        };

        step.attr('active', 'false');
        $(step[me.Step.currentStep]).attr('active', 'true');

        if (me.Step.currentStep == 2) {
            me.calculateScale();
            this.wrap($(".js-main-table:visible")[0], false);
        };

        if (me.Step.currentStep == 1) {
            //initialize step 2
            this.initializeStepTwo();
        };

        if (me.Step.currentStep == 0) {
            me.StepTwo.enableNext = false;
        };
    };

    //calculate the scale of the main container
    //the width of the viewable area is 635px; in order to view all the template we need to downsize it
    generateBrochure.calculateScale = function () {
        var me = this,
            main = $(".js-main-table:visible"),
            multiple = $(".js-multiple-page:visible"),
            container = $(".js-main-container"),
            width = parseInt(container.attr("width")),
            newsletterWidth = (me.Step.currentStep == 1) ? 600 : 552; //this should not be hardcoded
        scale = (me.StepOne.selectedDocumentType == 2) ? 'scale(' + newsletterWidth / width + ')' : 'scale(' + me.modal.find(".js-size-wrapper:visible").width() / width + ')';

        main.css({ "webkitTransform": scale, "MozTransform": scale, "msTransform": scale, "OTransform": scale, "transform": scale });
    };

    generateBrochure.wrap = function (element, pagination) {
        //TODO:rdumitrescu improve this method
        //we may need to handle the case when no image is available
        var me = this;
        var imgs = $(element).find('img');
        var count = imgs.length;

        imgs.load(function () {
            count--;
            if (!count) {
                //wrap after images are loaded; for correct height measurements
                var rectangle = element.getBoundingClientRect();
                /* the element "js-size-wrapper" was created with the purpose of keeping 
                the scaled template center aligned and fit it in the main container */
                me.modal.find(".js-size-wrapper:visible").css({
                    "height": rectangle.height + 'px'
                });
                // for flyers with multiple pages
                if (!pagination) {
                    var page = $(".js-multiple-page:visible");
                    if (page[0] != undefined) {
                        var value = 0;
                        if (me.Step.currentStep == 2) {
                            page.each(function () {
                                value += this.getBoundingClientRect().height;
                            })
                        } else {
                            value = page[0].getBoundingClientRect().height;
                        };
                        me.modal.find(".js-size-wrapper:visible").css({
                            "height": value
                        });
                    }
                }
                if (me.lastKnownHeight != '' && me.Step.currentStep == 1) {
                    me.modal.find(".js-size-wrapper:visible").css({
                        "height": me.lastKnownHeight
                    });
                };
            }
        }).filter(function () { return this.complete; }).load();
    };

    generateBrochure.changeDocumentType = function () {
        var me = this;
        var view = $(".js-document-view");

        view.attr('active', 'false');
        $(view[me.StepOne.currentDocument]).attr('active', 'true');
    };

    generateBrochure.generateLayoutOptions = function () {
        var me = this;
        var layouts = me.template.layouts;
        var suboptions = $(".js-document-suboptions");
        var layoutsNumber;

        //this was created with the intention to remove the old functionality which became hard to mantain
        if (me.template.newtypemenu != undefined) var newMenu = me.template.newtypemenu;

        //make sure container is empty before adding new options
        suboptions.empty();

        //see if the current website is supposed to have a custom theme
        me.overrideTheme = ($.inArray(me.agentData.IdWebsite, me.themeIdOverride) != -1);

        if (newMenu) {
            var options = { sections: me.template.sections };
            if (me.overrideTheme) options.sections[5].subsections[0].layouts = false; //remove any option available for the themes section
            var html = Mustache.render($('#brochure-menu').html(), options);
        } else {
            var html = '', i, j;

            for (i = 0; i < layouts.length; i++) {
                html += '<ul class="document-suboption js-document-suboption"';
                html += (i == 0) ? ' active="true">' : '>';
                html += '<li class="title">Layouts:</li>';
                if (layouts[i].layouts != '') {
                    if (me.agentDataCustom.length < 2 && me.template.multipleagents == true && layouts[i].name == "agent") {
                        html += '<li style="text-transform:lowercase">not available</li>';
                    } else {
                        layoutsNumber = (me.overrideTheme && layouts[i].name == "theme") ? 1 : layouts[i].layouts.length;
                        for (j = 0; j < layoutsNumber; j++) {
                            var active = (j == 0) ? 'active="true"' : '';
                            if (me.overrideTheme && layouts[i].name == "theme") {
                                html += '<li style="text-transform:lowercase">not available</li>';
                            } else {
                                html += '<li><a class="js-activate-suboption" layout="' + j + '" element="' + layouts[i].name + '"' + active + '>' + layouts[i].layouts[j].name + '</a></li>';
                            }
                        };
                    }
                } else {
                    html += '<li style="text-transform:lowercase">not available</li>';
                };
                if (layouts[i].contentheader != '' && layouts[i].contentheader != undefined) {
                    html += '<li class="title">Content:</li>';
                    for (j = 0; j < layouts[i].contentheader.length; j++) {
                        var active = (j == 0) ? 'active="true"' : '';
                        html += '<li><a class="js-activate-suboption" layout="' + j + '" element="' + layouts[i].name + '"' + active + '>' + layouts[i].contentheader[j].name + '</a></li>';
                    };
                };
                html += (layouts[i].name == "agent" && layouts[i].content != undefined) ?
            '<li class="title">Content:</li>' +
            '<li><a class="js-agent-content" layout="0" active="true">' + layouts[i].content[0].name + '</a></li>' +
            '<li><a class="js-agent-content" layout="1">' + layouts[i].content[1].name + '</a></li>' : '';
                if (layouts[i].name == "agent" && me.agentDataCustom != '') {
                    html += '<li class="title">Source:</li>';
                    if (me.agentDataCustom.length > 1 && me.template.multipleagents == false) {
                        html += '<li><a class="js-agent-change" layout="0" active="true">Listing Agent 1</a></li>' +
                            '<li><a class="js-agent-change" layout="1">Listing Agent 2</a></li>' +
                            '<li><a class="js-agent-change" layout="2">Current Agent</a></li>';
                    } else {
                        html += '<li><a class="js-agent-change" layout="0" active="true">Listing Agent</a></li>' +
                            '<li><a class="js-agent-change" layout="1">Current Agent</a></li>';
                    }
                };
                html += '</ul>';
            };
        }
        suboptions.append(html);

        //TODO:rdumitrescu remove when this will be available for all types of documents 
        if (me.StepOne.currentDocument == 2 && me.agentDataCustom != '') {
            $(".hidden-option").show();
        }
    };

    generateBrochure.initializeStepTwo = function () {
        var me = this,
            suboption = $(".js-document-suboption");

        //remove additional html created for step 3
        $(".js-remove-main").remove();

        //remove previously navigation created for templates with multiple pages
        $(".js-arrow-navigation").remove();

        //enable next step
        setTimeout(function () {
            me.StepTwo.enableNext = true;
        }, 1000);

        if (!me.navigationCreated) {
            me.generateLayoutOptions();
            me.navigationCreated = true;
        };

        var el = me.menuOptions = $(".js-document-option:visible");
        //activate first visible options
        me.modifySource($(el[0]), el, "active");
        me.modifyTarget($(".js-document-suboption"), "active", 0);

        //bind to events
        el.on('click', function () {
            me.modifySource($(this), me.menuOptions, "active");
            me.modifyTarget($(".js-document-suboption"), "active", me.menuOptions.index($(this)));
        });

        //check agentname and currentuser name match //GaneshKumar
        generateBrochure.checkAgentData = function (multipleagents) {

            var me = this;
            var main = $(".js-main-table:visible");

            var len = (me.agentDataCustom).length;
            len = (len > 2) ? 2 : len;
            var _IsAgentExists = false, _agent_id = 0;


            //check agentname and currentuser name match
            //agentDataCustom > 0;
            for (var i = 0; i < len; i++) {
                //console.log( me.agentData.AgentName + "==" + me.agentDataCustom[i].AgentName );
                if (me.agentData.AgentName == me.agentDataCustom[i].AgentName) {
                    _IsAgentExists = true;
                    _agent_id = i;
                    //break;
                }
            }

            //console.log( "checkAgentData>>>" + len);
            if (len > 0) {

                if (len == 1) {
                    main.find(".js-right-agent").css("visibility", "hidden").addClass("js-hidden-empty");
                    $(".js-activate-suboption[element='agent']").parent().hide();
                    $($(".js-activate-suboption[element='agent']")[0]).parent().before('<li class="js-not-available" style="text-transform:lowercase">not available</li>');
                } /*else{
            $(".js-activate-suboption[element='agent']").parent().show();
            $(".js-not-available").remove();
        }*/

                if (multipleagents) { //multipleagent == true

                    for (var j = 0; j < len; j++) {

                        if (_IsAgentExists) { //is Agent exists

                            if (me.agentData.AgentName == me.agentDataCustom[j].AgentName)
                                me.generateAgentValue(main.find(".js-left-agent"), me.agentDataCustom[j]);
                            else
                                me.generateAgentValue(main.find(".js-right-agent"), me.agentDataCustom[j]);

                        } else {
                            //if Agent Not exists
                            if (j == 0)
                                me.generateAgentValue(main.find(".js-left-agent"), me.agentDataCustom[j]);
                            else
                                me.generateAgentValue(main.find(".js-right-agent"), me.agentDataCustom[j]);
                        }

                    }

                } else { //multipleagent == false

                    if (main.find(".js-left-agent"))
                        me.generateAgentValue(main.find(".js-left-agent"), me.agentDataCustom[_agent_id]);
                    else
                        me.generateAgentValue("undefined", me.agentDataCustom[_agent_id]);

                }
            } else {
                console.log("checkAgentData._IsAgentExists>>>n0");
                //agentDataCustom == 0;
                var agentData = (me.agentDataCustom != '') ? me.agentDataCustom : me.agentData;
                //me.addAgentData(agentData);
                main.find(".js-right-agent").css("visibility", "hidden").addClass("js-hidden-empty");
                $(".js-activate-suboption[element='agent']").parent().hide();
                $($(".js-activate-suboption[element='agent']")[0]).parent().before('<li class="js-not-available" style="text-transform:lowercase">not available</li>');


                if (multipleagents) { //multipleagent == true
                    if (main.find(".js-left-agent"))
                        me.generateAgentValue(main.find(".js-left-agent"), agentData);
                    else
                        me.generateAgentValue("undefined", agentData);
                } else {
                    me.addAgentData(agentData);
                }
            }

        };

        //change layout of each configurable option
        $(".js-activate-suboption").on('click', function () {
            var layout = $(this).attr('layout');
            var element = $(this).attr('element');
            var suboptionActive = $(".js-document-suboption[active='true']");
            me.modifySource($(this), suboptionActive.find($(".js-activate-suboption")), "active");

            //manage flyer and newsletter options
            //each section can use custom layouts defined in each template
            if (me.StepOne.selectedDocumentType == 0 || me.StepOne.selectedDocumentType == 2) {
                var documentType = me.StepOne.selectedDocumentType;
                switch (element) {
                    case "header": me.template.changeHeaderLayout != undefined ?
                        me.template.changeHeaderLayout(layout, documentType, me) : me.changeHeaderLayout(layout, documentType);
                        break;
                    case "image": me.template.changeImageLayout != undefined ?
                        me.template.changeImageLayout(layout, documentType, me) : me.changeImageLayout(layout, documentType);
                        break;
                    case "text": me.template.changeTextLayout != undefined ?
                        me.template.changeTextLayout(layout, documentType, me) : me.changeTextLayout(layout, documentType);
                        break;
                    case "agent": me.template.changeAgentLayout != undefined ?
                        me.template.changeAgentLayout(layout, documentType, me) : me.changeAgentLayout(layout, documentType);
                        break;
                    case "footer": me.template.changeFooterLayout != undefined ?
                        me.template.changeFooterLayout(layout, documentType, me) : me.changeFooterLayout(layout, documentType);
                        break;
                    case "theme": me.template.changeThemeLayout != undefined ?
                        me.template.changeThemeLayout(layout, me) : me.changeThemeLayout(layout, documentType);
                        break;
                    /* case "LastPageLayout": me.template.changeLastPageLayout != undefined ?
                    me.template.changeLastPageLayout(layout, me) : me.changeLastPageLayout(layout, documentType); 
                    break;*/ 
                }
            };

            //manage brochure options
            if (me.StepOne.selectedDocumentType == 1) {
                var el = $(".js-preview-area[active='true']");
                if (element == "image") el.attr('image', layout);
                if (element == "text") el.attr('text', layout);
                if (element == "agent") el.attr('agent', layout);
            };

            me.calculateScale();

            //wrap template
            me.wrap($(".js-main-table:visible")[0], false);
        });

        $(".js-agent-change").on('click', function () {

            //select the desired agent information 
            var n = $(".js-agent-change").length;
            var agentData;
            if (n == 2) {
                agentData = ($(this).attr("layout") == 0) ? me.agentDataCustom[0] : me.agentData;
            } else if (n == 3) {
                switch (parseInt($(this).attr("layout"))) {
                    case 0:
                        agentData = me.agentDataCustom[0];
                        break;
                    case 1:
                        agentData = me.agentDataCustom[1];
                        break;
                    case 2:
                        agentData = me.agentData;
                        break;
                }
            };

            //add agent information
            if (me.template.addAgentData != undefined && me.agentDataCustom[0] != '') {
                me.template.addAgentData(me, $(this).attr("layout"));
            } else {
                me.addAgentData(agentData);
            };

            me.modifySource($(this), $(".js-agent-change"), "active");
            $(".js-edit-text[data-type='agent']").append(me.editTextButton).on('click', function (event) {
                me.textEditor(event);
            });
        });




        generateBrochure.generateAgentValue = function (mainEl, data) {
            var me = this;
            console.log("generateAgentValue >>" + mainEl);
            mainEl = (mainEl == "undefined") ? $(".js-main-table:visible") : mainEl;

            el = mainEl.find($(".js-agent-photo"));
            (data.AgentPhoto != '') ? el.empty().attr("width", 90).html("<img width='80' src='" + me.generateImage(80, 102, data.AgentPhoto, null, true) + "'/>") : el.empty().attr("width", 0);
            el = mainEl.find(".photo");
            (data.AgentPhoto != '') ? el.empty().attr("width", 90).html("<img width='80' src='" + me.generateImage(80, 102, data.AgentPhoto, null, true) + "'/>") : el.empty().attr("width", 0);
            el = mainEl.find(".js-agent-name");
            (data.AgentName != '' && data.AgentName != null) ? el.text(data.AgentName) : el.empty();
            el = mainEl.find(".js-agent-email");
            (data.AgentEmail != '' && data.AgentEmail != null) ? el.text(data.AgentEmail) : el.empty();
            el = mainEl.find(".js-agent-phoneM");
            (data.AgentPhonePrimary != '' && data.AgentPhonePrimary != null) ? el.text(data.AgentPhonePrimary) : el.empty();
            el = mainEl.find(".js-agent-title");
            (data.AgentTitle != '' && data.AgentTitle != null) ? el.text(data.AgentTitle) : el.empty();
        };


        $(".js-agent-content").on('click', function () {
            var layout = $(this).attr("layout");
            var main = $(".js-main-table:visible");
            var title = main.find(".js-agent-title");
            var email = main.find(".js-agent-email");
            var phone = main.find(".js-agent-phoneM");

            switch (layout) {
                case "0":
                    title.hide().addClass("js-hidden-empty");
                    /* $(email[0]).insertBefore($(phone[0]));
                    if ($(phone[1]) != undefined && $(email[1]) != undefined) $(email[1]).insertBefore($(phone[1]));*/
                    break;
                case "1":
                    title.show().removeClass("js-hidden-empty");
                    /*$(phone[0]).insertBefore($(email[0]));
                    if ( $(phone[1]) != undefined && $(email[1]) != undefined) $(phone[1]).insertBefore($(email[1]));*/
                    break;
            };

            me.modifySource($(this), $(".js-agent-content"), "active");
        });

        me.imageID();

        //show the drop area for the selected document type
        switch (me.StepOne.selectedDocumentType) {
            case "0":
                me.modal.find('.js-preview-area[type="newsletter"]').removeAttr('active');
                me.modal.find('.js-preview-area[type="flyer"]').attr('active', true);
                break;
            case "2":
                me.modal.find('.js-preview-area[type="flyer"]').removeAttr('active');
                me.modal.find('.js-preview-area[type="newsletter"]').attr('active', true);
                break;
        }

        //add data to the template 
        if (!me.StepTwo.visited) {
            if (me.template.documenttype == "flyer" || me.template.documenttype == "newsletter") {
                //load html structure
                me.modal.find(".js-html-template").empty().append(me.template.html);
                var fonts = (me.template.fonts != undefined) ? me.template.fonts : '';
                me.modal.find(".js-main-table:visible").append('<style>' + fonts + '</style>');
            };

            //if the data needs to be handled in a different way call the addData method from the current template file
            var data = (me.agentDataCustom != '') ? me.agentDataCustom[0] : me.agentData;
            me.template.addData != undefined ? me.template.addData(me, data) : this.addData();
            me.StepTwo.visited = true;
        };

        //limit the size of the flyer
        if (me.StepOne.selectedDocumentType == "0") {
            var container = $(".js-main-container:visible");
            var textContainer = $(".js-agent");
            var flyerHeight = 1449; //for a height of 11.13 inch and page width of 8.63inch we have 1124 by 1449 px

            var newHeight = (container.height() > flyerHeight) ?
            textContainer.height() - (container.height() - flyerHeight) :
            textContainer.height() + (flyerHeight - container.height())
            textContainer.attr("height", newHeight);
        };

        me.bindEditButtonEvent();
        this.addEditTags();
        this.pageNavigation();
        me.calculateScale();

        //wrap template
        this.wrap($(".js-main-table:visible")[0], false);

        me.bindDropEvents();
        me.showRotateButton();

        //override default theme for certain website ids
        if (me.overrideTheme) me.useSpecificTheme(me.agentData.IdWebsite);
    };

    generateBrochure.bindEditButtonEvent = function () {
        var me = this;

        //add editing event
        $(".js-edit-text").on('click', function (event) {
            var id = $(this).parent().data('id');
            $(this).attr("type") == "custom" ? me.template.textEditor(event, me) : me.textEditor(event, null, id);
        });
    };

    generateBrochure.bindDropEvents = function () {
        var me = this;
        var dropzone = $(".js-drop-zone");

        dropzone.on('dragover', function (event) {
            event.preventDefault();
        });

        dropzone.on('dragenter', function (event) {
            event.preventDefault();
        });

        dropzone.on('drop', function (event) {
            event.preventDefault();
            me.drop(event);
        });

        $(".js-draggable").on('dragstart', function (event) {
            me.drag(event)
        });
    };

    generateBrochure.showRotateButton = function () {
        var me = this;
        var button = $(".js-rotate-image");
        var fp = $(".js-multiple-page[active='true'] .js-floor-plan");

        (fp.length > 0) ? button.show() : button.hide();
        button.off('click').on('click', function () {
            if (fp.find('img').length > 0) {
                me.rotation = (me.rotation == 0) ? 270 : me.rotation - 90;
                fp.attr('style', '-webkit-transform: rotate(' + me.rotation + 'deg); -moz-transform: rotate(' + me.rotation + 'deg); -ms-transform: rotate(' + me.rotation + 'deg); -o-transform: rotate(' + me.rotation + 'deg); transform: rotate(' + me.rotation + 'deg);');
            }
        });
    };

    generateBrochure.addEditTags = function (keep) {
        var me = this;
        var button = $(".js-button-edit");

        if (button.length == 0 && me.Step.currentStep == 1) {
            $(".js-edit-text:visible").append(this.editTextButton);
        } else {
            button.remove();
        };
    };

    generateBrochure.pageNavigation = function () {
        var me = this;
        var main = $(".js-main-table:visible");
        var multiple = main.find(".js-multiple-page");
        var target = $(".js-preview-area[active='true']");

        //number of pages
        var pageNumber = multiple.length;
        if (pageNumber > 0) {
            //current page
            var currentPage = (me.paginationCurrentPage != '') ? me.paginationCurrentPage : 1;

            //generate html
            var renderControls = function (currentPage) {
                var html = '<ul class="arrow-navigation js-arrow-navigation"><li><a class="js-nav left" name="previous"></a></li>';
                for (var i = 1; i <= pageNumber; i++) {
                    if (i != currentPage) {
                        html += '<li><a class="js-nav" name="select" href="#">' + i + '</a></li>';
                    } else {
                        html += '<li class="active">' + i + '</li>';
                    }
                };
                html += '<li><a class="js-nav right" name="next"></a></li></ul>';
                target.after(html);
                bindEvents();
                showCurrentSelection();
            };

            //select action for each action: next previous and select
            var bindEvents = function () {
                var target = $(".js-arrow-navigation");
                target.find('.js-nav').on('click', function (event) {
                    switch (event.currentTarget.name) {
                        case "previous":
                            if (currentPage != 1) {
                                currentPage = currentPage - 1;
                                target.remove();
                                renderControls(currentPage);
                            }
                            break;
                        case "next":
                            if (currentPage < pageNumber) {
                                currentPage = currentPage + 1;
                                target.remove();
                                renderControls(currentPage);
                            }
                            break;
                        case "select":
                            currentPage = parseInt($(this).html());
                            target.remove();
                            renderControls(currentPage);
                            break;
                    };

                    me.showRotateButton();
                    me.lastKnownHeight = multiple[currentPage - 1].getBoundingClientRect().height;

                    //change the wrap size
                    me.wrap(multiple[currentPage - 1], true);

                    // for further usage, when you go back from step 3 to step 2 we need to know where we left off
                    me.paginationCurrentPage = currentPage;
                });
            };

            //show selected page
            var showCurrentSelection = function () {
                multiple.attr('active', false);
                $(multiple[currentPage - 1]).attr('active', true);
            };

            renderControls(currentPage);
        }
    };

    generateBrochure.addData = function () {
        var me = this;
        var listingData = me.listingData;
        var agentData = (me.agentDataCustom != '') ? me.agentDataCustom[0] : me.agentData;
        var main = $(".js-main-table:visible");

        //add logos, agent details and listing details
        //CLM-1226 since we don't have any logo available for me.agentDataCustom we will use me.agentData logo as default
        me.companyLogo(me.agentData, ".js-header-logo", "white");
        me.companyLogo(me.agentData, ".js-second-logo", "black");

        me.addCustomDetails(listingData);

        //add property description
        var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, "");
        this.flyerContent.propertyDetail = data;

        var words = (me.template.layouts != undefined) ? me.template.layouts[2].layouts[0].wordsnumber : me.template.wordsnumber;
        //limit the description words number 
        if (me.StepOne.currentDocument == 0 && words != undefined) {
            main.find($(".js-property-description")).html('<div class="js-edit-text edit-text" data-type="text">' + me.limitWords(data, words) + '</div>');
        } else {
            main.find($(".js-property-description")).html(data);
        };

        /*if (me.template.addAgentData != undefined && me.agentDataCustom[0] != '') {
        me.template.addAgentData(me, 0);
        } else {
        me.addAgentData(agentData);
        };*/

        //compare and check the agent to make the logged user 
        me.checkAgentData(me.template.multipleagents);
    };

    generateBrochure.companyLogo = function (agentData, el, color, maxWidth, height) {
        //logo handling
        var me = this;
        var el = $(".js-main-table:visible").find($(el)).empty();
        var link = el;

        if (agentData.TemplateHeaderLogo != '' && agentData.TemplateHeaderLogo != null && el != undefined) {
            if (agentData.WebsiteURL != '') {
                el.append('<a href="' + 'http://' + agentData.WebsiteURL + '" target="_blank"></a>');
                link = el.find('a');
            };

            var url = (color == "black") ? agentData.TemplateHeaderLogo.replace(/bright/g, "dark") : agentData.TemplateHeaderLogo;

            //svg logo path
            var svgPath = url.substr(0, url.lastIndexOf(".")) + ".svg";
            //var link = el.find('a');

            //case: flyer
            if (me.StepOne.currentDocument == 0) {
                var h = "100px"
                link.empty().append('<img src="' + svgPath + '" height="' + h + '"/>');
                el.find('img').on("error", function () {
                    //load the png file if the svg file is not available
                    el.find('img').attr("src", url);
                });
                //we are trying to keep the logo at max-height at 100px and max-width at maxWidth parameter value
                if (maxWidth != undefined) {
                    el.find('img').load(function () {
                        if ($(this).width() > parseInt(maxWidth)) {
                            $(this).attr({
                                height: "auto",
                                width: maxWidth
                            })
                        }
                    });
                }
                //case: newsletters
            } else {
                //loading the original image
                link.empty().append('<img src="' + url + '" style="max-height:100px; max-width:' + el.width() + 'px"/>');
                //set height and width of the image
                el.find('img').load(function () {
                    $(this).attr({
                        height: $(this).height(),
                        width: $(this).width()
                    }).removeAttr("style");
                });
            }
            //if we have a specific logo height
            if (typeof height !== "undefined") el.find('img').removeAttr("width").attr("height", height);
        }
    };

    generateBrochure.addCustomDetails = function (listingData) {
        var main = $(".js-main-table:visible");

        main.find($(".js-property-details")).attr('href', listingData.SeoURL);
        main.find($(".js-header-address")).html(listingData.AddressDisplay);
        main.find($(".js-short-address")).html(listingData.Address);
        main.find($(".js-property-price")).html(listingData.Price);
        main.find($(".js-footer")).html(listingData.AdvertiserName);
    };

    generateBrochure.addAgentData = function (agentData) {
        var me = this;
        var main = $(".js-main-table:visible"), el;

        //add agent photo
        el = main.find($(".js-agent-photo"));
        el.empty();
        if (agentData.AgentPhoto != '') {
            var flyer = (me.StepOne.currentDocument == 0) ? true : false;
            el.html('<img width="80" height="102" src="' + me.generateImage(80, 102, agentData.AgentPhoto, flyer) + '" source="' + agentData.AgentPhoto + '"/>');
            el.show();
        } else {
            el.hide();
        };

        //add agent name
        el = main.find($(".js-agent-name"));
        el.empty();
        if (agentData.AgentName != '' && el != undefined && agentData.AgentName != null) {
            var url = (agentData.AgentUrl != '') ? agentData.AgentUrl : '#';
            el.append(agentData.AgentName);
            el.attr("href", url);
        };

        el = main.find(".js-agent-title");
        (agentData.AgentTitle != '' && agentData.AgentTitle != null) ? el.text(agentData.AgentTitle) : el.empty();

        el = main.find($(".js-agent-email"));
        el.empty();
        if (agentData.AgentEmail != '' && el != undefined && agentData.AgentEmail != null) {
            el.append(agentData.AgentEmail);
        };

        el = main.find($(".js-agent-phoneM"));
        el.empty();
        if (agentData.AgentPhonePrimary != '' && el != undefined && agentData.AgentPhonePrimary != null) {
            el.append('M:' + agentData.AgentPhonePrimary);
        };

        el = main.find($(".js-agent-phone"));
        el.empty();
        if (agentData.AgentPhonePrimary != '' && el != undefined && agentData.AgentPhonePrimary != null) {
            el.append(agentData.AgentPhonePrimary);
        };
    };

    generateBrochure.textEditor = function (e, undefined, id) {
        var me = this,
            el = $(e.currentTarget),
            p = el.parent();

        var newEdit = (p.hasClass("js-new-edit")) ? true : false;
        var object;

        var reg1 = /<\/?[^>]+(>|$)/g, // used to remove all html tags the first time text is processed
            reg2 = /<br\s*[\/]?>/gi,  // used to replace br tags with line brakes each time the text is edited for the 2nd time ++
            reg3 = /\r\n|\r|\n/g;     // used to replace line brakes with br tags when the text is added back the html template

        if (newEdit) {
            //this should be used instead of the old functionality
            var object = ($.grep(me.textEditorStorage, function (e) { return e.id == p.data('id') }))[0];
            //in the case when we don't have any content stored (because the content comes from the html template) we store the element html 
            if (object.text == '') {
                object.text = el.find(".js-text-placeholder").html();
            };
            content = object.text.replace(reg2, "\n");
        } else {
            me.flyerContent.propertyDetail = me.flyerContent.multipleEdits != '' ? me.flyerContent.multipleEdits[id].data : me.flyerContent.propertyDetail;

            var agentDetail = me.flyerContent.agentDetail != '' ?
                    me.flyerContent.agentDetail.replace(reg2, "\n") :
                    this.agentData.AgentProfile.replace(reg1, ""),

                propertyDetail = me.flyerContent.propertyDetail != '' ?
                    me.flyerContent.propertyDetail.replace(reg2, "\n") :
                    this.listingData.CommentsLong.replace(reg1, ""),

                content = (el.attr("data-type") == "agent") ? agentDetail : propertyDetail;
        };

        var html = '' +
            '<div class="js-edit-box edit-box">' + '<textarea class="js-editing-textarea textarea">' + content + '</textarea>' +
                '<div class="wrap-btn">' +
                    '<button type="button" class="js-cancel-editing btn btn-default">Cancel</button>' +
                    '<button type="button" class="js-done-editing btn btn-blue">Save</button>' +
                '</div>' +
            '</div>';

        //avoid having multiple boxes opened
        if (typeof me.modal.find(".js-edit-box") != undefined) {
            me.modal.find(".js-edit-box").remove();
        };

        //generate box content
        me.modal.find(".js-preview-area:visible").append(html);

        //button events
        me.modal.find('.js-cancel-editing').on('click', function () {
            $(".js-edit-box").remove();
        });

        me.modal.find('.js-done-editing').on('click', function () {
            var type = el.attr("data-type");

            if (newEdit) {
                var content = me.modal.find('.js-editing-textarea').val().replace(reg3, "<br/>");
                var html = (object.words != '') ?
                    me.limitWords(content, object.words - (me.occurrences(content, '<br/>', false) * object.wordsPerLine)) + me.editTextButton :
                    content + me.editTextButton;
                //ex: object = {id: 0, text: string, words: integer}
                object.text = content; //we store this to continue editing from where we left
                el.empty().html(html);
            } else {
                var obj = me.template.layouts.filter(function (obj) {
                    return obj.name == type;
                });
                if (me.template.wordsnumber !== false) //wordsnumber is set to false when we don't want to limit the words number
                    var wordNumber = (me.template.wordsnumber !== undefined) ? me.template.wordsnumber : obj[0].layouts[me.template.templayouts[type]].wordsnumber;

                //add br tags to the html 
                var content = $('.js-editing-textarea').val().replace(reg3, "<br/>");
                (type == "agent") ?
                    me.flyerContent.agentDetail = content :
                    me.flyerContent.propertyDetail = content;
                me.flyerContent.multipleEdits != '' ? me.flyerContent.multipleEdits[id].data = content : '';

                //TODO:rdumitrescu redo this section
                if (me.template.wordsnumber !== false) {
                    el.empty().html(me.limitWords(content, wordNumber - (me.occurrences(content, '<br/>', false) * 6)) + me.editTextButton);
                } else {
                    el.empty().html(content);
                }
            };
            $(".js-edit-box").remove();
        });
    };

    generateBrochure.occurrences = function (string, subString, allowOverlapping) {
        string += ""; subString += "";

        if (subString.length <= 0) return string.length + 1;

        var n = 0, pos = 0;
        var step = (allowOverlapping) ? (1) : (subString.length);

        while (true) {
            pos = string.indexOf(subString, pos);
            if (pos >= 0) { n++; pos += step; } else break;
        };

        return (n);
    };

    //avoid text overlapping on layout change
    generateBrochure.informer = function (type, layout) {
        var me = this;

        //add data e.g. current selected layouts to a temporary object
        me.template.templayouts[type] = layout;

        //based on the layout change make sure the text doesn't go out of bounds
        var content = (type == "agent") ? me.flyerContent.agentDetail : me.flyerContent.propertyDetail;
        var obj = me.template.layouts.filter(function (obj) {
            return obj.name == type;
        });
        $('.js-edit-text[data-type=' + type + ']').html(me.limitWords(content, obj[0].layouts[layout].wordsnumber - (me.occurrences(content, '<br/>', false) * 6)) + me.editTextButton);
    };

    generateBrochure.limitWords = function (textToLimit, wordLimit) {
        var finalText = "";
        var text2 = textToLimit.replace(/\s+/g, ' ');
        var text3 = text2.split(' ');
        var numberOfWords = text3.length;
        var i = 0;

        if (numberOfWords > wordLimit) {
            for (i = 0; i < wordLimit; i++)
                finalText = finalText + " " + text3[i] + " ";
            return finalText + "...";
        } else
            return textToLimit;
    };

    //TODO: rdumitrescu me.template.pdfsettings (conversion api call)

    ///TODO: IRINA - create function to read content and title as use the same code in 4 functions...
    generateBrochure.emailPdf = function () {
        var title = getListingTitle();
        var content = getBrochureContent();


        api.emailPdfBrochure({ "content": encodeURIComponent(content),
            title: title.join("-"),
            pdfsettings: JSON.stringify(generateBrochure.template.pdfsettings), //!IMPORTANT stringify
            subject: "Email Pdf Brochure",
            to: "irina.khubelashvili@gmail.com",
            body: "Email pdf ...",
            cc: "ikhubelashvili@gmail.com"
        }, $(".js-email-pdf > span"), $("<span/>").append("<i class='icon-spinner icon-spin'></i>"), function (response) {
            if (response.Status) {
            } else {
                //TODO for Radu: Add exclamation mark to the right of the bottom panel and display the error message.

            }
        });
    };

    generateBrochure.sharePdf = function () {
        var title = getListingTitle();
        var content = getBrochureContent();

        api.sharePdfBrochure({ "content": encodeURIComponent(content),
            title: title.join("-"),
            pdfsettings: JSON.stringify(generateBrochure.template.pdfsettings) //!IMPORTANT stringify
        }, $(".js-share-pdf > span"), $("<span/>").append("<i class='icon-spinner icon-spin'></i>"), function (response) {
            if (response.Status) {

                //TODO: BRIAN QUESTION - the link once clicked opens quickly the tab window then downloads the pdf and automatically closes the tab...
                //$(".js-share-pdf > span").html("<a href=" + response.Data + " target='_blank'><i class='icon-share-alt'></i></a>");

            } else {
                //TODO for Radu: Add exclamation mark to the right of the bottom panel and display the error message.

            }
        });
    };

    generateBrochure.downloadPdf = function () {
        var title = getListingTitle();
        var content = getBrochureContent();

        api.processPdfBrochure({ "content": encodeURIComponent(content),
            title: title.join("-"),
            pdfsettings: JSON.stringify(generateBrochure.template.pdfsettings) //!IMPORTANT stringify
        }, $(".js-download-pdf > span"), $("<span/>").append("<i class='icon-spinner icon-spin'></i>"), function (response) {

            if (response.Status) {
                api.getUtilityServiceContext({}, function (data) {
                    $("<iframe/>").attr({
                        src: data.ServiceUrl + "/pdf/" + response.Data,
                        style: "visibility:hidden;display:none"
                    }).appendTo('body');
                });
            } else {
                //TODO for Radu: Add exclamation mark to the right of the bottom panel and display the error message.
            }
        });
    };

    generateBrochure.printableFlyer = function () {
        var content = getBrochureContent();
        var printShowingWindow = window.open("", 'printFlyer', "width=800, height=500, scrollbars=yes");
        printShowingWindow.document.write(content);
    };

    generateBrochure.changeHeaderLayout = function (layout, documentType) {
        if (documentType == 0) {
            //flyer
            var text = $(".js-header-address:visible"),
                logo = $(".js-header-logo:visible");

            switch (layout) {
                case "0":
                    logo.before(text).attr("align", "right");
                    text.attr("align", "left");
                    break;
                case "1":
                    text.before(logo).attr("align", "right");
                    logo.attr("align", "left");
                    break;
            }
        } else {
            //newsletter   
            var title = $(".js-header-title:visible"),
                logo = $(".js-header-logo:visible");

            switch (layout) {
                case "0":
                    title.before(logo);
                    break;
                case "1":
                    logo.before(title);
                    break;
            }
        }
    };

    generateBrochure.changeImageLayout = function (layout, documentType) {
        var source = $(".js-main-container:visible");
        if (documentType == 0) {
            var smallImage = source.find($(".js-small-image"));
            var mainContainerWidth = source.width();
            var imageSize;

            switch (layout) {
                case "0":
                    smallImage.last().show();
                    smallImage.attr("width", "33.3%");
                    $(smallImage[1]).css("padding", "4px 2px 0 2px");
                    imageSize = (mainContainerWidth - 8) / 3; // 8px total padding of the 3 small images
                    smallImage.find("img").css("max-width", imageSize);
                    break;
                case "1":
                    smallImage.attr("width", "50%");
                    smallImage.last().hide();
                    $(smallImage[1]).css("padding", "4px 0 0 2px");
                    imageSize = (mainContainerWidth - 4) / 2; // 4px total padding of the 2 small images
                    smallImage.find("img").css("max-width", imageSize);
                    break;
            }
        }
    };

    generateBrochure.changeTextLayout = function (layout, documentType) {
        //flyer
        if (documentType == 0) {
            var text = $(".js-text");
            var type = "text";

            switch (layout) {
                case "0":
                    text.attr("width", "100%");
                    this.informer(type, layout);
                    break;
                case "1":
                    text.attr("width", "70%");
                    this.informer(type, layout);
                    break;
            };
        } else {
            //newsletter 
            var image = $(".js-small-image:visible"),
                text = $(".js-text-content:visible");

            switch (layout) {
                case "0":
                    text.before(image);
                    break;
                case "1":
                    image.before(text);
                    break;
            }
        }
    };

    generateBrochure.changeAgentLayout = function (layout, documentType) {
        //flyer
        if (documentType == 0) {
            var agent = $(".js-agent-layout");
            var type = "agent";

            switch (layout) {
                case "0":
                    agent.attr("width", "100%");
                    this.informer(type, layout);
                    break;
                case "1":
                    agent.attr("width", "70%");
                    this.informer(type, layout);
                    break;
            };
        } else {
            var text = $(".js-agent-details:visible"),
                photo = $(".js-agent-photo:visible");

            switch (layout) {
                case "0":
                    photo.before(text);
                    break;
                case "1":
                    text.before(photo);
                    break;
            }
        }
    };

    generateBrochure.changeFooterLayout = function (layout, documentType) {
        var footer = $(".js-footer:visible");

        switch (layout) {
            case "0":
                footer.css("text-align", "center");
                break;
            case "1":
                footer.css("text-align", "left");
                break;
        }
    };

    generateBrochure.changeThemeLayout = function (layout, documentType) {
        var main = $(".js-main-table:visible");
        var backgroundModifier = main.find(".js-theme-modifier[modifier-type='background']"),
            textModifier = main.find(".js-theme-modifier[modifier-type='text']"),
            borderModifier = main.find(".js-theme-modifier[modifier-type='border']"),
            blue = '#002B5E',
            burgundy = '#791029',
            wineberry = '#4F1E42';

        switch (layout) {
            //marine blue 
            case "0":
                backgroundModifier.attr("bgcolor", blue).css("background-color", blue);
                textModifier.css("color", blue);
                borderModifier.css("border-color", blue);
                break;
            //burgundy 
            case "1":
                backgroundModifier.attr("bgcolor", burgundy).css("background-color", burgundy);
                textModifier.css("color", burgundy);
                borderModifier.css("border-color", burgundy);
                break;
            //wine berry 
            case "2":
                backgroundModifier.attr("bgcolor", wineberry).css("background-color", wineberry);
                textModifier.css("color", wineberry);
                borderModifier.css("border-color", wineberry);
                break;
        }
    };

    generateBrochure.useSpecificTheme = function (websiteId) {
        //this method was created with the purpose of keeping a specific color for certain id websites (agentData.IdWebsite)
        var main = $(".js-main-table:visible"), color,
            backgroundModifier = main.find(".js-theme-modifier[modifier-type='background']"),
            textModifier = main.find(".js-theme-modifier[modifier-type='text']"),
            borderModifier = main.find(".js-theme-modifier[modifier-type='border']");

        var changeColor = function () {
            backgroundModifier.attr("bgcolor", color).css("background-color", color);
            textModifier.css("color", color);
            borderModifier.css("border-color", color);
        };

        switch (websiteId) {
            //DBSIRBlue 
            case 288:
                color = '#002349';
                changeColor();
                break;
            //BHHS
            case 514:
            case 530:
                color = '#4F1E42';
                changeColor();
                break;
            case 525:
                color = '#FFFFFF';
                changeColor();
                break;
            case 170:
                color = '#6A747C';
                changeColor();
                break;
        };
    };

    generateBrochure.initializeStepThree = function (documentType) {
        var htmlSource = $($(".js-preview-area")[documentType]);
        var target = $(".js-preview-three");
        var source = '<div class="js-size-wrapper js-remove-main size-wrapper">' + $(".js-main-table:visible").parent().clone().html() + '</div>';

        /* if document type is 1 we need to extract the html data from both interior
        and exterior because we have a brochure document type*/
        switch (documentType) {
            case "0":
                target.append(source);
                target.attr("document-type", "flyer");
                break;
            case "2":
                target.append(source);
                target.attr("document-type", "newsletter");
                break;
        };
        this.removeHidden();
        this.templateEmailSettings();
        this.template.generateTemplateContent != undefined ? this.template.generateTemplateContent(this) : this.generateTemplateContent();
        this.addEditTags();
        this.rotatePage();
        //this.addKerning(target);
    };

    generateBrochure.rotatePage = function () {
        var me = this;
        var el = me.modal.find('.js-preview-three .js-rotate-page');

        if (el.length > 0) {
            el.attr('style', '-webkit-transform: rotate(180deg); -moz-transform: rotate(180deg); -ms-transform: rotate(180deg); -o-transform: rotate(180deg); transform: rotate(180deg);');
        }
    };

    generateBrochure.resizeAgentImage = function () {
        var me = this;
        //we need to resize flyer agent photo when users choose to save as template
        if (me.StepOne.currentDocument == 0) {
            var main = $(".js-final-template");

            var el = main.find(".js-agent-photo img");
            var url = 'http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&W=' + el.width() + '&H=' + el.height() + '&ImageUrl=' + el.attr("source") + '&BestFit=true';
            el.attr("src", url);
        }
    };

    generateBrochure.removeHidden = function () {
        var removable = $(".js-hidden-empty");
        removable.remove();
    };

    generateBrochure.templateEmailSettings = function () {
        var templateEmailSettings = $("#templateEmailSettings");
        var parts = getListingTitle();
        var name = "Listing Template";
        if (parts.length > 0) {
            name += " [" + getListingTitle(" ").join(", ") + "] ";
        }
        name += " - " + getTodayDate();

        templateEmailSettings.find("[name='Name']").val(name);
        templateEmailSettings.find("[name='Subject']").val(getListingTitle(" ").join(", "));
    };

    generateBrochure.generateTemplateContent = function () {
        var me = this;
        var mainTable = $(".js-main-table:visible");
        var flyer = false; //this is false because we don't use the flyer size since this is converted to an email template

        mainTable.find($(".js-small-image:hidden")).remove();
        mainTable.after('<div class="js-final-template js-remove-main final-template">' + mainTable.parent().clone().html() + '</div>');
        var source = $(".js-final-template");
        //custom image handling for image flyer
        if (source.find($(".js-agent-photo")).html() == '') {
            source.find($(".js-agent-photo")).remove();
        };

        if (me.StepOne.selectedDocumentType == "0") {
            //default width for email template is 640
            var mainImageWidth = 640,
                mainImageHeight = 400,
                smallImageHeight = 160,
                smallImageWidth = 0,
                logoMaxWidth = 310;

            source.find($(".js-main-container")).attr("width", mainImageWidth);
            source.find($(".js-big-image img")).attr({
                "src": this.generateImage(mainImageWidth, mainImageHeight, source.find($(".js-big-image img")).attr("originalImage"), flyer),
                "width": mainImageWidth,
                "height": mainImageHeight
            });
            source.find($(".js-big-image")).attr("height", mainImageHeight);

            //change svg to png, compatibility reasons
            var el = source.find($(".js-header-logo img"));
            if (el.attr("src")) {
                el.attr("src", el.attr("src").substr(0, el.attr("src").lastIndexOf(".")) + ".png");
            }
            //process logo
            if (el.width() > logoMaxWidth) {
                var newHeight = (el.height() / el.width()) * logoMaxWidth;
                el.attr("height", Math.floor(newHeight));
            };

            source.find($(".js-small-image > table")).attr("height", smallImageHeight);
            if (source.find($(".js-small-image:visible")).length == 3) {
                //number of small images is 3
                smallImageWidth = Math.floor((mainImageWidth - 8) / 3);
            } else {
                //number of small images is 2
                smallImageWidth = Math.floor((mainImageWidth - 4) / 2);
            };

            source.find($(".js-small-image img")).each(function () {
                var url = me.generateImage(smallImageWidth, smallImageHeight, source.find($(this)).attr("originalImage"), flyer);
                source.find($(this)).attr({
                    "src": url,
                    "width": smallImageWidth,
                    "height": smallImageHeight
                });
            });
        };

        me.resizeAgentImage();

        //TODO:rdumitrescu strip comments and hidden html elements
        me.templateContent = source.html();

    };

    /*generateBrochure.addKerning = function (target) {
    var multiple = target.find($(".js-multiple-page"));
    if (multiple != undefined) {
    multiple.last().before('<p class="js-extra-height" style="height:17px; margin:0; padding:0;"></p>');
    }
    };*/

    generateBrochure.generateImage = function (width, height, src, flyer, persist) {
        //flyer needs to have bigger images (2 x original size)
        if (flyer) {
            width += width;
            height += height;
        };

        var url = 'http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&W=' + width + '&H=' + height + '&ImageUrl=' + src + '&BestFit=true';

        if (persist)
            url = 'http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&W=' + width + '&H=' + height + '&ImageUrl=' + src + '&Option=P';

        return url;
    };

    generateBrochure.active = function (elements, currentElement, target) {
        var index = elements.parent().parent().children().index($(currentElement).parent());
        var active = 'active';

        elements.removeAttr(active);

        if (typeof currentElement != undefined) {
            currentElement.attr(active, true);
        };

        if (target != undefined) {
            target.removeAttr(active);
            $(target[index]).attr(active, true);
        }
    };

    generateBrochure.drag = function (event) {
        var me = this;
        me.imgTemp = $(event.currentTarget).attr('originalImage');
    };

    generateBrochure.drop = function (event) {
        var me = this;
        var target = event.currentTarget;
        var flyer = (me.StepOne.currentDocument == 0) ? true : false;

        //avoiding appending inside another image
        if (target.tagName === "IMG") {
            target = $(target).parent();
        };

        //empty placeholder before adding new image
        $(target).empty();

        //generate new image
        var width = $(target).width();
        var height = $(target).height();

        var url = me.generateImage(width, height, me.imgTemp, flyer);
        if (me.template.imageasbackground == true) {
            $(target).append('<div originalImage="' + me.imgTemp + '" style="height: ' + height + 'px; width:' + width + 'px; overflow:hidden; background-size: contain; background-size: ' + width + 'px ' + height + 'px; background-repeat: no-repeat; background-image: url(&#39;' + url + '&#39;);"></div>');
        } else {

            if (me.currentTemplateId == "219") {
                url = 'http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&W=' + width + '&H=' + height + '&ImageUrl=' + me.imgTemp + '&BestFit=true';
            }


            $(target).attr('bgcolor', 'transparent').append('<img class="js-dropped-image" width="' + width + '" height="' + height + '" originalImage="' + me.imgTemp + '" src="' + url + '"></img>');
        }
    };

    generateBrochure.imageID = function () {
        var i = 0, id = 'js-draggable-';
        $(".js-draggable").each(function () {
            $(this).attr({
                "id": id + i
            });
            i++;
        });
    };

    generateBrochure.buttonSelection = function () {
        var me = this;
        var el = $(".js-brochure-footer");

        el.attr("step", me.Step.currentStep);
        el.attr("document-type", me.StepOne.selectedDocumentType);
    };
    //helper functions
    function getBrochureContent() {
        var me = this;
        var content = '';
        var html = $(".js-main-table:visible").html();
        var fonts = (me.template.fonts != undefined) ? me.template.fonts : '';
        content = '' +
        '<html>' +
            '<head>' +
                '<link href="http://fonts.googleapis.com/css?family=Open+Sans:400italic,700italic,400,700" rel="stylesheet" type="text/css">' +
                '<style type="text/css">' +
                    'table {font-family: "Open Sans", Helvetica, Garamond, sans-serif}' +
                    'body {margin:0px; padding: 0px;}' + fonts +
                '</style>' +
            '</head>' +
            '<body>' + html + '</body>' +
        '</html>';
        return content;
    }

    function getListingTitle(delimiter) {
        delimiter = delimiter || "-";
        var title = [];
        var listingData = generateBrochure.listingData;
        title.push(listingData["AddressDisplay"] ? listingData["AddressFormatted"].replace(/\s+/g, delimiter) : "");
        title.push(listingData["AddrCity"] ? listingData["AddrCity"].replace(/\s+/g, delimiter) : "");
        title.push(listingData["AddrStateAbbr"] ? listingData["AddrStateAbbr"] : "");
        title.push(listingData["AddrZip"] ? listingData["AddrZip"] : "");

        return title;
    }

    generateBrochure.getLayouts = function (id) {
        var me = this;

        //this is available for template 013 for now but it can be used for other templates as well
        //refactor in order to avoid specifying template name
        if (id == "013" || id == "012" || id == "014" || id == "016" || id == "219" || id == "213") {
            var template;
            $.ajax({
                url: "/includes/js/templates/components/" + id + ".txt?v=2.0.1",
                dataType: "text",
                async: false,
                success: function (data) {
                    template = data;
                },
                error: function () {
                    Growl.error({ title: "Error", text: "Layouts are not available at this time" });
                }
            });

            //remove previous added sections - this is used for the case when the user goes back and choses another layout
            me.modal.find(".js-template-remove").remove();
            //add new sections
            me.modal.find(".js-brochure-step[active='true']").append(Mustache.render(template));
        }
    };
    generateBrochure.renderSection = function (el, id, options, type) {
        var me = this;
        el.replaceWith(Mustache.render($(id).html(), options));

        switch (type) {
            case "image":
                me.bindDropEvents();
                break;
            case "text":
                me.bindEditButtonEvent();
                me.updateEditorParameters(options);
                break;
            case "agent":
                break;
        }
    };
    generateBrochure.storeImages = function () {
        var me = this;
        var x = [], i = 0, j;
        var multiple = (me.modal.find(".js-multiple-page[active='true']:visible").length > 0) ? me.modal.find(".js-multiple-page[active='true']:visible") : false;
        var b = (multiple) ? multiple.find(".js-big-image") : me.modal.find(".js-big-image:visible");
        var s = (multiple) ? multiple.find(".js-small-image") : me.modal.find(".js-small-image:visible");
        var type = (me.template.imageasbackground) ? 'div' : 'img';

        if (b.length > 0) {
            (b.find(type).attr('originalimage') != undefined) ?
                x[i] = b.find(type).attr('originalimage') :
                x[i] = '';
            s.each(function () {
                i += 1;
                ($(this).find(type).attr('originalimage') != undefined) ?
                    x[i] = $(this).find(type).attr('originalimage') :
                    x[i] = '';
            })
        } else {
            s.each(function () {
                ($(this).find(type).attr('originalimage') != undefined) ?
                    x[i] = $(this).find(type).attr('originalimage') :
                    x[i] = '';
                i += 1;
            })
        };
        //fill the gaps: this is used when you come from a layout with less images and we use the previous added images
        if (me.cachedImages.length > x.length) {
            var n = me.cachedImages.length - x.length;
            var xl = x.length;
            for (j = 0; j < n; j++) {
                x[xl + j] = me.cachedImages[xl + j];
            }
        };
        me.cachedImages = x;
    };

    generateBrochure.renderImage = function (size) {
        var me = this, i, j, h, w, x = [];

        for (i = 0; i < me.cachedImages.length; i++) {
            if (me.cachedImages[i] != '') {
                if (i == 0) {
                    //we test to see if we have a height defined for a big image; based on that we can see if the first image is big or not
                    if (size[0] != '') {
                        h = size[0]; w = size[1];
                    } else {
                        h = size[2]; w = size[3];
                    };
                    x[0] = me.generateImage(w, h, me.cachedImages[0], true);
                } else {
                    h = size[2]; w = size[3];
                    x[i] = me.generateImage(w, h, me.cachedImages[i], true);
                }
            }
        };
        return x;
    };

    //similar to textEditor method; textEditor should be removed and we should use this method instead
    //TODO:rdumitrescu remove textEditor method and use this instead
    generateBrochure.newTextEditor = function (lD, el) {
        var me = this, d, w, wpl;
        //use textEditorStorage to store text array; structure [{id: 0, text: string, words: integer},{...}]
        me.textEditorStorage = [];

        var h = function (data) {
            return '<div class="js-edit-text edit-text" data-type="text" style="overflow: hidden; text-overflow: ellipsis;">' + data + '</div>';
        };

        el.each(function (index) {
            var t = $(this);
            switch (t.attr('type')) {
                case "property-description":
                    d = lD;
                    w = (t.attr('words')) ? parseInt(t.attr('words')) : '';
                    wpl = (t.attr('wpl')) ? parseInt(t.attr('wpl')) : ''; //words per line - we need to know ~ how many words to remove in case of a br tag
                    t.html(h(me.limitWords(lD, w)));
                    break;
                case "other":
                    d = t.text();
                    w = (t.attr('words')) ? parseInt(t.attr('words')) : '';
                    wpl = (t.attr('wpl')) ? parseInt(t.attr('wpl')) : '';
                    t.html(h(me.limitWords(d, w)));
                    break;
                default:
                    d = t.text();
                    w = '';
                    t.html(h(d));

            }
            //if the text does not have words number we suppose it has one row and ellipsis
            d.replace(/<\/?[^>]+(>|$)/g, ""); // used to remove all html tags the first time text is processed
            me.textEditorStorage[index] = { id: t.data('id'), text: d, words: w, wordsPerLine: wpl }
        });
    };

    generateBrochure.getEditorText = function (options) {
        var me = this;

        var object = ($.grep(me.textEditorStorage, function (e) { return e.id == options.id }))[0];
        var text = (object != undefined) ? me.limitWords(object.text, options.words) : '';

        return text;
    };

    generateBrochure.updateEditorParameters = function (options) {
        var me = this;
        var object;

        //if we have new edit areas we need to add them to the textEditorStorage
        var update = function (o) {
            var obj = ($.grep(me.textEditorStorage, function (e) { return e.id == o.id }))[0];
            //this means the object doesn't exist and we need to add a new one to the textEditorStorage
            if (obj == undefined) {
                me.textEditorStorage[me.textEditorStorage.length] = o;
            } else {
                obj.words = o.words;
                obj.wordsPerLine = obj.wordsPerLine;
            }
        };

        if (options.section != undefined) {
            update(options.section);
        } else {
            update(options.section1);
            update(options.section2);
        }
    };

    //these two methods were created with the purpose to preserve data (for example property description and agent layout) when changing image layout
    generateBrochure.storeSectionToKeep = function () {
        var me = this;
        var x = [], i = 0;

        var section = me.modal.find(".js-keep-section:visible")
        section.each(function () {
            x[i] = { id: $(this).data('id'), html: this.outerHTML };
            i += 1;
        });

        me.keptSections = x;
    };

    generateBrochure.addSectionToKeep = function () {
        var me = this;
        var i;
        for (i = 0; i < me.keptSections.length; i++) {
            me.modal.find(".js-keep-section:visible[data-id=" + i + "]").replaceWith(me.keptSections[i].html);
        };
        me.bindEditButtonEvent();
    };

    return generateBrochure;
});
