//flyer documents should have the resolution of 130.2 Pixels/In
define(["uimanager", "api", "config", "mustache", "fontSpy", "ellipsis"], function (UIManager, api, config, Mustache) {
    var generateBrochure = {
        enablePropertyMarketingGifGenerator: config.enablePropertyMarketingGifGenerator
    };

    generateBrochure.documentTypes = [{ Title: "Print Marketing", Subtitle: "Property Flyer, Brochure, Postcards" },
                                      { Title: "Email Marketing", Subtitle: "Property Campaign, HTML Newsletter"}];

    //modal parameters
    var settings = '';
    var modalDefaults = '';

    var modalCallback = function (formData, modalComplete) {
        //TODO add IsShared: $('.isShared').prop('checked') ? "Y" : "N" },
        var me = this;
        var params = $.extend({
            "Body": generateBrochure.templateContent,
            IsShared: "N",
            useTemplateStudio: 'N',
            IdEmailTemplateType: 25,
            "IdListing": generateBrochure.listingData["IdListing"]
        }, formData);
        
        api.addTemplate(params, function (result) {
            modalComplete(result);
            var navigateParams = {
                id: result.Data.IdEmailTemplate,
                referer: "templatemanager/listing_marketing"
            };
           
            if (result.Status) {
                if (formData["submittype"]) {
                    navigateParams = $.extend(navigateParams, { action: formData["submittype"] });
                    setTimeout(function () {
                        UIManager.navigateTo("TemplateDetail", navigateParams);
                    }, 500);
                } else {                   
                    $('button.close').trigger('click');
                    //update listing documents table
                    var oTable = $(".js-listing-documents table").DataTable();
                    oTable.ajax.reload();                   
                }                
            } 
        });
    };

    generateBrochure.render = function (title, listingData, agentData, agentDataCustom, edit) {
        var me = this;

        me.loadDefaultValues();
        me.listingData = listingData;
        me.agentData = agentData;
        me.agentDataCustom = agentDataCustom;
        me.moveFirst(me.agentData, me.agentDataCustom);
        me.newAgentData = $.merge([me.agentData], me.agentDataCustom); //we merge the whole agent data inside an array [current logged in agent, listing agent 1, listing agent 2...]
        me.propertyDescription = me.listingData.CommentsLong.replace(me.regex.htmlTagRemove, "");

        me.edit = (edit != undefined) ? true : false; //true when editing a document created with generate brochure
        me.editData = edit;

        var modal = UIManager.loadModal('modal-brochure',
            {
                adminMode: api.getViewCache("adminMode"),
                id: agentData.IdWebsite,
                title: title,
                documentTypes: me.documentTypes,
                steps: me.steps,
                photos: me.encodeImageURL(me.listingData.Photos),
                enablePremiumBrochureProcessing: config.enablePremiumBrochureProcessing,
                edit: me.edit,
                slideValues: {
                    width: 600,
                    height: 400,
                    interval: 3000
                },
                enablePropertyMarketingGifGenerator: me.enablePropertyMarketingGifGenerator
            },
            modalDefaults, modalCallback, true);

        me.modal = modal;
        modal.modal("show");

        modal.on('hidden.bs.modal', function () {
            me.loadDefaultValues(); //we need to reset all the variables when the modal is closed so we can have a fresh start when modal is reopened
        });

        //if (!modal.loaded) {
        if (me.edit) {
            modal.on('shown.bs.modal', function () {
                me.initializeStepTwoEdit(); //we need to wait for modal content to be shown, so we can scale the document
            });
        } else {
            me.selectStep();
            me.privateTemplates();
            me.bindEvents();
            me.selectDocumentType();
        }
        var callback = function (result) {
            var agents = $.extend(true, [], result);
            var data = [];

            for (var i = 0; i < agents.length; i++) {
                data.push({ id: agents[i].IdAgent, text: agents[i].AgentNameFirst + ' ' + agents[i].AgentNameLast });
            };
            api.setViewCache("agents", agents);
            api.setViewCache("agents-data", data);
        };
        //preload images
        for (i = 0; i < me.listingData.Photos.length; i++) {
            $('<img src="' + 'http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&Option=O&ImageUrl=' + encodeURIComponent(me.listingData.Photos[i].Value) + '"/>');
        };
        api.getAgentsAllFields(callback);
    };

    //TODO: rdumitrescu see if we can define these as modalDefaults
    generateBrochure.loadDefaultValues = function () {
        var me = this;
        var defaults = {
            agentsArray: '',
            agentData: '',
            agentDataCustom: '',
            agentOptions : '',
            agentScheme: [],
            loadStepTwo: false,
            cachedImages: '', //similar to multipleEdits; this stores all type of text (it's not limited only to property description); structure [{id: 0, data: "data"},{id: 1, data: "data"}]
            contentBuiltSections : '',
            contentBuildLast: '',
            currentTemplateId: '',
            currentTemplateParams : '',
            draggedImageType: '',
            edit: false,
            editTextButton: '<div class="js-button-edit placeholder"><span class="text" title="Edit Text"><i class="icon-pencil"></i></span></div>',
            agentEditButton: '<div class="js-agent-editingarea brochure__editagentcover"><a class="brochure__editagentbutton"><i class="icon-user"></i></a></div>',
            editTextOverlay: '<div class="js-text-overlay text-overlay"><span class="text-button"><i class="icon-pencil"></i></span></div>',
            editAgentOverlay: '<div class="js-agent-overlay agent-overlay"><span class="agent-button"><i class="icon-user"></i></span></div>',
            flyerContent: { agentDetail: '', propertyDetail: '', multipleEdits: '' }, // multipleEdits will have inside an array which will be used to store the value of the edited text; structure [{id: 0, data: "data"},{id: 1, data: "data"}] 
            imgTemp: '',  //store current dragged image
            itemDescription: '',
            keptSections: '',
            lastKnownHeight: '',
            listingData: '',
            menuOptions: '',
            modal: '',
            navigationCreated: false,
            overrideTheme: false,
            paginationCurrentPage: '',
            propertyDescription: '',
            regex: { htmlTagRemove: /<\/?[^>]+(>|$)/g, // used to remove all html tags the first time text is processed
                     brToLineBreak: /<br\s*[\/]?>/gi,  // used to replace br tags with line brakes each time the text is edited for the 2nd time ++
                     lineBreakToBr: /\r\n|\r|\n/g,
                     htmlTagExceptBr: /<(?!br\s*\/?)[^>]+>/g },   // used to replace line brakes with br tags when the text is added back the html template
            rotation: 0,
            steps: [{ value: "Select Document Type" }, { value: "Customize Document" }, { value: "Print/Email document"}],
            selectedAgentLayout: 0,
            selectedAgentContent: 0,
            Step: { currentStep: 0 }, //set first step to 0 as default  
            StepOne: { currentDocument: 0, enableNext: false, selectedDocumentType: '' }, //enableNext is true if user can proceed to the next step
            StepTwo: { enableNext: false, visited: false }, //use this to load listing and agent data only once
            template: '', //storing the current template e.g 001.js
            templateContent: '',
            textEditorCollection: [], //use textEditorCollection to store text array; structure [{id: 0, text: string, words: integer},{...}]
            themeIdOverride: [288, 514, 525, 170, 529, 530, 533], // id websites that need theme override -- 170 included for Olive Luxury Real Estate Demo
            sirAffliates : [204,222,223,242,243,258,274,279,288,295,328,338,346,352,391,397,398,401,437,449,452,453,467,474,478,479,487,499,535,537,553,556,561]
        };
        $.extend(me, defaults);
    };

    generateBrochure.moveFirst = function (a, b) {
        //this method was designed to bring a certain element from an array to a certain position (in this case on the 1st position)
        //example: we want to move 2 to the the first position in the array  [1, 2, 3] --> [2, 1, 3].
        var me = this;
        for (i = 0; i < b.length; i++) {
            if (a.AgentName == b[i].AgentName) {
                var t = b[i];      //the element we move
                b.splice(i, 1);     //removing from the initial position
                b.splice(0, 0, t); //moving to thte 1st position
            }
        };
        me.agentDataCustom = b;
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
            if ((index == 1 && me.Step.currentStep == 2) || me.templateSelectionHappened) { 
                me.loadStepTwo = true; 
            } else {
                me.loadStepTwo = false; 
            };
            me.Step.currentStep = index;
            me.changeStep();
        };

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

    generateBrochure.privateTemplates = function () {
        var me = this,
            el = me.modal.find(".js-select-type");

        el.each(function (index) {
            var privateId = $(this).attr("private"), 
                privateIdsArray = [];

            (privateId != undefined && privateId.indexOf(",") > -1) ? privateIdsArray = privateId.split(",") : privateIdsArray.push(privateId);
            for (var i = 0; i < privateIdsArray.length; i++) {
                if (privateIdsArray[i] != undefined && !(JSON.stringify(privateIdsArray).indexOf(('"' + (me.agentData.IdWebsite).toString() + '"')) > -1)) {
                    $(this).hide();
                }
            }
        })
    };

    generateBrochure.bindEvents = function () {
        var me = this,
            el = me.modal.find(".js-select-type"); //document type subcategory

        me.bindNextButtonEvent();
        me.modal.find(".js-document-type").on('click', function () {
            me.selectDocumentType($(".js-document-types").children().index($(this).parent().parent()));
        });

        me.modal.find(".js-next-step").on('click', function () {
            console.log("");
            setTimeout(function() {
                me.StepOne.enableNext == true && me.Step.currentStep == 0 && me.loadTemplate(),
                me.StepTwo.enableNext == true && me.Step.currentStep == 1 && me.triggerMenuClick(2);
            }, 10);
           
        });

        //select one document
        el.on('click', function (event) { 
            me.contentBuiltSections = new Object();
            me.currentTemplateId = event.currentTarget.id;
            me.templateSelectionHappened = false;

            /*  example id == 234   2-- represents the document type, in this case newsletter
            -34 represents the newsletter #34 */
            me.StepTwo.visited = me.navigationCreated = false; //make sure listing data is loaded again if another document type is selected, make sure option layouts are created again
            me.active(el, $(this));

            //reset pagination value
            me.paginationCurrentPage = me.lastKnownHeight = '';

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

        me.modal.find(".js-close-error").on('click', function () {
            $(this).parent().removeAttr('visible');
        });
        me.bindActionButtonEvent();
    };

    generateBrochure.bindNextButtonEvent = function () {
        var me = this;

        me.modal.find(".js-subheader-item").on('click', function () {
            //test if first step is completed 
            if (me.StepOne.enableNext == true || me.StepTwo.enableNext == true) {
                var index = me.modal.find(".js-brochure-subheader").children().index($(this).parent());
                me.selectStep(index);
            } else {
                //display error message 
                me.modal.find(".js-step-error").attr('visible', 'true');
            };
        });
    };

    generateBrochure.bindActionButtonEvent = function () {
        var me = this;

        me.modal.find(".js-preview-print").off('click').on('click', function () { me.printableFlyer() }),
        me.modal.find(".js-download-pdf").off('click').on('click', function () { me.downloadPdf(this, false) }),
        me.modal.find(".js-view-pdf").on('click', function () { me.downloadPdf(this, true) }),
        me.modal.find(".js-save-document").on('click', function () { me.saveDocument() }),
        me.modal.find(".js-email-pdf").on('click', function () { me.emailPdf() }),
        me.modal.find(".js-share-pdf").on('click', function (e) { /*if (e.target !== this) return; me.sharePdf();*/ });
    };

    generateBrochure.loadTemplate = function () {
        var me = this,
            p = me.modal.find(".js-preloader");
    
        //show overlay
        p.addClass('active');
        //load Mustache layouts
        //me.getLayouts(me.currentTemplateId);
        me.flyerContent.multipleEdits = '';
        me.textEditorCollection.length = 0; //reset array

        //load template with AJAX
        $.getScript("/includes/js/templates/" + me.currentTemplateId + '.js')
            .done(function (data, textStatus, jqxhr) {
                me.template = template;
                if (me.edit) {
                    //if the document is too old it won't have a document version defined; in this case we always display the error panel, 'version 0'
                    var documentVersion = JSON.parse(me.editData.DocumentMetaData).documentVersion,
                        version = (documentVersion == undefined) ? 0 : documentVersion; 
                    if (me.template.version != version) {
                        me.modal.find(".js-error-overlay").show();
                        p.removeClass('active'); //hide loader overlay
                        me.modal.find(".js-preview-print").off('click').on('click', function () { 
                            me.printableFlyer(me.editData.DocumentContent);
                        });
                        me.modal.find(".js-download-pdf").off('click').on('click', function () { 
                            me.downloadPdf(this, false, me.editData.DocumentContent);
                        });
                    } else {
                        me.getLayouts(me.currentTemplateId);
                        p.removeClass('active'); //hide loader overlay
                        me.templateSelectionHappened = false;
                        me.selectStep(1); //jump to step 2
                        me.rotatePage(false);
                    }
                } else {
                    me.getLayouts(me.currentTemplateId);
                    p.removeClass('active'); //hide loader overlay
                    me.triggerMenuClick(1); //go to the next step
                };
            })
            .fail(function (jqxhr, settings, exception) {
                p.removeClass('active');
                Growl.error({ title: "Error", text: "Template is not available at this time" });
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
            mainTable = me.modal.find(".js-main-table:visible"),
            templateWidth = parseInt(me.modal.find(".js-main-container:visible").attr("width"));

        if (isNaN(templateWidth) && me.StepOne.selectedDocumentType == 2) { templateWidth = 600 }; //if the document doesn't have a width defined we use a default of 600px
        var scale = me.modal.find(".js-size-wrapper:visible").width() / templateWidth;
            scale = me.template.custompreview && me.Step.currentStep == 1 ? scale * me.template.pageperview : scale; //custom preview means we have for example 2 pages per view - we show 2 pages as a 4 page layout
            scale = 'scale(' + scale + ')';
        mainTable.css({ "webkitTransform": scale, "MozTransform": scale, "msTransform": scale, "OTransform": scale, "transform": scale });
    };

    generateBrochure.wrap = function (element, pagination) {
        var me = this,
            images = $(element).find('img'),
            count = images.length,
            resize = function(){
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
            };

        if (count == 0){
            resize();
        } else {
            images.load(function () {
                count--;
                if (!count) {
                    resize();
                }
            }).filter(function () { return this.complete; }).load();
        }
    };

    generateBrochure.changeDocumentType = function () {
        var me = this;
        var view = $(".js-document-view");

        view.attr('active', 'false');
        $(view[me.StepOne.currentDocument]).attr('active', 'true');
    };

    generateBrochure.generateLayoutOptions = function () {
        var me = this, 
            menuPlaceholder = me.modal.find(".js-menu");

        var noOption = function(){
            menuPlaceholder.html("<div style='padding: 25px;'>No options available</div>");
        };

        //make sure container is empty before adding new options
        menuPlaceholder.empty();
        //see if the current website is supposed to have a custom theme
        me.overrideTheme = ($.inArray(me.agentData.IdWebsite, me.themeIdOverride) != -1); 

        var menu = me.template.menu;
        if (menu != false){
            //THEME OPTIONS
            if (me.overrideTheme) menu.theme = false; 

            //AGENT OPTIONS
            switch(me.newAgentData.length){
                case 0: //no agent
                case 1: //default agent
                    menu.agent.source = false;
                    menu.agent.layout = false; //for these cases we will display: "not available", because we can't have "Two Agents" layout made by default agent and listing agent
                case 2: //default + one listing agent
                    menu.agent.layout = false; 
                break;
                //three agents (default + two listing agents)
                case 3:
                    if (menu.agent.layout && menu.agent.layout.options.length == 3) menu.agent.layout.options.splice(2, 1); //in this case, last option must be removed because we have 3 layouts but only 2 listing agents to show
                break;
                //four agents (default + three listing agents)
                case 4:
                break;
            };

            //make agent option false if no option is available
            if ((menu.agent.layout == false || menu.agent.layout == undefined) && 
                (menu.agent.content == false || menu.agent.content == undefined) && 
                (menu.agent.source == false || menu.agent.source == undefined)) {
                menu.agent = false;
            };

            //custom menu handling
            //there are certain templates that have uncommon layouts,e.g template 001 (listing agent 1, listing agent 2, current agent)
            if (me.template.customMenuHandling != undefined){
                me.template.customMenuHandling(me);
            };

            if (!menu.header && !menu.image && !menu.text && !menu.agent && !menu.footer && !menu.theme && !menu.page){
                noOption();
            } else {
                //edit case, when we replace the menu with the one stored in the listign document
                if (me.edit && JSON.parse(me.editData.DocumentMetaData).menu != undefined) {
                    var documentMetaData = JSON.parse(me.editData.DocumentMetaData);
                    menu = me.template.menu = JSON.parse(documentMetaData.menu);
                    me.agentScheme = JSON.parse(documentMetaData.agentScheme);
                    me.currentTemplateParams = JSON.parse(documentMetaData.currentTemplateParams);
                };
                menuPlaceholder.append(Mustache.render($('#brochure-menu').html(), menu));
            };
        } else {
            noOption();
        };
    };

    generateBrochure.initializeStepTwo = function () {
        var me = this,
            suboption = $(".js-document-suboption");

        me.templateSelectionHappened = true;
        me.modal.find(".js-final-template").remove();

        if (!me.loadStepTwo){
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
        };

        var el = me.menuOptions = $(".js-document-option:visible");
        //activate first visible options
        me.modifySource($(el[0]), el, "active");
        me.modifyTarget($(".js-document-suboption"), "active", 0);

        if (!me.loadStepTwo){
            //bind to events
            el.on('click', function () {
                me.modifySource($(this), me.menuOptions, "active");
                me.modifyTarget($(".js-document-suboption"), "active", me.menuOptions.index($(this)));
            });

            //change layout of each configurable option
            me.modal.find(".js-activate-suboption").on('click', function () {
                if ($(this).attr('available') != 'false'){
                    var layout  = $(this).attr('layout'),
                        element = $(this).attr('element'),
                        action  = $(this).attr('action'),
                        suboptionActive = $(".js-document-suboption[active='true']"),
                        page = $(this).attr('page');
                    if (action != undefined) {
                        me.modifySource($(this), suboptionActive.find($('.js-activate-suboption[action="'+action+'"]')), "active");
                    } else {
                        me.modifySource($(this), suboptionActive.find($(".js-activate-suboption")), "active");
                    };
                    
                    //each section can use custom layouts defined in each template
                    var selector = $(".js-main-table:visible");
                    var documentType = me.StepOne.selectedDocumentType;
                    if (Math.floor(me.template.version) == 2) { 
                        switch (element) {
                            case "cover": 
                                me.template.changeCoverLayout(layout, me, false, selector);
                            break;
                            case "header": 
                                me.template.changeHeaderLayout(layout, me, false, action, selector);
                            break;
                            case "image":  
                                me.template.changeImageLayout(layout, me, false, selector);
                            break;
                            case "text":   
                                me.template.changeTextLayout(layout, me, false, selector);
                            break;
                            case "agent":  
                                me.template.changeAgentLayout(layout, me, false, action, selector);
                            break;
                            case "footer": 
                                me.template.changeFooterLayout(layout, me, false, selector);
                            break;
                            case "theme":
                                me.template.changeThemeLayout != undefined ? me.template.changeThemeLayout(layout, me) : me.changeThemeLayout(layout);
                            break;
                            case "page":   
                                me.removeFloorplan(layout, me, false, selector);
                            break;
                        } 
                    } else { //TODO:rdumitrescu remove after all templates are updated to v2.0
                        switch (element) {
                            case "header": 
                                me.template.changeHeaderLayout != undefined ? me.template.changeHeaderLayout(layout, documentType, me, selector) : me.changeHeaderLayout(layout, documentType, selector);
                            break;
                            case "image": 
                                me.template.changeImageLayout != undefined ? me.template.changeImageLayout(layout, documentType, me, selector) : me.changeImageLayout(layout, documentType, selector);
                            break;
                            case "text": 
                                me.template.changeTextLayout != undefined ? me.template.changeTextLayout(layout, documentType, me, selector) : me.changeTextLayout(layout, documentType, selector);
                            break;
                            case "agent": 
                                me.template.changeAgentLayout != undefined ? me.template.changeAgentLayout(layout, documentType, me, false, action, selector) : me.changeAgentLayout(layout, documentType, selector);
                            break;
                            case "footer": 
                                me.template.changeFooterLayout != undefined ? me.template.changeFooterLayout(layout, documentType, me, selector) : me.changeFooterLayout(layout, documentType, selector);
                            break;
                            case "theme": 
                                me.template.changeThemeLayout != undefined ? me.template.changeThemeLayout(layout, me, selector) : me.changeThemeLayout(layout, me, selector);
                            break;
                            case "page": 
                                me.removeFloorplan(layout);
                            break;
                        } 
                    };

                    if (page != undefined){
                        $($(".js-arrow-navigation li")[page]).find('.js-nav').trigger('click');
                    };
                    me.calculateScale();
                    me.updateMenuSettings(element, layout, action);
                    //wrap template
                    me.wrap($(".js-main-table:visible")[0], false);
                }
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

            $(".js-agent-content").on('click', function () {
                var layout = $(this).attr("layout");
                var main = $(".js-main-table:visible");
                var name = $(".js-agent-name");
                var photo = main.find(".js-agent-photo");
                var title = main.find(".js-agent-title");
                var email = main.find(".js-agent-email");
                var phone = main.find(".js-agent-phoneM");
                var cell = main.find(".js-agent-phoneO");
                var url = main.find(".js-website")

                switch (layout) {
                    case "0":
                   if (me.currentTemplateId == "200" || me.currentTemplateId == "201" || me.currentTemplateId == "202" || me.currentTemplateId == "203" || me.currentTemplateId == "204" || me.currentTemplateId == "205" || me.currentTemplateId == "001" || me.currentTemplateId == "006" || me.currentTemplateId == "008" ||  me.currentTemplateId == "220" ){ 
                        name.show().css('font-weight','bold');
                        name.show().css('color','#666');
                        photo.show().removeClass("js-hidden-empty");
                        cell.hide().addClass("js-hidden-empty");
                    }
                        break;
                    case "1":
                     if (me.currentTemplateId== "200" || me.currentTemplateId == "201" || me.currentTemplateId == "202" || me.currentTemplateId== "203" || me.currentTemplateId == "204" || me.currentTemplateId == "205" || me.currentTemplateId == "001" || me.currentTemplateId == "006" || me.currentTemplateId == "008" ||  me.currentTemplateId == "220"){ 
                        name.show().css('font-weight','bold');
                        name.show().css('color','#001F50');
                        photo.hide().addClass("js-hidden-empty");
                        cell.show().removeClass("js-hidden-empty");                    
                    }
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
                var el = me.modal.find(".js-html-template");
                var x = (me.template.documenttype == "flyer") ? 0 : 1, html;
                //create html structure
                if(me.edit){
                    var obj = $.parseHTML(me.editData.DocumentContent).filter(function(o){
                        if ($(o).hasClass("js-main-container")) 
                            return o
                    });
                    html = '<table class="main-table js-main-table" style="background-color:#FFF" width="100%" border="0" cellspacing="0" cellpadding="0" bgcolor="#FFFFFF"><tr><td>' + obj[0].outerHTML + '</td></tr></table>';
                } else {
                    //new type represents V2 of the generate brochure - loading content with the help of mustache templates
                    html = (Math.floor(me.template.version) == 2) ? me.new_addData() : me.template.html;
                }
                // load custom fonts, if any available; add html structure
                $(el[x]).empty().append('<style>' + me.font(me.template.fonts) + '</style>' + html);
                //if the data needs to be handled in a different way call the addData method from the current template file
                var data = (me.agentDataCustom != '') ? me.agentDataCustom[0] : me.agentData;
                //add data for old type of templates
                if(!me.edit && Math.floor(me.template.version) != 2){ 
                    var selector = $(".js-main-table:visible");
                    me.template.addData != undefined ? me.template.addData(me, data, selector) : me.addData()
                };
                //we need to store each editable text and limit it before we start editing 
                if (Math.floor(me.template.version) == 2 || me.template.version == 1.2) {
                    me.newTextEditor(me.modal.find(".js-main-table:visible .js-new-edit"));
                };
                me.StepTwo.visited = true;

                if (me.edit) {
                    me.modal.find(".js-next-step").on('click', function () { if (me.StepTwo.enableNext == true && me.Step.currentStep == 1) me.triggerMenuClick(2)});
                    me.bindNextButtonEvent();
                    me.bindActionButtonEvent();
                }
            };

            me.bindEditButtonEvent();
            if(Math.floor(me.template.version) == 2){
                me.editAgentEditor();
            };
            me.addEditingAreas();
            me.calculateScale();
            me.documentPagination();
            me.wrap($(".js-main-table:visible")[0], false); //wrap template
            me.bindDropEvents();

            //override default theme for certain website ids
            if (me.overrideTheme) me.useSpecificTheme(me, me.agentData.IdWebsite);
            //we use this to generate item description for order print
            me.itemDescription = me.modal.find(".js-select-type[active=true]").text().replace(/\s+/g, ' ').trim();
            me.waitFontToLoad();
        };
    };

    generateBrochure.waitFontToLoad = function(){
        //we are waiting for the font to load before we add the text limit
        var me = this;

        if (me.template.fonts != undefined){
            var counter = me.template.fonts.length;
            for(i=0; i<me.template.fonts.length; i++){
                fontSpy(me.template.fonts[i].name, {
                    success: function() {
                        counter -= 1;
                        if (counter == 0) me.addEllipsis();
                    },
                    failure: function() {
                        Growl.error({ title: "Error", text: "Failed to load font files." });
                        me.addEllipsis();
                    }
                });
            }
        } else {
            me.addEllipsis();
        }
    };

    generateBrochure.addEllipsis = function(){
        var me = this,
            textContainer = me.modal.find(".js-text-container"),
            textFiltered = me.modal.find(".js-text-filtered");

        //add ellipsis to text fields
        textFiltered.dotdotdot();
        //add edit button to the ellipsed text
        textContainer.each(function(){
            if ($(this).find(".js-text-overlay").length == 0){
                $(this).append(me.editTextOverlay);
            };
        })
        //bind click event 
        textContainer.on('click', function(){
            me.textEllipsisEditor($(this));
        });
        textFiltered.each(function(){
            if ($(this).text().indexOf("...")!=-1){
                $(this).addClass("is-truncated");
            }
        });
    };

    generateBrochure.updateMenuSettings = function(element, layout, action){//e.g agent 1 content
        var me = this, el;

        if (element == "agent" || element == "header"){
            el = (me.template.menu[element][action]!=undefined) ? me.template.menu[element][action].options : undefined;
            if (el != undefined){
                for (i=0; i<el.length; i++){
                    el[i].active = false; //make all elements inactive
                };
                el[layout].active = true; //make current element active
            }
        } else {
            el = me.template.menu[element];
            if (el != undefined){
                for (i=0; i<el.layouts.length; i++){
                    el.layouts[i].active = false; //make all elements inactive
                };
                el.layouts[layout].active = true; //make current element active
            }
        }
    };

    generateBrochure.initializeStepTwoEdit = function () {
        //this is similar to initializeStepTwo - we edit saved documents instead of creating new ones
        var me = this;

        me.currentTemplateId = me.editData.IdDocumentTemplate;
        me.StepTwo.visited = me.navigationCreated = false;
        me.paginationCurrentPage = me.lastKnownHeight = '';
        me.StepOne.enableNext = true;
        me.modal.find(".js-next-step").removeClass("disabled");
        me.modal.find(".js-brochure-subheader").addClass("edit");
        me.StepOne.selectedDocumentType = "0";

        var p = me.modal.find(".js-preloader");
        p.addClass('active');
        me.loadTemplate();
    };

    generateBrochure.bindEditButtonEvent = function () {
        var me = this;

        //add editing event
        me.modal.find(".js-edit-text").on('click', function (event) {
            var id = $(this).parent().data('id');
            $(this).attr("type") == "custom" ? me.template.textEditor(event, me, $(".js-main-table:visible")) : me.textEditor(event, null, id);
        });

        //new editing event
        me.modal.find(".js-text-container").on('click', function(){
            me.textEllipsisEditor($(this));
        });

        //edit agent editor
        me.editAgentEditor();
    };

    generateBrochure.removeFloorplan = function(layout){
        var me = this,
            floorplan = me.modal.find(".js-floor-plan").closest(".js-multiple-page");
        if (layout == 1){
            me.template.pdfsettings['page-count'] -= 1;
            if (me.paginationCurrentPage != 1 && me.paginationCurrentPage != '') {
                me.modal.find(".js-nav[name='select']").trigger('click');
                me.paginationCurrentPage = 1;
            };
            me.modal.find(".js-arrow-navigation").hide();
            floorplan.hide();
        } else {
            me.template.pdfsettings['page-count'] += 1;
            me.modal.find(".js-arrow-navigation").show();
            floorplan.show();
        };
    };

    generateBrochure.documentPagination = function () {
        var me = this,
            main = $(".js-main-table:visible"),
            multiple = main.find(".js-multiple-page"),
            target = $(".js-preview-area[active='true']"),
            floorPlan = me.modal.find(".js-floor-plan"),
            navigation;

        //number of pages
        var pageNumber = me.template.custompreview ? me.template.pageperview * 2 : multiple.length;
        if (pageNumber > 0) {
            var navigationItems = [],
                pagesOrderArray = [];

            for (var i = 1; i <= pageNumber; i++) {
                var state = (i==1) ? true : false;
                navigationItems.push({
                    'active': state,
                    'name': (me.template.pagesName != undefined) ? me.template.pagesName[i-1] : i,
                    'id': i,
                    'page': (me.template.pagesOrder != undefined) ? me.template.pagesOrder[i-1] : i
                })
                pagesOrderArray.push(i);
            };

            pagesOrderArray = (me.template.pagesOrder != undefined) ? me.template.pagesOrder : pagesOrderArray;
            var currentPage = (me.paginationCurrentPage != '') ? me.paginationCurrentPage : pagesOrderArray[0];
            var pageArrayIndex = 0;

            target.after(Mustache.render($('.js-template-pagination').html(), {
                'items': navigationItems,
                'floorplan': (floorPlan.length > 0) ? true : false
            }));

            //select action for each action: next previous and select
            navigation = me.modal.find(".js-arrow-navigation");
            //arrow navigation
            navigation.find('.js-nav').on('click', function (event) {
                switch (event.currentTarget.name) {
                    case "previous":
                        if (pageArrayIndex != 0) {
                            pageArrayIndex = pageArrayIndex - 1;
                            currentPage = pagesOrderArray[pageArrayIndex]
                        }
                        break;
                    case "next":
                        if (pageArrayIndex < pageNumber - 1) {
                            pageArrayIndex = pageArrayIndex + 1;
                            currentPage = pagesOrderArray[pageArrayIndex]
                        }
                        break;
                    case "select":
                        currentPage = parseInt($(this).attr("page"));
                        pageArrayIndex = parseInt($(this).data("id") - 1);
                        break;
                };

                $(navigation.find('.js-nav[name="select"]')).attr('active', false);
                $(navigation.find('.js-nav[name="select"]')[pageArrayIndex]).attr('active', true);

                if(!me.template.custompreview){
                    me.lastKnownHeight = multiple[currentPage - 1].getBoundingClientRect().height;
                    //change the wrap size
                    me.wrap(multiple[currentPage - 1], true);
                }

                // for further usage, when you go back from step 3 to step 2 we need to know where we left off
                me.paginationCurrentPage = currentPage;
                
                //show selected page
                if (me.template.custompreview){ 

                    var position = function (p){
                        main.attr("position", p);
                    }

                    if (me.template.pageperview == 2) { //2 page per view
                        switch(currentPage){
                            case 1:
                            case 3:
                                main.removeAttr("position");
                            break;
                            case 2:
                            case 4:
                                position("center");
                            break;
                        };
                    } else {
                        //3 page per view
                        switch(currentPage){
                            case 1:
                            case 4:
                                main.removeAttr("position");
                            break;
                            case 2:
                            case 5:
                                position("center");
                            break;
                            case 3:
                            case 6:
                                position("right");
                            break;
                        };
                    }
                    multiple.attr('active', false);
                    currentPage > me.template.pageperview ? $(multiple[1]).attr('active', true) : $(multiple[0]).attr('active', true); 
                } else {
                    multiple.attr('active', false);
                    $(multiple[currentPage - 1]).attr('active', true);
                }

                return false;
            });

            //rotate floor plan
            me.modal.find(".js-rotate-floorplan").off('click').on('click', function () {
                if (floorPlan.find('img').length > 0) {
                    me.rotation = (me.rotation == 0) ? 270 : me.rotation - 90;
                    floorPlan.find('img').attr('style', '-webkit-transform: rotate(' + me.rotation + 'deg); -moz-transform: rotate(' + me.rotation + 'deg); -ms-transform: rotate(' + me.rotation + 'deg); -o-transform: rotate(' + me.rotation + 'deg); transform: rotate(' + me.rotation + 'deg);');
                }
            });

            if (pageArrayIndex == 0 && me.template.pagesOrder != undefined) {
                //set the first page when the order is custom
                $(navigation.find('.js-nav[name="select"]')[pageArrayIndex]).trigger("click");
            }
        }
    };

    generateBrochure.bindDropEvents = function () {
        var me = this,
            dropzone = $(".js-drop-zone"),
            draggable = $(".js-draggable");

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

        draggable.on('dragstart', function (event) {
            me.drag(event)
        });

        draggable.off('click').on('click', function (event) {
            me.addSlideshowImages(event);
        });
    };

    generateBrochure.addSlideshowImages = function(e){
        var me = this;

        if (me.StepOne.currentDocument != 0){
            if ($(".js-slideshow-images img").length < 3){
                let image = Mustache.render($(".js-slide-thumbnail").html(), { 
                    'src': e.currentTarget.src 
                });
                me.modal.find(".js-slideshow-images").append(image);

                //sort images
                me.modal.find('.js-slideshow-images').sortable({ items: ".image-container" });
                me.modal.find('.js-remove-photo').off('click').on('click', function(){
                    $(this).parent().parent().remove();
                    if ($(".js-slideshow-images img").length < 3){
                        me.modal.find(".js-slide-generate").attr("disabled", true);
                    }
                });
                me.modal.find(".js-slide-generate").attr("disabled", true);
            };
            if ($(".js-slideshow-images img").length == 3){
                me.modal.find(".js-slide-generate").removeAttr("disabled");
            };

            me.modal.find(".js-slide-generate").off('click').on('click', function(){
                $(this).find("span").append("<i class='icon-spinner icon-spin js-icon-spinner'></i>");
                var imgArray = [],
                    imageNumber = 3;
                me.modal.find(".js-slideshow-images img").each(function(){
                    if (imageNumber > 0){
                        imgArray.push(encodeURIComponent($(this).attr("src")));
                    }
                    imageNumber--;
                });
                api.getUtilityServiceContext({}, function (result) {
                    $.ajax({
                        url: result.ServiceUrl + '/animate',
                        type: 'POST',
                        data: {
                            uploadMessage: {
                                width: me.modal.find(".js-slide-size[name='width']").val(),
                                height: me.modal.find(".js-slide-size[name='height']").val(),
                                images: imgArray,
                                title: 'Slide-' + getTodayDate(),
                                interval: parseInt(me.modal.find(".js-slide-interval").val())
                            }
                        },
                        dataType: 'json',
                        success: function (response) {
                            if (response.status) {
                                console.log(response.url); //url will return aws url of the uploaded animated gif
                                me.modal.find(".js-image-gallery").prepend('<li><img class="js-draggable" draggable="true" type="gif" originalimage="'+response.url+'" src="'+response.url+'"></img></li>');
                                me.bindDropEvents();
                                Growl.success({ title: "Success", text: "Slideshow added to image gallery." });
                            } else {
                                console.log(response.error);
                                Growl.error({ title: "Error", text: "Failed to generate slideshow." });
                            }
                            $(".js-icon-spinner").remove();
                        }
                    }).error(function (err, ajaxOptions, thrownError) {
                        console.log(err);
                        Growl.error({ title: "Error", text: "Failed to generate slideshow." });
                        $(".js-icon-spinner").remove();
                    });
                });
            });

            me.modal.find(".js-slideshow-form input").on('input', function(){
                if ($(this).val() == '' || $(this).val() == 0){
                    me.modal.find(".js-slide-generate").attr('disabled', true);
                } else {
                    me.modal.find(".js-slide-generate").removeAttr('disabled');
                }
            });
        };
    };

    generateBrochure.addEditingAreas = function () {
        var me = this;

        if (me.modal.find(".js-button-edit").length == 0){
            me.modal.find(".js-edit-text:visible").append(me.editTextButton);
        } 
        //new v2.0 and up
        if (me.modal.find(".js-text-overlay").length == 0){
            me.modal.find(".js-text-container:visible").append(me.edittextOverlay);
        };
        me.addAgentEditButtons();
    };

    generateBrochure.addAgentEditButtons = function () {
        var me = this,
            agentEditingArea = me.modal.find(".js-agent-overlay");
        if (me.Step.currentStep == 1 && agentEditingArea.length == 0) {
            me.modal.find(".js-edit-agent:visible").append(me.editAgentOverlay);
        }
    };

    generateBrochure.removeAgentEditButtons = function () {
        var me = this,
            agentEditingArea = me.modal.find(".js-agent-overlay");
        if (me.Step.currentStep != 1) {
            agentEditingArea.remove();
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
        var data = me.propertyDescription;
        this.flyerContent.propertyDetail = data;

        var words = (me.template.layouts != undefined) ? me.template.layouts[2].layouts[0].wordsnumber : me.template.wordsnumber;
        //limit the description words number 
        if (me.StepOne.currentDocument == 0 && words != undefined) {
            main.find($(".js-property-description")).html('<div class="js-edit-text edit-text" data-type="text">' + me.limitWords(data, words) + '</div>');
        } else {
            main.find($(".js-property-description")).html(data);
        };
        if (me.template.addAgentData != undefined && me.agentDataCustom[0] != '') {
            var selector = $(".js-main-table:visible");
            me.template.addAgentData(me, 0, selector);
        } else {
            me.addAgentData(agentData);
        };
    };

    //TODO:rdumitrescu replace adData with new_addData after all templates are updated to v2.0
    generateBrochure.new_addData = function () {
        var me = this, html = "", innerHtml = "";

        if (me.template.render != undefined) {
            var selector = $(".js-main-table:visible");
            me.getLayouts(me.currentTemplateId); //get layouts of the current template
            me.template.render(me);

            html = Mustache.render($('#html-base').html(), me.contentBuiltSections);
            return html;
        }
    };

    generateBrochure.new_companyLogo = function(data, color, vertical) {
        var me = this;
        //we use png files for flyers if svg files are not available
        var url = ($.type(data) == "string") ? data : ("black" == color && "" != data.TemplateHeaderLogoDark ? data.TemplateHeaderLogoDark : data.TemplateHeaderLogo),
            url = (vertical === true && url != null && url != "") ? url.replace(/logos/g, "logos/vert") : url,
            svgUrl = (me.StepOne.currentDocument == 0)  ? ((url == null || url == "")? "" : url.substr(0, url.lastIndexOf(".")) + ".svg") : url;
        $('<img src="' + svgUrl + '"/>').on("load", function() {
            var pngImg = me.modal.find("img[src$='"+url+"']");
            pngImg.attr('src', svgUrl);
        });
        return url;
    };

    generateBrochure.companyLogo = function (agentData, el, color, maxWidth, height, vertical) {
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
                url = (vertical == true) ? agentData.TemplateHeaderLogo.replace(/logos/g, "logos/vert") : url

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
        main.find($(".js-footer2")).html(listingData.AdvertiserName);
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
            el.append('M: ' + agentData.AgentPhonePrimary);
        };

        el = main.find($(".js-agent-phoneO"));
        el.empty();
        if (agentData.AgentPhoneOffice != '' && el != undefined && agentData.AgentPhoneOffice != null) {
            el.append('O: ' + agentData.AgentPhoneOffice);
        };

        el = main.find($(".js-agent-address"));
        el.empty();
        if (agentData.AgentAddressHTML != '' && el != undefined && agentData.AgentAddressHTML != null) {
            el.append(agentData.AgentAddressHTML.replace(/(&nbsp;|<([^>]+)>)/ig, ""));
        };

        el = main.find($(".js-agent-website"));
        el.empty();
        if (agentData.AgentUrl != '' && el != undefined && agentData.AgentUrl != null) {
            el.append(agentData.AgentUrl).attr("href", agentData.AgentUrl);
        };

        if(me.agentData.IdWebsite == "514" || me.agentData.IdWebsite == "530"){
            api.getUserDetail(function (result) {
                //console.log("result"+JSON.stringify(result));
                el = (result.FacebookUrl != "") ? main.find($(".fburl")).attr("href",result.FacebookUrl) : main.find($(".fburl")).hide();
                el = (result.TwitterUrl != "") ? main.find($(".twitterurl")).attr("href",result.TwitterUrl) : main.find($(".twitterurl")).hide(); 
                el = (result.LinkedInUrl != "") ? main.find($(".linkedurl")).attr("href",result.LinkedInUrl) : main.find($(".linkedurl")).hide();
                el = (result.InstagramUrl != "") ? main.find($(".instaurl")).attr("href",result.InstagramUrl) : main.find($(".instaurl")).hide();
            });
            el = main.find(".js-agent-officeAddr");
            el.empty();
            (agentData.AgentAddressHTML != '' && agentData.AgentAddressHTML != null)? el.text(agentData.AgentAddressHTML.replace(/(&nbsp;|<([^>]+)>)/ig, "")): el.remove(); 
        }
    };

    generateBrochure.textRemoveHTMLTags = function(text, type){ //this method was introduced once we added ellipsis for all text areas
        var me = this;
        
        switch(type){
            case 'property-description':
                text = text.replace(me.regex.htmlTagExceptBr, "");
            break;
            case 'single-row':
                text = text.replace(me.regex.htmlTagRemove, "");
            break;
            case 'bulleted-list':
                /*text = source.replace(me.regex.brToLineBreak, "\n")
                text = text.replace(/\•/g, '*');*/
            break;
        };

        return text;
    };

    generateBrochure.textReplaceHTMLTags = function(text, type){
        var me = this;
        
        switch(type){
            case 'property-description':
                text = text.replace(me.regex.brToLineBreak, "\n");
            break;
            case 'bulleted-list':
                text = text.replace(me.regex.brToLineBreak, "\n")
                text = text.replace(/\•/g, '*');
            break;
            case 'multiple-rows':
                text = text.replace(me.regex.brToLineBreak, "\n");
            break; 
        };

        return text;
    };

    generateBrochure.textAddHTMLTags = function(text, type){
        var me = this;
        
        switch(type){
            case 'property-description':
                text = text.replace(me.regex.lineBreakToBr, "<br/>");
            break;
            case 'bulleted-list':
                text = text.replace(me.regex.lineBreakToBr, "<br/>");
                text = text.replace(/\*/g, '•');
            break;
            case 'multiple-rows':
                text = text.replace(me.regex.lineBreakToBr, "<br/>");
            break; 
        };

        return text;
    };

    generateBrochure.textEllipsisEditor = function (element) {
        var me = this,
            id = element.find(".js-text-filtered").data('id');

        var removeOverlay = function(){
            me.modal.find(".js-editing-overlay").remove();
        };

        //find the clicked element in the collection
        var object = me.getCollectionObject(id);

        var html = Mustache.render($("#new-text-editing-box").html(), {
            'id': id,
            'content': me.textReplaceHTMLTags(object.text, object.type), 
            'type': object.type == "single-row",
            'left': 260,
            'width': 520
        });

        //avoid having multiple boxes opened
        if (typeof me.modal.find(".js-edit-box") != undefined) {
            removeOverlay();
        };

        //generate box content
        me.modal.find(".js-modal-content").append(html);

        //button events
        me.modal.find(".js-cancel-editing").on('click', function () {
            removeOverlay();
        });

        me.modal.find(".js-done-editing").on('click', function () {
            var textEdited = me.modal.find('.js-editing-textarea').val(),
                id = $(this).data('id'),
                html;

            //me.textEditorCollection.push(object);
            $.grep(me.textEditorCollection, function(object,i){
                if (object.id == id){
                    html = me.textEditorCollection[i].text = me.textAddHTMLTags(textEdited, me.textEditorCollection[i].type);
                }
            });

            me.modal.find(".js-text-filtered[data-id='"+id+"']").attr("mandatory", false).html(html);
            removeOverlay();
        });
    };

    generateBrochure.textEditor = function (e, undefined, id) {
        var me = this,
            el = $(e.currentTarget),
            p = el.parent(), object,
            newEdit = (p.hasClass("js-new-edit")) ? true : false;

        if (newEdit) { //this should be used instead of the old functionality
            var o = me.getCollectionObject(p.data('id'));
            //in the case when we don't have any content stored (because the content comes from the html template) we store the element html 
            if (o.text == '') o.text = el.find(".js-text-placeholder").html();
            content = o.text.replace(me.regex.brToLineBreak, "\n");
            //replace bullet with asterisk
            content = content.replace(/\•/g, '*');
        } else {
            if (id == undefined) id = 0;
            me.flyerContent.propertyDetail = me.flyerContent.multipleEdits != '' ? me.flyerContent.multipleEdits[id].data : me.flyerContent.propertyDetail;

            var agentDetail = me.flyerContent.agentDetail != '' ?
                    me.flyerContent.agentDetail.replace(me.regex.brToLineBreak, "\n") :
                    this.agentData.AgentProfile.replace(me.regex.htmlTagRemove, ""),

                propertyDetail = me.flyerContent.propertyDetail != '' ?
                    me.flyerContent.propertyDetail.replace(me.regex.brToLineBreak, "\n") :
                    this.listingData.CommentsLong.replace(me.regex.htmlTagRemove, ""),

                content = (el.attr("data-type") == "agent") ? agentDetail : propertyDetail;
                //replace bullet with asterisk
                content = content.replace(/\•/g, '*');
        };

        var html = Mustache.render($('#text-editing-box').html(), {'content': content, 'type': $(e.currentTarget).parent().attr("type") == "single-row"});
        //avoid having multiple boxes opened
        if (typeof me.modal.find(".js-edit-box") != undefined) {
            me.removeEditBox();
        };

        //generate box content
        me.modal.find(".js-preview-area:visible").append(html);

        //button events
        me.modal.find('.js-cancel-editing').on('click', function () {
            me.removeEditBox();
        });

        me.modal.find('.js-done-editing').on('click', function () {
            var type = el.attr("data-type"), wordNumber;

            if (newEdit) {
                var content = me.modal.find('.js-editing-textarea').val().replace(me.regex.lineBreakToBr, "<br/>").replace(/\*/g, '•');
                var html = (o.words != '' && o.words != undefined) ?
                    me.limitWords(content, o.words - (me.occurrences(content, '<br/>', false) * o.wordsPerLine)) + me.editTextButton :
                    content + me.editTextButton;
                //ex: object = {id: 0, text: string, words: integer}
                o.text = content; //we store this to continue editing from where we left
                el.empty().html(html);
            } else {
                //TODO:rdumitrescu remove this part when all templates are updated to v2 and above
                if (me.template.wordsnumber !== undefined) { //wordsnumber is set to false when we don't want to limit the words number
                    wordNumber = (me.template.wordsnumber !== false) ? me.template.wordsnumber : false;
                };

                //add br tags to the html 
                var content = $('.js-editing-textarea').val().replace(me.regex.lineBreakToBr, "<br/>").replace(/\*/g, '•');
                (type == "agent") ?
                    me.flyerContent.agentDetail = content :
                    me.flyerContent.propertyDetail = content;
                me.flyerContent.multipleEdits != '' ? me.flyerContent.multipleEdits[id].data = content : '';

                if (wordNumber !== false) {
                    el.empty().html(me.limitWords(content, wordNumber - (me.occurrences(content, '<br/>', false) * 6)) + me.editTextButton);
                } else {
                    el.empty().html(content);
                }
            };
            me.removeEditBox();
        });
    };

    generateBrochure.removeEditBox = function (){
        var me = this;
        me.modal.find(".js-edit-box").remove();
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

    generateBrochure.limitWords = function (textToLimit, wordLimit) {
        var finalText = "";
        var text2 = textToLimit.replace(/\s+/g, ' ');
        var text3 = text2.split(' ');
        var numberOfWords = text3.length;
        var i = 0;

        if (numberOfWords > wordLimit) {
            for (i = 0; i < wordLimit; i++)
                finalText = finalText + " " + text3[i] + " ";
             var me = this;
            if(me.currentTemplateId == "230"){
                return finalText + ".";
            }
            else{
                return finalText + "...";
            }
        } else
            return textToLimit;
    };

    //TODO: rdumitrescu me.template.pdfsettings (conversion api call)
    ///TODO: IRINA - create function to read content and title as use the same code in 4 functions...
    generateBrochure.emailPdf = function () {
        var me = this;
        var title = getListingTitle();
        var content = me.getBrochureContent();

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
                Growl.error({ title: "Error", text: "There was an error." });
            }
        });
    };

    generateBrochure.sharePdf = function () {
        var me = this;
        var title = getListingTitle();
        var content = me.getBrochureContent();

        api.sharePdfBrochure({ "content": encodeURIComponent(content),
            title: title.join("-"),
            pdfsettings: JSON.stringify(generateBrochure.template.pdfsettings) //!IMPORTANT stringify
        }, $(".js-share-pdf > span"), $("<span/>").append("<i class='icon-spinner icon-spin'></i>"), function (response) {
            if (response.Status) {
                //TODO: BRIAN QUESTION - the link once clicked opens quickly the tab window then downloads the pdf and automatically closes the tab...
                //$(".js-share-pdf > span").html("<a href=" + response.Data + " target='_blank'><i class='icon-share-alt'></i></a>");
            } else {
               Growl.error({ title: "Error", text: "There was an error." });
            }
        });
    };
    
    generateBrochure.downloadPdf = function (el, viewInBrowser, html) {
        var me = this,
            title = getListingTitle(),
            content = (html != undefined) ? html : me.getBrochureContent();
        
        api.processPdfBrochure({ "content": encodeURIComponent(content),
            title: title.join("-"),
            pdfsettings: JSON.stringify(generateBrochure.template.pdfsettings) //!IMPORTANT stringify
        }, $(el), $("<span/>").append("<i class='icon-spinner icon-spin'></i>"), function (response) {
            if (response.Status) {
                api.getUtilityServiceContext({}, function (data) {
                    if (viewInBrowser) {
                        var url = data.ServiceUrl + "/viewPdf?file=" + response.Data;
                        window.open(url);
                    } else {
                        $("<iframe/>").attr({
                            src: data.ServiceUrl + "/pdf/" + response.Data,
                            style: "visibility:hidden;display:none"
                        }).appendTo('body');
                    }
                });
            } else {
                Growl.error({ title: "Error", text: "Not able to download brochure." });
            }
        });
    };

    generateBrochure.saveDocument = function () {
        //this method handles both saving a new document and updating an old one
        var me = this;

        /*var test = {
            'itemDescription': me.itemDescription,
            'pages': me.template.pdfsettings['page-count'],
            'pdfsettings': me.template.pdfsettings,
            'documentVersion': me.template.version,
            'menu': JSON.stringify(me.template.menu),
            'currentTemplateParams': me.currentTemplateParams ? JSON.stringify(me.currentTemplateParams) : false,
            'agentScheme': me.agentScheme ? JSON.stringify(me.agentScheme) : false
        };

        api.apiUpload({}, { printorderdata: JSON.stringify(test)}, function (data) {
            //TEST node service to quickly save/get and parse the saved json
            console.log(data);
        });*/

        var params = {
            'iddocumenttype': (me.StepOne.currentDocument == 0) ? 10 : 20, //0/10 flyer ,1/20 newsletter
            'iddocumenttemplate': me.currentTemplateId,
            'documentName': me.modal.find('input[name="Name"]').val(),
            'documentContent': me.getBrochureContent(),
            'documentMetaData': (me.edit) ? me.editData.DocumentMetaData : JSON.stringify({ 
                'itemDescription': me.itemDescription, 
                'pages': me.template.pdfsettings['page-count'], 
                'pdfsettings': me.template.pdfsettings,
                'documentVersion': me.template.version,
                'menu': JSON.stringify(me.template.menu),
                'currentTemplateParams': me.currentTemplateParams ? JSON.stringify(me.currentTemplateParams) : false,
                'agentScheme': me.agentScheme ? JSON.stringify(me.agentScheme) : false,
                'textEditorCollection': JSON.stringify(me.textEditorCollection)
            })
        };
        

        var callback = function (data) {
            if (data.Status) {
                Growl.success({ title: "Success", text: data.Message });
                //close modal
                me.modal.find('button.close').trigger('click');
                //update listing documents table
                var oTable = $(".js-listing-documents table").DataTable();
                oTable.ajax.reload();
            } else {
                Growl.error({ title: "Error", text: data.Message });
            };
        };
        if (me.edit) {
            $.extend(params, { iddocument: me.editData.IdDocument });
            api.updateListingDocument(params, callback);
        } else {
            $.extend(params, { idlisting: me.listingData.IdListing });
            api.addListingDocument(params, callback);
        }
    };

    generateBrochure.printableFlyer = function (html) {
        var me = this;
        var content = (html != undefined) ? html : me.getBrochureContent();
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
                    logo.attr("align", "left");
                    break;
                case "1":
                    logo.before(title);
                    logo.attr("align", "right");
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
                    break;
                case "1":
                    text.attr("width", "70%");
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
                    break;
                case "1":
                    agent.attr("width", "70%");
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

    generateBrochure.changeThemeLayout = function (layout, me) {
        var main = $(".js-main-table:visible");
        var backgroundModifier = main.find(".js-theme-modifier[modifier-type='background']"),
            textModifier = main.find(".js-theme-modifier[modifier-type='text']"),
            borderModifier = main.find(".js-theme-modifier[modifier-type='border']"),
            blue = '#002B5E',
            burgundy = '#791029',
            wineberry = '#4F1E42';

        /* use custom color for only flyer templates in SIR*/              
        var documentType = me.StepOne.selectedDocumentType,
            isSIRThemeColor = ($.inArray(me.agentData.IdWebsite, me.sirAffliates) != -1); 
        blue = (documentType == "0" && isSIRThemeColor) ? 'rgb(0, 37, 102)' : blue;   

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

    generateBrochure.useSpecificTheme = function (me, websiteId) {
        /* use custom color for only flyer templates in SIR*/ 
        var documentType = me.StepOne.selectedDocumentType,
            isSIRThemeColor = ($.inArray(me.agentData.IdWebsite, me.sirAffliates) != -1); 

        //this method was created with the purpose of keeping a specific color for certain id websites (agentData.IdWebsite)
        var main = $(".js-main-table:visible"), color,
            backgroundModifier = main.find(".js-theme-modifier[modifier-type='background']"),
            textModifier = main.find(".js-theme-modifier[modifier-type='text']"),
            borderModifier = main.find(".js-theme-modifier[modifier-type='border']");

        var changeColor = function () {
            color = (documentType == "0" && isSIRThemeColor) ? 'rgb(0, 37, 102)' : color;
            backgroundModifier.attr("bgcolor", color).css("background-color", color);
            textModifier.css("color", color);
            borderModifier.css("border-color", color);
        };

        switch (websiteId) {
            //DBSIRBlue      
            case 288:
            case 395:
            case 398:
            case 561:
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
            // hgchristie                
            case 529:
                color = '#171717';
                changeColor();
                break;
            case 533:
                color = '#818285';
                changeColor();
                break;
        };
    };

    generateBrochure.initializeStepThree = function (documentType) {
        var me = this,
            step = me.modal.find(".js-step-three"),
            target = me.modal.find(".js-preview-three"),
            type = (documentType == "0") ? 'flyer' : 'newsletter';

        target.empty().append('<div class="js-size-wrapper js-remove-main size-wrapper">' + me.modal.find(".js-main-table:visible").parent().clone().html() + '</div>');
        target.attr("document-type", type);
        step.attr("document-type", type);
        me.removeHidden();
        me.templateEmailSettings();
        me.removeEditingAreas(target)
        me.generateTemplateContent();
        me.rotatePage(true);
    };

    generateBrochure.removeEditingAreas = function(target){
        target.find(".js-button-edit").remove(),
        target.find(".js-text-overlay").remove(),
        target.find(".js-agent-overlay").remove();
    };

    generateBrochure.rotatePage = function (rotate) {
        var me = this;
        var el = rotate ? me.modal.find('.js-preview-three .js-rotate-page') : me.modal.find('.js-rotate-page');

        if (el.length > 0 && rotate) {
            el.attr('style', '-webkit-transform: rotate(180deg); -moz-transform: rotate(180deg); -ms-transform: rotate(180deg); -o-transform: rotate(180deg); transform: rotate(180deg);');
        } else {
            el.attr('style', '-webkit-transform: rotate(0deg); -moz-transform: rotate(0deg); -ms-transform: rotate(0deg); -o-transform: rotate(0deg); transform: rotate(0deg);');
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
        var me = this;
        //TODO:rdumitrescu review and refactor
        var templateEmailSettings = $("#templateEmailSettings");
        var parts = getListingTitle();
        var name = "Listing Template";
        if (parts.length > 0) {
            name += " [" + getListingTitle(" ").join(", ") + "] ";
        };
        name += " - " + getTodayDate();
        var n = (me.edit) ? me.editData.DocumentName : name;

        templateEmailSettings.find("[name='Name']").val(n);
        templateEmailSettings.find("[name='Subject']").val(getListingTitle(" ").join(", ")); //this was hidden as of edit document was implemented
    };

    generateBrochure.generateTemplateContent = function () {
        var me = this,
            mainTable = $(".js-main-table:visible");

        mainTable.find($(".js-small-image:hidden")).remove();
        var el = mainTable.parent().clone();
        me.removeEditingAreas(el);
        mainTable.after('<div class="js-final-template js-remove-main final-template">' + el.html() + "</div>");
        me.resizeAgentImage();
        me.templateContent = $(".js-final-template").html();
    };

    generateBrochure.generateImage = function (width, height, src, flyer, persist, target) {
        var url;

        //flyers need to have bigger images (2 x original size)
        if (flyer) {
            width += width;
            height += height;
        };

        //floor plan case
        if (target != undefined && $(target).hasClass('js-floor-plan')) {
            url = decodeURIComponent(src);
        } else {
            url = 'http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&W=' + width + '&H=' + height + '&ImageUrl=' + src;
            if (persist) {
                //redirect the request to the source image url if the cache image is not available
                url += '&Option=P';
            } else {
                url += '&BestFit=true';
            }
        }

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
        me.draggedImageType = $(event.currentTarget).attr('type');
        console.log($(event.currentTarget).attr('type'));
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

        var url = (me.draggedImageType == "gif") ? me.imgTemp : me.generateImage(width, height, me.imgTemp, flyer, null, target);
        if (me.template.imageasbackground == true && me.draggedImageType != "gif") {
            if ($(target).hasClass('js-floor-plan')) {
                $(target).append('<div originalImage="' + me.imgTemp + '" style="height: auto; width:' + width + 'px; overflow:hidden; background-size: contain; background-size: ' + width + 'px auto; background-repeat: no-repeat; background-image: url(&#39;' + url + '&#39;);"></div>');
            } else {
                $(target).append('<div originalImage="' + me.imgTemp + '" style="height: ' + height + 'px; width:' + width + 'px; overflow:hidden; background-size: contain; background-size: ' + width + 'px ' + height + 'px; background-repeat: no-repeat; background-image: url(&#39;' + url + '&#39;);"></div>');
            }
        } else {
            //rdumitrescu: review
            if (me.currentTemplateId == "219") {
                url = 'http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&W=' + width + '&H=' + height + '&ImageUrl=' + me.imgTemp + '&BestFit=true';
            }
            if ($(target).hasClass('js-floor-plan')) {
                $(target).attr('bgcolor', 'transparent').append('<img class="js-dropped-image" width="' + width + '" height="auto" originalImage="' + me.imgTemp + '" src="' + url + '"></img>');
            } else {
                $(target).attr('bgcolor', 'transparent').append('<img class="js-dropped-image" width="' + width + '" height="' + height + '" originalImage="' + me.imgTemp + '" src="' + url + '"></img>');
            }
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
        var me = this,
            el = $(".js-brochure-footer"),
            brochureDialog = $(".js-brochure-dialog");

        brochureDialog.attr("document-type", me.StepOne.selectedDocumentType);
        brochureDialog.attr("show-slideshow", me.enablePropertyMarketingGifGenerator);
        el.attr("step", me.Step.currentStep);
        el.attr("document-type", me.StepOne.selectedDocumentType);
    };

    generateBrochure.font = function (font) {
        if (font != undefined) {
            var html = '';
            for (i = 0; i < font.length; i++) {
                //var url = document.location.origin + '/includes/js/templates/fonts/' + font[i].file;
                var url = 'https://xcelerate-us.s3.amazonaws.com/assets/fonts/' + font[i].file;
                html += ('@font-face {font-family: "' + font[i].name + '"; src: url("' + url + '");}');
            };
            return html;
        }
    };
 
    //helper functions
    generateBrochure.getBrochureContent = function () {
        var me = this;
        var content = '';
        var html = $(".js-main-table:visible").html();
        var font = (me.template.fonts != undefined) ? me.font(me.template.fonts) : '';
        content = '' +
        '<html>' +
            '<head>' +
                '<link href="http://fonts.googleapis.com/css?family=Open+Sans:400italic,700italic,400,700" rel="stylesheet" type="text/css">' +
                '<style type="text/css">' +
                    font +
                    'table {font-family: "Open Sans", Helvetica, Garamond, sans-serif}' +
                    'body {margin:0px; padding: 0px;}' +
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

        if (me.template.hasLayoutsInComponentsFolder) { //load layouts from components folder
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
        if (el == true) {
            if (me.contentBuildLast!='' && me.template.config[type]==me.contentBuildLast){
                if (me.contentBuiltSections[me.template.config[type]] == undefined) me.contentBuiltSections[me.template.config[type]] = '';
                me.contentBuiltSections[me.template.config[type]] += Mustache.render($('#'+type+'layout1').html(), options);
            } else {
                me.contentBuiltSections[me.template.config[type]] = Mustache.render($('#'+type+'layout1').html(), options);
            };
            me.contentBuildLast = me.template.config[type];
        } else {
            el.replaceWith(Mustache.render($(id).html(), options));
        };

        switch (type) {
            case "image":
                me.bindDropEvents();
            break;
            case "text":
                me.bindEditButtonEvent();
                me.addEllipsis();
                if (el != true) me.updateEditorCollection(options);
            break;
            case "agent":
                me.editAgentEditor();
            break;
            case "custom":
                me.bindEditButtonEvent();
            break;
            default:
                me.bindDropEvents();
                me.bindEditButtonEvent();
                me.addEllipsis();
        }
    };

    //TEXT related methods
    //similar to textEditor method; textEditor should be removed and we should use this method instead TODO:rdumitrescu remove textEditor method and use this instead
    //rdumitrescu: attention! this method does not have the editor box
    generateBrochure.newTextEditor = function(el) {
        var me = this;
        var wrap = function(text) {
            return '<div class="js-edit-text edit-text" data-type="text">' + text + '</div>'
        };

        if (me.edit){
            if (me.template.version == 2.1){
                var documentMetaData = JSON.parse(me.editData.DocumentMetaData);
                    me.textEditorCollection = JSON.parse(documentMetaData.textEditorCollection);
            } else {
                el.each(function() {
                    var el = $(this),
                        type = el.attr('type'),
                        o = {
                            id: el.data('id'),
                            text: el.text(),
                            words: type != undefined && el.attr('words') != undefined ? parseInt(el.attr('words')) : '',
                            wordsPerLine: type != undefined && el.attr('wpl') != undefined ? parseInt(el.attr('wpl')) : ''
                        }; //words per line - we need to know ~ how many words to remove in case of a br tag
                    me.textEditorCollection.push(o); //populate collection with objects
                });
            }
        } else {
            el.each(function() {
                var el = $(this),
                    type = el.attr('type'),
                    o = {
                        id: el.data('id'),
                        text: type == 'property-description' ? me.propertyDescription : el.text(),
                        words: type != undefined && el.attr('words') != undefined ? parseInt(el.attr('words')) : '',
                        wordsPerLine: type != undefined && el.attr('wpl') != undefined ? parseInt(el.attr('wpl')) : ''
                    }; //words per line - we need to know ~ how many words to remove in case of a br tag

                /*el.html('property-description' == type ? 
                    wrap(me.limitWords(me.propertyDescription, o.words)) :    //property description(multiple lines) words per line and number of words are mandatory
                    'other' == type ? wrap(me.limitWords(o.text, o.words)) :  //other descriptions(multiple lines) words per line and number of words are mandatory
                    wrap(o.text));                                         //small text (single line)  overflow: hidden, text-overflow: ellipsis, white-space: nowrap and width are mandatory; in v2 this is defined as type="single-row" (request CLM-2139)
                */

                switch(type){
                    case 'property-description':
                        //property description(multiple lines) words per line and number of words are mandatory
                        html = wrap(me.limitWords(me.propertyDescription, o.words));
                    break;
                    case 'other':
                        //other descriptions(multiple lines) words per line and number of words are mandatory
                        html = wrap(me.limitWords(o.text, o.words))
                    break;
                    case 'bulleted-list': //bulleted list; does not have limit of words request CLM-2390
                    case 'single-row': //small text area (single line)  overflow: hidden, text-overflow: ellipsis, white-space: nowrap and width are mandatory; in v2 this is defined as type="single-row" (request CLM-2139)
                    default:
                        html = wrap(o.text);
                }
                el.html(html);

                //if the text does not have words number we suppose it has one row and ellipsis
                o.text.replace(me.regex.htmlTagRemove, ""); // used to remove all html tags the first time text is processed
                me.textEditorCollection.push(o); //populate collection with objects
            });
        };
    };

    generateBrochure.getEditorText = function (options) {
        //we return the shortened text or empty and we later add the text to the collection
        var o = this.getCollectionObject(options.id)
        return (o != undefined) ? this.limitWords(o.text, options.words) : ''; //limiting text based on number of words 
    };

    generateBrochure.editAgentEditor = function(){
        var me = this;
        var el = me.modal.find(".js-edit-agent");

        if (me.template.supportForAgentCustomization){
            el.on('click', function(){
                var removeOverlay = function(){
                    me.modal.find(".js-editing-overlay").remove();
                };

                removeOverlay();
                var id = $(this).attr("agent-id"),
                    showShowingAgentText = $(this).attr("showing-agent"),
                    width = 340,
                    height = 240,
                    selectedAgentData = '',
                    options = {
                        "windowWidth": width,
                        "windowHeight": height,
                        "leftDistance": width/2,
                        "topDistance": height/2
                    },
                    html = Mustache.render(me.modal.find('#agent-window').html(), options);

                me.modal.find(".js-modal-content").append(html);

                var showRadioButton = me.modal.find(".js-show-showingagent"),
                    hideRadioButton = me.modal.find(".js-hide-showingagent");

                me.modal.find('.icheck').iCheck({
                    radioClass: 'iradio_flat-aero'
                });

                if (showShowingAgentText == "true"){
                    showRadioButton.prop('checked', true);
                } else {
                    hideRadioButton.prop('checked', true);
                };

                me.modal.find('.icheck').iCheck('update');
                me.modal.find(".js-agents-list > input").select2({ data: api.getViewCache("agents-data"), placeholder: "Current Agent" }).on('change', function () {
                    var id = this.value, i,
                        agents = api.getViewCache("agents");
                        obj = agents.filter(function (obj) {
                            return obj.IdAgent == id;
                        }),
                        selectedAgentData = obj[0];
                });

                me.modal.find('.js-cancel-editing').on('click', function () {
                    removeOverlay();
                });

                me.modal.find('.js-done-editing').on('click', function () {
                    var showShowingAgentText = (showRadioButton.is(":checked")) ? true : false;
                        selectedAgentData = (selectedAgentData == '') ? undefined : selectedAgentData;
                    if (Math.floor(me.template.version) == 2){
                        me.template.changeAgentLayout(me.selectedAgentLayout, me, false, "layout", selectedAgentData, id, showShowingAgentText);
                    } else {
                        me.template.changeAgentLayout(me.selectedAgentLayout, null, me, false, "layout", selectedAgentData, id, showShowingAgentText);
                    };
                    removeOverlay();
                })
            });
        }
    };

    generateBrochure.updateEditorCollection = function (options) {
        var i, obj, o;
        //check to see if we have object properties such as text1, text2 etc 
        for (i=0; i<=Object.keys(options).length; i++){
            obj = options['text'+i];
            if (obj != undefined){
                var o = this.getCollectionObject(obj.id);
                //undefined means the object doesn't exist and we need to add a new object to the textEditorCollection
                void 0 == o ? this.textEditorCollection.push(obj) : (o.words = obj.words, o.wordsPerLine = obj.wordsPerLine);
            } 
        };
    };

    generateBrochure.getCollectionObject = function(id){
        //returs the searched object or undefined if not found
        return $.grep(this.textEditorCollection, function (e) { return e.id == id })[0]; 
    };

    //IMAGE related methods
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

    generateBrochure.buildString = function(values){ 
        var i, string = '';
        for (i=0; i<values.length; i++){
           if(!(!values[i] || 0 === values[i].length)){ //checkk to see if != null && != empty
            if (i == 0 || i == 1 && string == ''){
                string += values[i];
            } else {
                string += ', '+values[i];
            }
           }
        }
        return string;
    };

    return generateBrochure;
});
