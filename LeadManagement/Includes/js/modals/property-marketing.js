//flyer documents should have the resolution of 130.2 Pixels/In
define(["uimanager", "api", "config", "mustache", "fontSpy", "ellipsis", "templateStudio"], function (UIManager, api, config, Mustache) {
    var propertyMarketing = {};

    //modal parameters
    var settings = '';
    var modalDefaults = '';

    var modalCallback = function (formData, modalComplete) {
        var me = this;
        var params = $.extend({
            "Body": propertyMarketing.templateContent,
            IsShared: "N",
            useTemplateStudio: 'N',
            IdEmailTemplateType: 25,
            "IdListing": propertyMarketing.listingData["IdListing"]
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

    //TODO: rdumitrescu see if we can define these as modalDefaults
    propertyMarketing.loadDefaultValues = function () {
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
            currentTemplateParams : '',
            currentSelectedAgent: '',
            edit: false,
            //editTextButton: '<div class="js-button-edit placeholder"><span class="text" title="Edit Text"><i class="icon-pencil"></i></span></div>',
            agentEditButton: '<div class="js-agent-editingarea brochure__editagentcover"><a class="brochure__editagentbutton"><i class="icon-user"></i></a></div>',
            editTextOverlay: '<div class="js-text-overlay text-overlay"><span class="text-button"><i class="icon-pencil"></i></span></div>',
            editAgentOverlay: '<div class="js-agent-overlay agent-overlay"><span class="agent-button"><i class="icon-user"></i></span></div>',
            flyerContent: { agentDetail: '', propertyDetail: '', multipleEdits: '' }, // multipleEdits will have inside an array which will be used to store the value of the edited text; structure [{id: 0, data: "data"},{id: 1, data: "data"}] 
            imgTemp: '',  //store current dragged image
            itemDescription: '',
            iframe: '',
            iframeBigPreview: '',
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
            documentType: 0, //2 represents Agent Print Document and we set it as default 
            template: '', //storing the current template e.g 001.js
            templateContent: '',
            templateId: '',
            thumbsWidth: 102,
            thumbsHeight: 64,
            textEditorCollection: [], //use textEditorCollection to store text array; structure [{id: 0, text: string, words: integer},{...}]
            themeIdOverride: [288, 514, 525, 170, 529, 530, 533] // id websites that need theme override -- 170 included for Olive Luxury Real Estate Demo
        };
        $.extend(me, defaults);
    };

    propertyMarketing.render = function (title, listingData, agentData, agentDataCustom, edit) {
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

        var modal = UIManager.loadModal('modal-property-marketing',
            {
                adminMode: api.getViewCache("adminMode"),
                id: agentData.IdWebsite,
                title: title,
                //documentTypes: me.documentTypes,
                //steps: me.steps,
                step: me.edit ? 2 : 1,
                //photos: me.encodeImageURL(me.listingData.Photos),
                enablePremiumBrochureProcessing: config.enablePremiumBrochureProcessing,
                edit: me.edit
            },
            modalDefaults, modalCallback, true);

        me.modal = modal;
        me.modal.modal("show");

        me.modal.on('hidden.bs.modal', function () {
            me.loadDefaultValues(); //we need to reset all the variables when the modal is closed so we can have a fresh start when modal is reopened
        });

        if (me.edit) {
            me.modal.on('shown.bs.modal', function () { //we need to wait for modal content to be shown, so we can scale the document
                me.templateId = me.editData.IdDocumentTemplate;
                me.loadTemplate();
            });
        } else {
            var count = 2,
                html = '';
            var getTemplatesThumbnail = function(name, className){
                var adminMode = api.getViewCache("adminMode");
                templateStudio.getTemplates(name, me.agentData.IdWebsite, adminMode, function(templates){
                    if (templates.length == 0){
                        //TODO: rdumitrescu remove this when tabs are generated base on template availability
                        html = '<div style="text-align: center; padding-top: 40px; font-size: 13px; font-weight: 600;">There is no template available for this category.<br>Please select another tab.</div>';
                    } else {
                        html = Mustache.render($('.js-template-thumbnail').html(), { "templates": templates });
                    };
                    me.modal.find(className).append(html);
                    count--;
                    //bind button events only after all the thumbnails have loaded
                    if (count == 0) {
                        me.modal.find(".js-select").off('click').on('click', function(){
                            me.templateId = $(this).data('id');
                            me.itemDescription = $(this).attr("subject");

                            me.modal.find(".js-step-two").attr("active-tab", 1);
                            api.setViewCache("subject", $(this).attr('subject'));
                            me.initializeStepTwo();
                            me.modal.find('#templateDetails input[name="Name"]').val(api.getViewCache("subject"));
                            return false;
                        });
                        me.modal.find(".js-preview").off('click').on('click', function(){
                            var src = $(this).attr("preview-image");
                            if (src == undefined) {
                                me.modal.find(".js-placeholder").css("z-index", 2);
                            } else {
                                me.modal.find(".js-placeholder").css("z-index", 1);
                                me.modal.find(".js-image-preview").attr("src", src);
                            };
                        });
                    }
                });
            };

            me.modal.find(".js-search").off('keyup').on('keyup', function () {
                var name = $(this).val().toLowerCase();
                me.modal.find(".js-theme h5").each(function () {
                    var id = $(this).data("id");
                    ($(this).text().toLowerCase().indexOf(name) !== -1) ? me.modal.find(".js-theme[data-id=" + id + "]").show() : me.modal.find(".js-theme[data-id=" + id + "]").hide();
                });
            });

            //getTemplatesThumbnail("agent-print", ".js-agentprint-wrapper");
            getTemplatesThumbnail("property-print", ".js-propertyprint-wrapper");
            getTemplatesThumbnail("property-email", ".js-propertyemail-wrapper");
        };
        //Tabs
        me.modal.find(".js-tab").off('click').on('click', function(){
            var //currentIframe =  modal.find('iframe:visible'),
                activeTabNumber = $(this).attr("tab-number"),
                step = me.modal.find(".js-modal-content").attr('step');

            //Step 1 
            if (step == 1){
                me.modal.find(".js-step-one").attr("active-tab", activeTabNumber);
                me.modal.find(".js-modal-content").attr("creation-method", activeTabNumber);
            } else {
            //Step 2 
                me.modal.find(".js-step-two").attr("active-tab", activeTabNumber);
                if (activeTabNumber == "2"){
                    me.iframe.find("body").attr("edit", "false");
                    var source = me.modal.find(".js-edit-iframe").contents().find('html').clone();
                    templateStudio.insertIframeContent(me.modal.find(".js-preview-big")[0], me.removeEditingTags(source));
                    me.iframeBigPreview = me.modal.find(".js-preview-big").contents();
                    me.calculatePreviewIframeScale();
                    me.rotatePage(true);
                } else {
                    me.iframe.find("body").attr("edit", "true");
                    if (me.documentType != 1) me.calculateEditIframeScale();
                    me.modal.find(".js-edit-iframe").css('height', '100%').css('height', '-=1px'); //temporary fix for Chrome bug - scrollbar is dissapearing when switching tabs
                }
            }

            var creationMethod = me.modal.find(".js-modal-content").attr('creation-method')
            switch (creationMethod){
                /*case "1":
                    me.documentType = 2;
                break;*/
                case "1":
                    me.documentType = 0;
                break;
                case "2":
                    me.documentType = 1;
                break;
            };
        });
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
            $('<img src="' + me.generateImage(me.thumbsWidth, me.thumbsWidth, me.listingData.Photos[i].Value, false, false) + '"/>');
        };
        api.getAgentsAllFields(callback);
    };

    propertyMarketing.initializeStepTwo = function(){
        var me = this;
        var backButton = me.modal.find(".js-back");

        me.loadTemplate();

        //show step 2
        me.modal.find(".js-modal-content").attr("step", 2);
        backButton.off('click').on('click', function(){
            me.modal.find(".js-modal-content").attr("step", 1);
            me.paginationCurrentPage = 1;
        });
        me.templateEmailSettings();
    };

    propertyMarketing.loadTemplate = function(){
        var me = this;

        me.contentBuiltSections = new Object();

        $.getScript('/includes/js/templates/' + me.templateId + '.js').done(function (data, textStatus, jqxhr) {
            me.template = template;

            if (me.edit) {
                //TBD later
                //if the document is too old it won't have a document version defined; in this case we always display the error panel, 'version 0'
                var documentVersion = JSON.parse(me.editData.DocumentMetaData).documentVersion,
                    version = (documentVersion == undefined) ? 0 : documentVersion;
                if (me.template.version != version) {
                    me.modal.find(".js-error-overlay").show();
                    //preloader.removeClass('active'); //hide loader overlay
                    me.modal.find(".js-preview-print").off('click').on('click', function () {
                        me.printableFlyer(me.editData.DocumentContent);
                    });
                    me.modal.find(".js-download-pdf").off('click').on('click', function () {
                        me.downloadPdf(this, false, me.editData.DocumentContent);
                    });
                } else {
                    var html = me.editData.DocumentContent; 
                    templateStudio.insertIframeContent(me.modal.find(".js-edit-iframe")[0], html);
                    me.iframe = me.modal.find(".js-edit-iframe").contents();
                    me.menuGenerate();
                    me.bindActionButtonEvent();
                    me.templateEmailSettings();
                    me.documentType = (me.editData.IdDocumentType==10) ? 0 : 1;
                    me.loadTemplateLayouts();
                }
            } else {
                //new_addData method for v2 templates - loading content with the help of mustache templates
                var body = (Math.floor(me.template.version) == 2) ? me.new_addData() : me.template.html,
                    html = me.wrapHtmlBody(body);
                templateStudio.insertIframeContent(me.modal.find(".js-edit-iframe")[0], html);
                me.iframe = me.modal.find(".js-edit-iframe").contents();
                me.menuGenerate();
                me.bindActionButtonEvent();
            };
            me.modal.find(".js-edit-iframe").one('load', function(){ //this should be triggered once
                me.iframe.find("body").addClass("js-editing");
                me.iframe.find("body").attr("edit", "true");
                if (me.documentType != 1) { 
                    me.iframe.find("body").attr("document-type", "flyer");
                } else {
                    me.iframe.find("body").attr("document-type", "newsletter");
                };
                me.bindDropEvents();
                if (me.overrideTheme) me.useSpecificTheme(me.agentData.IdWebsite);
                me.waitFontToLoad();
                //add data for old type of templates
                if(!me.edit && Math.floor(me.template.version) != 2){
                    me.loadTemplateLayouts();
                    var selector = (me.template.compatibleWithPM2) ? me.iframe : $(".js-main-table:visible");
                    me.template.addData != undefined ? me.template.addData(me, data, selector) : me.addData()
                };
                //we need to store each editable text and limit it before we start editing 
                if (Math.floor(me.template.version) == 2 || me.template.version == 1.2) {
                    me.newTextEditor(me.iframe.find(".js-new-edit"));
                };

                me.addEditingAreas();
                me.bindEditButtonEvent();
                if(Math.floor(me.template.version) == 2){
                    me.editAgentEditor();
                };
                //rotate
                if (me.edit) {
                    me.rotatePage(false);
                };
                //scale change
                if (me.documentType != 1) me.calculateEditIframeScale();
                var resizeId;
                function doneResizing(){
                    if (me.documentType != 1){
                        me.calculateEditIframeScale();
                        me.calculatePreviewIframeScale();
                    };
                };
                $(window).resize(function() {
                    clearTimeout(resizeId);
                    resizeId = setTimeout(doneResizing, 100);
                });
                //pagination
                me.documentPagination();
            });
        })
        .fail(function (jqxhr, settings, exception) {
            //preloader.removeClass('active');
            Growl.error({
                title: "Error",
                text: "Template is not available at this time"
            });
        });
    };

    propertyMarketing.loadTemplateLayouts = function () {
        var me = this;

        if (me.template.hasLayoutsInComponentsFolder) { //load layouts from components folder
            var htmlLayouts;
            $.ajax({
                url: "/includes/js/templates/components/" + me.templateId + ".txt?v=2.0.1",
                dataType: "text",
                async: false,
                success: function (data) {
                    htmlLayouts = data;
                },
                error: function () {
                    Growl.error({ title: "Error", text: "Layouts are not available at this time" });
                }
            });

            //remove previous added sections - this is used for the case when the user goes back and selects another layout
            $(".js-template-remove").remove();
            
            $("body").append(Mustache.render(htmlLayouts));
         }
    };

    propertyMarketing.new_addData = function () { //TODO:rdumitrescu replace addData with new_addData after all templates are updated to v2.0
        var me = this, html = "", innerHtml = "";

        if (me.template.render != undefined) {
            var selector = (me.template.compatibleWithPM2) ? me.iframe : $(".js-main-table:visible");
            me.loadTemplateLayouts(); //get layouts of the current template
            me.template.render(me, selector);

            html = Mustache.render($('#html-base').html(), me.contentBuiltSections);
            return html;
        }
    };

    propertyMarketing.wrapHtmlBody = function(body){
        var me = this,
            font = (me.template.fonts != undefined) ? me.font(me.template.fonts) : '',
            html = '', htmlString = '';

            $.ajax({
                url: "/includes/js/templates/components/iframe-base.txt?v=2.0.1",
                dataType: "text",
                async: false,
                success: function (data) {
                    htmlString = data;
                },
                error: function () {
                    Growl.error({ title: "Error", text: "Iframe base is not available" });
                }
            });

            var html = Mustache.render(htmlString, {
                "font": font,
                "body": body
            });

        return html;
    };

    propertyMarketing.menuGenerate = function () {
        var me = this, 
            menuPlaceholder = me.modal.find(".js-menu");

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

            //edit case, when we replace the menu with the one stored in the listign document
            if (me.edit && JSON.parse(me.editData.DocumentMetaData).menu != undefined) {
                var documentMetaData = JSON.parse(me.editData.DocumentMetaData);
                menu = me.template.menu = JSON.parse(documentMetaData.menu);
                me.agentScheme = JSON.parse(documentMetaData.agentScheme);
                me.currentTemplateParams = JSON.parse(documentMetaData.currentTemplateParams);
            };

            //add thumbnails gallery to the menu
            if (me.listingData.Photos.length > 0){
                var options = {
                    'photos': me.listingData.Photos,
                    'width': me.thumbsWidth,
                    'height': me.thumbsHeight,
                    'available': true
                };
                if (menu.image == false || menu.image == undefined){
                    options.available = false;
                    menu.image = options;
                } else {
                    $.extend(menu.image, options);
                };
            };
            menuPlaceholder.append(Mustache.render($('#property-marketing-menu').html(), menu));
            me.menuBindEvents();
        }
    };

    propertyMarketing.menuBindEvents = function(){
        var me = this;

        me.modal.find(".js-activate-suboption").on('change', function () {
            var currentOption = $(this).find("option:selected"); 
            if (currentOption.attr('available') != 'false'){
                var layout  = currentOption.attr('layout'),
                    element = currentOption.attr('element'),
                    action  = currentOption.attr('action'),
                    suboptionActive = $(".js-document-suboption[active='true']"),
                    page = currentOption.attr('page');
                
                //each section can use custom layouts defined in each template
                var selector = (me.template.compatibleWithPM2) ? me.iframe : $(".js-main-table:visible");
                var documentType = me.documentType;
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
                            me.changeThemeLayout(layout, me, false, selector);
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
                            me.template.changeThemeLayout != undefined ? me.template.changeThemeLayout(layout, me, selector) : me.changeThemeLayout(layout, selector);
                        break;
                        case "page": 
                            me.removeFloorplan(layout);
                        break;
                    } 
                };

                if (page != undefined){
                    $($(".js-arrow-navigation li")[page]).find('.js-nav').trigger('click');
                };
                me.updateMenuSettings(element, layout, action);
            }
        })
    };

    propertyMarketing.bindDropEvents = function () {
        var me = this;
        var dropzone = me.iframe.find(".js-drop-zone");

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

        me.modal.find(".js-draggable").on('dragstart', function (event) {
            me.drag(event)
        });
    };

    propertyMarketing.drag = function (event) {
        var me = this;
        me.imgTemp = $(event.currentTarget).attr('originalImage');
    };

    propertyMarketing.drop = function (event) {
        var me = this;
        var target = event.currentTarget;
        var flyer = (me.documentType == 0) ? true : false;

        //avoiding appending inside another image
        if (target.tagName === "IMG") {
            target = $(target).parent();
        };

        //empty placeholder before adding new image
        $(target).empty();

        //generate new image
        var width = $(target).width();
        var height = $(target).height();

        var url = me.generateImage(width, height, me.imgTemp, flyer, null, target);
        if (me.template.imageasbackground == true) {
            if ($(target).hasClass('js-floor-plan')) {
                $(target).append('<div originalImage="' + me.imgTemp + '" style="height: auto; width:' + width + 'px; overflow:hidden; background-size: contain; background-size: ' + width + 'px auto; background-repeat: no-repeat; background-image: url(&#39;' + url + '&#39;);"></div>');
            } else {
                $(target).append('<div originalImage="' + me.imgTemp + '" style="height: ' + height + 'px; width:' + width + 'px; overflow:hidden; background-size: contain; background-size: ' + width + 'px ' + height + 'px; background-repeat: no-repeat; background-image: url(&#39;' + url + '&#39;);"></div>');
            }
        } else {
            //rdumitrescu: review
            if (me.templateId == "219") {
                url = 'http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&W=' + width + '&H=' + height + '&ImageUrl=' + me.imgTemp + '&BestFit=true';
            }
            if ($(target).hasClass('js-floor-plan')) {
                $(target).attr('bgcolor', 'transparent').append('<img class="js-dropped-image" width="' + width + '" height="auto" originalImage="' + me.imgTemp + '" src="' + url + '"></img>');
            } else {
                $(target).attr('bgcolor', 'transparent').append('<img class="js-dropped-image" width="' + width + '" height="' + height + '" originalImage="' + me.imgTemp + '" src="' + url + '"></img>');
            }
        }
    };

    //ex updateMenuSettings
    propertyMarketing.updateMenuSettings = function(element, layout, action){//e.g agent 1 content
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

    propertyMarketing.removeEditingTags = function(source){
        source.find(".js-button-edit, .js-text-overlay, .js-agent-overlay, .js-hidden-empty").remove();
        source.find(".js-text-filtered").removeClass('is-truncated');
        source.find(".js-text-filtered").removeAttr('mandatory');
        //source.find("link[rel=stylesheet]").remove();
        source.find("body").removeClass("js-editing");
        //source.find("body").css('height', '100%');

        return source.html();
    };

    propertyMarketing.moveFirst = function (a, b) {
        //this method was designed to bring an element from an array to a certain position (in this case on the 1st position)
        //example: we want to move element #2 to the the first position in the array  [1, 2, 3] --> [2, 1, 3].
        var me = this;
        for (i = 0; i < b.length; i++) {
            if (a.AgentName == b[i].AgentName) {
                var t = b[i];      //the element to be moved
                b.splice(i, 1);    //removing from the initial position
                b.splice(0, 0, t); //moving to the 1st position
            }
        };
        me.agentDataCustom = b;
    };

    propertyMarketing.encodeImageURL = function (photos) {
        //fix to listing enhancement double encoding problem
        //lets not encode original images.-- Irina
        var temp = $.extend(true, [], photos);
        for (i = 0; i < temp.length; i++) {
            temp[i].Value = encodeURIComponent(temp[i].Value);
        }
        return temp;
    };

    propertyMarketing.bindActionButtonEvent = function () {
        var me = this;

        me.modal.find(".js-preview-print").off('click').on('click', function () { me.printableFlyer() }),
        me.modal.find(".js-download-pdf").off('click').on('click', function () { me.downloadPdf(this, false) }),
        me.modal.find(".js-view-pdf").on('click', function () { me.downloadPdf(this, true) }),
        me.modal.find(".js-save-document").off('click').on('click', function () { me.saveDocument() }),
        me.modal.find(".js-email-pdf").on('click', function () { me.emailPdf() }),
        me.modal.find(".js-share-pdf").on('click', function (e) { /*if (e.target !== this) return; me.sharePdf();*/ });
    };

    propertyMarketing.modifyTarget = function (target, targetAttr, index) {
        target.removeAttr(targetAttr);
        $(target[index]).attr(targetAttr, true);
    };

    propertyMarketing.modifySource = function (currentSource, source, sourceAttr) {
        source.removeAttr(sourceAttr);
        currentSource.attr(sourceAttr, true);
    };

    /*propertyMarketing.wrap = function (element, pagination) {
        var me = this,
            images = $(element).find('img'),
            count = images.length,
            resize = function(){
                var rectangle = element.getBoundingClientRect();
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
    };*/

    propertyMarketing.waitFontToLoad = function(){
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
                        //Growl.error({ title: "Error", text: "Failed to load font files." });
                        me.addEllipsis();
                    }
                });
            }
        } else {
            me.addEllipsis();
        }
    };

    propertyMarketing.addEllipsis = function(){
        var me = this,
            textContainer = me.iframe.find(".js-text-container"),
            textFiltered = me.iframe.find(".js-text-filtered");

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

    propertyMarketing.bindEditButtonEvent = function () {
        var me = this;

        //add editing event
        me.iframe.find(".js-edit-text").on('click', function (event) {
            var id = $(this).parent().data('id');
            $(this).attr("type") == "custom" ? me.template.textEditor(event, me, me.iframe) : me.textEditor(event, null, id);
        });

        //new editing event
        me.iframe.find(".js-text-container").on('click', function(){
            me.textEllipsisEditor($(this));
        });

        //edit agent editor
        me.editAgentEditor();
    };

    propertyMarketing.removeFloorplan = function(layout){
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

    /*propertyMarketing.showRotateButton = function () {
        var me = this;
        var button = $(".js-rotate-image");
        var fp = $(".js-multiple-page[active='true'] .js-floor-plan");

        (fp.length > 0) ? button.show() : button.hide();
        button.off('click').on('click', function () {
            if (fp.find('img').length > 0) {
                me.rotation = (me.rotation == 0) ? 270 : me.rotation - 90;
                fp.find('img').attr('style', '-webkit-transform: rotate(' + me.rotation + 'deg); -moz-transform: rotate(' + me.rotation + 'deg); -ms-transform: rotate(' + me.rotation + 'deg); -o-transform: rotate(' + me.rotation + 'deg); transform: rotate(' + me.rotation + 'deg);');
            }
        });
    };*/

    propertyMarketing.addEditingAreas = function () {
        var me = this;

        if (me.iframe.find(".js-button-edit").length == 0){
            me.iframe.find(".js-edit-text:visible").append(me.editTextOverlay);
        } 
        //for v2.0 and up
        if (me.iframe.find(".js-text-overlay").length == 0){
            me.iframe.find(".js-text-container:visible").append(me.editTextOverlay);
        };
        me.addAgentEditButtons();
    };

    propertyMarketing.addAgentEditButtons = function () {
        var me = this;

        if (me.iframe != ''){
            agentEditingArea = me.iframe.find(".js-agent-overlay");
            if (agentEditingArea.length == 0) {
                me.iframe.find(".js-edit-agent:visible").append(me.editAgentOverlay);
            }
        }
    };

    propertyMarketing.removeAgentEditButtons = function () {
        var me = this,
            agentEditingArea = me.iframe.find(".js-agent-overlay");
        if (me.Step.currentStep != 1) {
            agentEditingArea.remove();
        }
    };

    propertyMarketing.addData = function () {
        var me = this;
        var listingData = me.listingData;
        var agentData = (me.agentDataCustom != '') ? me.agentDataCustom[0] : me.agentData;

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
        if (me.documentType == 0 && words != undefined) {
            me.iframe.find(".js-property-description").html('<div class="js-edit-text edit-text" data-type="text">' + me.limitWords(data, words) + '</div>');
        } else {
            me.iframe.find(".js-property-description").html(data);
        };
        if (me.template.addAgentData != undefined && me.agentDataCustom[0] != '') {
            var selector = (me.template.compatibleWithPM2) ? me.iframe : $(".js-main-table:visible");
            me.template.addAgentData(me, 0, selector);
        } else {
            me.addAgentData(agentData);
        };
    };

    propertyMarketing.new_companyLogo = function(data, color, vertical) {
        var me = this;
        //we use png files for flyers if svg files are not available
        var url = "black" == color && "" != data.TemplateHeaderLogoDark ? data.TemplateHeaderLogoDark : data.TemplateHeaderLogo,
            url = vertical === true ? url.replace(/logos/g, "logos/vert") : url,
            svgUrl = (url == null || url == "")? "" : url.substr(0, url.lastIndexOf(".")) + ".svg";
        $('<img src="' + svgUrl + '"/>').on("load", function() {
            var pngImg = me.modal.find("img[src$='"+url+"']");
            pngImg.attr('src', svgUrl);
        });
        return url;
    };

    propertyMarketing.companyLogo = function (agentData, el, color, maxWidth, height, vertical) {
        //logo handling
        var me = this;
        var el = me.iframe.find(el).empty();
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
            if (me.documentType == 0) {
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

    propertyMarketing.addCustomDetails = function (listingData) {
        var me = this;

        me.iframe.find(".js-property-details").attr('href', listingData.SeoURL);
        me.iframe.find(".js-header-address").html(listingData.AddressDisplay);
        me.iframe.find(".js-short-address").html(listingData.Address);
        me.iframe.find(".js-property-price").html(listingData.Price);
        me.iframe.find(".js-footer2").html(listingData.AdvertiserName);
    };

    propertyMarketing.addAgentData = function (agentData) {
        var me = this, el;
        //add agent photo
        el = me.iframe.find(".js-agent-photo");
        el.empty();
        if (agentData.AgentPhoto != '') {
            var flyer = (me.documentType == 0) ? true : false;
            el.html('<img width="80" height="102" src="' + me.generateImage(80, 102, agentData.AgentPhoto, flyer) + '" source="' + agentData.AgentPhoto + '"/>');
            el.show();
        } else {
            el.hide();
        };

        //add agent name
        el = me.iframe.find($(".js-agent-name"));
        el.empty();
        if (agentData.AgentName != '' && el != undefined && agentData.AgentName != null) {
            var url = (agentData.AgentUrl != '') ? agentData.AgentUrl : '#';
            el.append(agentData.AgentName);
            el.attr("href", url);
        };

        el = me.iframe.find(".js-agent-title");
        (agentData.AgentTitle != '' && agentData.AgentTitle != null) ? el.text(agentData.AgentTitle) : el.empty();

        el = me.iframe.find(".js-agent-email");
        el.empty();
        if (agentData.AgentEmail != '' && el != undefined && agentData.AgentEmail != null) {
            el.append(agentData.AgentEmail);
        };

        el = me.iframe.find(".js-agent-phoneM");
        el.empty();
        if (agentData.AgentPhonePrimary != '' && el != undefined && agentData.AgentPhonePrimary != null) {
            el.append('M: ' + agentData.AgentPhonePrimary);
        };

        el = me.iframe.find(".js-agent-phoneO");
        el.empty();
        if (agentData.AgentPhoneOffice != '' && el != undefined && agentData.AgentPhoneOffice != null) {
            el.append('O: ' + agentData.AgentPhoneOffice);
        };

        el = me.iframe.find(".js-agent-address");
        el.empty();
        if (agentData.AgentAddressHTML != '' && el != undefined && agentData.AgentAddressHTML != null) {
            el.append(agentData.AgentAddressHTML.replace(/(&nbsp;|<([^>]+)>)/ig, ""));
        };

        el = me.iframe.find(".js-agent-website");
        el.empty();
        if (agentData.AgentUrl != '' && el != undefined && agentData.AgentUrl != null) {
            el.append(agentData.AgentUrl).attr("href", agentData.AgentUrl);
        };

        if(me.agentData.IdWebsite == "514" || me.agentData.IdWebsite == "530"){
            api.getUserDetail(function (result) {
                //console.log("result"+JSON.stringify(result));
                el = (result.FacebookUrl != "") ? me.iframe.find(".fburl").attr("href",result.FacebookUrl) : me.iframe.find($(".fburl")).hide();
                el = (result.TwitterUrl != "") ? me.iframe.find(".twitterurl").attr("href",result.TwitterUrl) : me.iframe.find(".twitterurl").hide(); 
                el = (result.LinkedInUrl != "") ? me.iframe.find(".linkedurl").attr("href",result.LinkedInUrl) : me.iframe.find(".linkedurl").hide();
                el = (result.InstagramUrl != "") ? me.iframe.find(".instaurl").attr("href",result.InstagramUrl) : me.iframe.find(".instaurl").hide();
            });
            el = me.iframe.find(".js-agent-officeAddr");
            el.empty();
            (agentData.AgentAddressHTML != '' && agentData.AgentAddressHTML != null)? el.text(agentData.AgentAddressHTML.replace(/(&nbsp;|<([^>]+)>)/ig, "")): el.remove(); 
        }
    };

    propertyMarketing.textRemoveHTMLTags = function(text, type){ //this method was introduced once we added ellipsis for all text areas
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

    propertyMarketing.textReplaceHTMLTags = function(text, type){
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

    propertyMarketing.textAddHTMLTags = function(text, type){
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

    propertyMarketing.textEllipsisEditor = function (element) {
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

        //add text modal window to the big modal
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

            me.iframe.find(".js-text-filtered[data-id='"+id+"']").attr("mandatory", false).html(html);
            removeOverlay();
        });
    };

    propertyMarketing.textEditor = function (e, undefined, id) {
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

        var removeOverlay = function(){
            me.modal.find(".js-editing-overlay").remove();
        };

        var html = Mustache.render($("#new-text-editing-box").html(), {
            'id': id,
            'content': content, 
            'type': $(e.currentTarget).parent().attr("type") == "single-row",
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

        me.modal.find('.js-done-editing').on('click', function () {
            var type = el.attr("data-type"), wordNumber;

            if (newEdit) {
                var content = me.modal.find('.js-editing-textarea').val().replace(me.regex.lineBreakToBr, "<br/>").replace(/\*/g, '•');
                var html = (o.words != '' && o.words != undefined) ?
                    me.limitWords(content, o.words - (me.occurrences(content, '<br/>', false) * o.wordsPerLine)) + me.editTextOverlay :
                    content + me.editTextOverlay;
                //ex: object = {id: 0, text: string, words: integer}
                o.text = content; //we store this to continue editing from where we left
                el.empty().html(html);
            } else {
                //TODO:rdumitrescu remove this part when all templates are updated to v2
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
                    el.empty().html(me.limitWords(content, wordNumber - (me.occurrences(content, '<br/>', false) * 6)) + me.editTextOverlay);
                } else {
                    el.empty().html(content);
                }
            };
            removeOverlay();
        });
    };

    /*propertyMarketing.removeEditBox = function (){
        var me = this;
        me.modal.find(".js-edit-box").remove();
    };*/

    propertyMarketing.occurrences = function (string, subString, allowOverlapping) {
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

    propertyMarketing.limitWords = function (textToLimit, wordLimit) {
        var finalText = "";
        var text2 = textToLimit.replace(/\s+/g, ' ');
        var text3 = text2.split(' ');
        var numberOfWords = text3.length;
        var i = 0;

        if (numberOfWords > wordLimit) {
            for (i = 0; i < wordLimit; i++)
                finalText = finalText + " " + text3[i] + " ";
             var me = this;
            if(me.templateId == "230"){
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
    propertyMarketing.emailPdf = function () {
        var me = this;
        var title = getListingTitle();
        var content = me.getBrochureContent();

        api.emailPdfBrochure({ "content": encodeURIComponent(content),
            title: title.join("-"),
            pdfsettings: JSON.stringify(propertyMarketing.template.pdfsettings), //!IMPORTANT stringify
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

    propertyMarketing.sharePdf = function () {
        var me = this;
        var title = getListingTitle();
        var content = me.getBrochureContent();

        api.sharePdfBrochure({ "content": encodeURIComponent(content),
            title: title.join("-"),
            pdfsettings: JSON.stringify(propertyMarketing.template.pdfsettings) //!IMPORTANT stringify
        }, $(".js-share-pdf > span"), $("<span/>").append("<i class='icon-spinner icon-spin'></i>"), function (response) {
            if (response.Status) {
                //TODO: BRIAN QUESTION - the link once clicked opens quickly the tab window then downloads the pdf and automatically closes the tab...
                //$(".js-share-pdf > span").html("<a href=" + response.Data + " target='_blank'><i class='icon-share-alt'></i></a>");
            } else {
               Growl.error({ title: "Error", text: "There was an error." });
            }
        });
    };
    
    propertyMarketing.downloadPdf = function (el, viewInBrowser, html) {
        var me = this,
            title = getListingTitle(),
            content = (html != undefined) ? html : me.getBrochureContent();
        
        api.processPdfBrochure({ "content": encodeURIComponent(content),
            title: title.join("-"),
            pdfsettings: JSON.stringify(propertyMarketing.template.pdfsettings) //!IMPORTANT stringify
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

    propertyMarketing.saveDocument = function () {
        //this method handles both saving a new document and updating an old one
        var me = this;

        var params = {
            'iddocumenttype': (me.documentType == 0) ? 10 : 20, //0/10 flyer ,1/20 newsletter
            'iddocumenttemplate': me.templateId,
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

    propertyMarketing.printableFlyer = function (html) {
        var me = this;
        var content = (html != undefined) ? html : me.getBrochureContent();
        var printShowingWindow = window.open("", 'printFlyer', "width=800, height=500, scrollbars=yes");
        printShowingWindow.document.write(content);
    };

    propertyMarketing.changeHeaderLayout = function (layout, documentType, selector) {
        if (documentType == 0) {
            //flyer
            var text = selector.find(".js-header-address:visible"),
                logo = selector.find(".js-header-logo:visible");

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
            var title = selector.find(".js-header-title:visible"),
                logo = selector.find(".js-header-logo:visible");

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

    propertyMarketing.changeImageLayout = function (layout, documentType, selector) {
        if (documentType == 0) {
            var smallImage = selector.find(".js-small-image");
            var mainContainerWidth = selector.width();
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

    propertyMarketing.changeTextLayout = function (layout, documentType, selector) {
        //flyer
        if (documentType == 0) {
            var text = selector.find(".js-text");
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
            var image = selector.find(".js-small-image:visible"),
                text = selector.find(".js-text-content:visible");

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

    propertyMarketing.changeAgentLayout = function (layout, documentType, selector) {
        //flyer
        if (documentType == 0) {
            var agent = selector.find(".js-agent-layout");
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
            var text = selector.find(".js-agent-details:visible"),
                photo = selector.find(".js-agent-photo:visible");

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

    propertyMarketing.changeFooterLayout = function (layout, documentType, selector) {
        var footer = selector.find(".js-footer:visible");

        switch (layout) {
            case "0":
                footer.css("text-align", "center");
                break;
            case "1":
                footer.css("text-align", "left");
                break;
        }
    };

    propertyMarketing.changeThemeLayout = function (layout) {
        var me = this;
        var backgroundModifier = me.iframe.find(".js-theme-modifier[modifier-type='background']"),
            textModifier = me.iframe.find(".js-theme-modifier[modifier-type='text']"),
            borderModifier = me.iframe.find(".js-theme-modifier[modifier-type='border']"),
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

    propertyMarketing.useSpecificTheme = function (websiteId) {
        //this method was created with the purpose of keeping a specific color for certain id websites (agentData.IdWebsite)
        var me = this, color;

        var changeColor = function () {
            me.iframe.find(".js-theme-modifier[modifier-type='background']").attr("bgcolor", color).css("background-color", color);
            me.iframe.find(".js-theme-modifier[modifier-type='text']").css("color", color);
            me.iframe.find(".js-theme-modifier[modifier-type='border']").css("border-color", color);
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

    propertyMarketing.rotatePage = function (rotate) {
        var me = this;
        var el = rotate ? me.iframeBigPreview.find('.js-rotate-page') : me.iframe.find('.js-rotate-page');

        if (el.length > 0 && rotate) {
            el.attr('style', '-webkit-transform: rotate(180deg); -moz-transform: rotate(180deg); -ms-transform: rotate(180deg); -o-transform: rotate(180deg); transform: rotate(180deg);');
        } else {
            el.attr('style', '-webkit-transform: rotate(0deg); -moz-transform: rotate(0deg); -ms-transform: rotate(0deg); -o-transform: rotate(0deg); transform: rotate(0deg);');
        }
    };

    propertyMarketing.resizeAgentImage = function () {
        var me = this;
        //we need to resize flyer agent photo when users choose to save as template
        if (me.documentType == 0) {
            var main = $(".js-final-template");

            var el = main.find(".js-agent-photo img");
            var url = 'http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&W=' + el.width() + '&H=' + el.height() + '&ImageUrl=' + el.attr("source") + '&BestFit=true';
            el.attr("src", url);
        }
    };

    propertyMarketing.templateEmailSettings = function () {
        var me = this;
        //TODO:rdumitrescu review and refactor
        var templateEmailSettings = $("#templateDetails");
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

    propertyMarketing.generateImage = function (width, height, src, flyer, persist, target) {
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

    propertyMarketing.active = function (elements, currentElement, target) {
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

    propertyMarketing.imageID = function () {
        var i = 0, id = 'js-draggable-';
        $(".js-draggable").each(function () {
            $(this).attr({
                "id": id + i
            });
            i++;
        });
    };

    propertyMarketing.font = function (font) {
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

    function getListingTitle(delimiter) {
        delimiter = delimiter || "-";
        var title = [];
        var listingData = propertyMarketing.listingData;
        title.push(listingData["AddressDisplay"] ? listingData["AddressFormatted"].replace(/\s+/g, delimiter) : "");
        title.push(listingData["AddrCity"] ? listingData["AddrCity"].replace(/\s+/g, delimiter) : "");
        title.push(listingData["AddrStateAbbr"] ? listingData["AddrStateAbbr"] : "");
        title.push(listingData["AddrZip"] ? listingData["AddrZip"] : "");

        return title;
    }

    propertyMarketing.renderSection = function (el, id, options, type) {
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
            me.bindDropEvents();
        };

        switch (type) {
            case "image":
                //me.bindDropEvents();
            break;
            case "text":
                if (el != true) { 
                    me.bindEditButtonEvent();
                    me.addEllipsis();
                }
                if (el != true) me.updateEditorCollection(options);
            break;
            case "agent":
                if (el != true) { 
                    me.editAgentEditor();
                    me.addEllipsis();
                };
            break;
            case "custom":
                if (el != true) me.bindEditButtonEvent();
            break;
            default:
                //me.bindDropEvents();
                if (el != true) {
                    me.bindEditButtonEvent();
                    me.addEllipsis();
                }
        }
    };

    //TEXT related methods
    //similar to textEditor method; textEditor should be removed and we should use this method instead TODO:rdumitrescu remove textEditor method and use this instead
    //rdumitrescu: attention! this method does not have the editor box
    propertyMarketing.newTextEditor = function(el) {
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

    propertyMarketing.getEditorText = function (options) {
        //we return the shortened text or empty and we later add the text to the collection
        var o = this.getCollectionObject(options.id)
        return (o != undefined) ? this.limitWords(o.text, options.words) : ''; //limiting text based on number of words 
    };

    propertyMarketing.editAgentEditor = function(){
        var me = this;
        var el = me.iframe.find(".js-edit-agent");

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
                    html = Mustache.render($('#agent-window').html(), options);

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

    propertyMarketing.documentPagination = function () {
        var me = this, currentPage,
            main = me.iframe.find(".js-main-table"),
            multiple = me.iframe.find(".js-multiple-page"),
            target = me.modal.find(".js-pagination");

        var pageNumber = me.template.custompreview ? me.template.pageperview * 2 : multiple.length;
        target.empty();
        if (pageNumber > 0) {
            me.modal.find(".js-step-two").attr("pagination", true);
            //current page
            currentPage = (me.paginationCurrentPage != '') ? me.paginationCurrentPage : 1;

            //generate html
            function renderControls(currentPage) {
                var html = '<ul class="js-arrow-navigation"><li><a class="js-nav left" name="previous"></a></li>';
                for (var i = 1; i <= pageNumber; i++) {
                    if (i != currentPage) {
                        html += '<li><a class="js-nav" name="select" href="#">' + i + '</a></li>';
                    } else {
                        html += '<li class="active">' + i + '</li>';
                    }
                };
                html += '<li><a class="js-nav right" name="next"></a></li></ul>';
                target.html(html);
                bindEvents();
                showCurrentSelection();
            };

            //action for each event
            function bindEvents() {
                var target = me.modal.find(".js-arrow-navigation");//rdumitrescu search for this selector in order to review functionality
                target.find('.js-nav').off('click').on('click', function (event) {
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

                    //me.showRotateButton();
                    //if(!me.template.custompreview){
                        //me.lastKnownHeight = multiple[currentPage - 1].getBoundingClientRect().height;
                        //change the wrap size
                        //me.wrap(multiple[currentPage - 1], true);
                    //}

                    // for further usage, when you go back from step 3 to step 2 we need to know where we left off
                    me.paginationCurrentPage = currentPage;

                    return false;
                });
            };

            //show selected page
            function showCurrentSelection() {
                if (me.template.custompreview){ 

                    var position = function (p){
                        main.attr("position", p);
                    };

                    me.iframe.find(".js-page").attr("active", false);
                    $(me.iframe.find(".js-page")[currentPage-1]).attr("active", true);
                    multiple.attr('active', false);
                    currentPage > me.template.pageperview ? $(multiple[1]).attr('active', true) : $(multiple[0]).attr('active', true); 
                } else {
                    multiple.attr('active', false);
                    $(multiple[currentPage - 1]).attr('active', true);
                }
            };

            renderControls(currentPage);
        } else {
            me.modal.find(".js-step-two").attr("pagination", false);
        }
    };

    propertyMarketing.calculateEditIframeScale = function(){
        var me = this,
            target = me.iframe.find(".js-main-table"), scale, origin, position,
            templateWidth = me.iframe.find(".js-main-container").width(),
            availableWidth = me.modal.find(".js-edit-iframe").parent().width() - 18 - 20; //18px is the scrollbar and 20 is the margin rquested in CLM-3126

        if (templateWidth > availableWidth){
            if (availableWidth < 900){
                scale = (availableWidth) / templateWidth;
                if (me.template.pageperview){
                    scale = scale * me.template.pageperview;
                    origin = "0 0";
                    position = absolute;
                };
            } else {
                scale = 0.7;
                origin = "0 0";
                position = 'absolute';
            };
        } else {
            if (me.template.pageperview != undefined){
                scale = 1;
                origin = "0 0";
                position = "initial"
            } else {
                scale = 0.7;
                origin = "0 0";
                position = 'absolute';
            }
        };
        var pageNumber = (me.template.pageperview != undefined) ? me.template.pageperview : 1;
        leftPosition = (availableWidth - templateWidth * scale / pageNumber) / 2;
        scale = 'scale(' + scale + ')';

        target.css({ 
            "webkitTransform": scale,
            "MozTransform": scale,
            "msTransform": scale,
            "OTransform": scale,
            "transform": scale,
            "position": position,
            "-ms-transform-origin": "0 0",
            "-webkit-transform-origin": "0 0", 
            "transform-origin": "0 0",
            "left": leftPosition + 'px'
        });
    };

    propertyMarketing.calculatePreviewIframeScale = function(){
        var me = this;

        if (me.iframeBigPreview != undefined && me.iframeBigPreview != ''){
            var target = me.iframeBigPreview.find(".js-main-table"),
                availableWidth = me.modal.find(".js-preview-big").parent().width() - 18 - 20; //18px is the scrollbar

            if (target.width() > availableWidth){
                var scale = (availableWidth) / target.width();
                scale = 'scale(' + scale + ')';
            } else {
                scale = 1;
            };
            target.css({ 
                "webkitTransform": scale,
                "MozTransform": scale,
                "msTransform": scale,
                "OTransform": scale,
                "transform": scale,
                "position": "initial",
                "-ms-transform-origin": "0 0",
                "-webkit-transform-origin": "0 0",
                "transform-origin": "0 0" 
            });
        };
    };

    propertyMarketing.getBrochureContent = function () {
        var me = this, printableHtml, scale= 1, origin = "0 0",
            source = me.modal.find(".js-edit-iframe").contents().find('html').clone();

        //we need to insert the content in the preview area and use it to create proof, etc...
        templateStudio.insertIframeContent(me.modal.find(".js-preview-big")[0], me.removeEditingTags(source)); //we need to insert the html in the preview area in order to rotate content
        me.calculatePreviewIframeScale();

        //we have 3 versions of html from the selected template editable html(with editing tags), preview html (scaled iwthout editing tags) and outgoing html (printable html without editing tags and scale)
        //editable html ---(remove edit tags, rotate)--> preview html ---(remove scale)---> printable html
        me.iframeBigPreview = me.modal.find(".js-preview-big").contents(); 
        me.rotatePage(true);

        printableHtml = me.iframeBigPreview.find('html').clone();
        scale = 'scale(' + scale + ')';
        printableHtml.find(".js-main-table").css({ 
            "webkitTransform": scale, 
            "MozTransform": scale, 
            "msTransform": scale, 
            "OTransform": scale, 
            "transform": scale, 
            "position": "initial",
            "-ms-transform-origin": origin, 
            "-webkit-transform-origin": origin, 
            "transform-origin": origin
        });

        return printableHtml.html();
    };

    propertyMarketing.updateEditorCollection = function (options) {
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

    propertyMarketing.getCollectionObject = function(id){
        //returs the searched object or undefined if not found
        return $.grep(this.textEditorCollection, function (e) { return e.id == id })[0]; 
    };

    //IMAGE related methods
    propertyMarketing.storeImages = function () {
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

    propertyMarketing.renderImage = function (size) {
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
    propertyMarketing.storeSectionToKeep = function () {
        var me = this;

        if (me.iframe != ''){
            var x = [], i = 0;

            var section = me.iframe.find(".js-keep-section:visible")
            section.each(function () {
                x[i] = { id: $(this).data('id'), html: this.outerHTML };
                i += 1;
            });

            me.keptSections = x;
        }
    };

    propertyMarketing.addSectionToKeep = function () {
        var me = this;
        if (me.iframe != ''){
            var i;
            for (i = 0; i < me.keptSections.length; i++) {
                me.iframe.find(".js-keep-section:visible[data-id=" + i + "]").replaceWith(me.keptSections[i].html);
            };
            me.bindEditButtonEvent();
        }
    };

    propertyMarketing.buildString = function(values){ 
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

    return propertyMarketing;
});