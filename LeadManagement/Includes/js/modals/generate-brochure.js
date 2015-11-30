define(["uimanager", "api", "config", "mustache"], function (UIManager, api, config, Mustache) {
    var generateBrochure = {};

    generateBrochure.documentTypes = [{ Title: "Print Marketing", Subtitle: "Property Flyer, Brochure, Postcards" },
                                      //{ Title: "Property Brochure", Subtitle: "Folding Print" },
                                      { Title: "Email Marketing", Subtitle: "Property Campaign, HTML Newsletter"}];

    generateBrochure.menu = [{ option: "Header", class: "option-header" },
                             { option: "Image", class: "option-images" },
                             { option: "Text", class: "option-text" },
                             { option: "Agent", class: "option-agent" },
                             { option: "Footer", class: "option-footer"},
                             { option: "Theme",  class: "option-theme"}];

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
    generateBrochure.themeIdOverride = [288];// id websites that need theme override
    generateBrochure.overrideTheme = false;
    generateBrochure.rotation = 0;
    generateBrochure.menuOptions = '';
    generateBrochure.modal = '';
    generateBrochure.cachedImages = '';
    //similar to multipleEdits; this stores all type of text (it's not limited only to property description); structure [{id: 0, data: "data"},{id: 1, data: "data"}]
    generateBrochure.textEditorStorage = '';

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
            { title: 'Generate Template',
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

    generateBrochure.encodeImageURL = function (photos){
        for (i=0; i<photos.length; i++){
            photos[i].Value = encodeURIComponent(photos[i].Value);
        }
        return photos;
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

    generateBrochure.privateTemplates = function (){
        var me = this;
        var subtype = $(".js-select-type");

        subtype.each(function(index) {
            if ($(this).attr("private") != undefined && $(this).attr("private") != me.agentData.IdWebsite){
                $(this).hide();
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
                me.triggerMenuClick(1);
            }
            if ((me.StepTwo.enableNext == true && me.Step.currentStep == 1)) {
                me.triggerMenuClick(2);
            }
        });

        //select one document
        subtype.on('click', function (event) {
            var url = "/includes/js/templates/",
                id = event.currentTarget.id;
            //get layout templates for the selected id
            me.getLayouts(id); 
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

            //load template with AJAX
            $.getScript(url + id + '.js')
                .done(function (data, textStatus, jqxhr) {
                    me.template = template;
                })
                .fail(function (jqxhr, settings, exception) {
                    console.log("file not loaded");
                });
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
        var me = this;
        //only for flyers, document type 0
        if (me.StepOne.selectedDocumentType == "0"){
            var main = $(".js-main-table:visible");
            var multiple = $(".js-multiple-page:visible");
            var container = $(".js-main-container");

            var width = parseInt(container.attr("width"));
            var scale = 'scale(' + $(".js-size-wrapper:visible").width() / width + ')';
            main.css({"webkitTransform": scale, "MozTransform": scale, "msTransform": scale, "OTransform": scale, "transform": scale });
        }
    };

    generateBrochure.wrap = function (element, pagination) {
        //TODO:rdumitrescu improve this method
        var me = this;

        var rectangle = element.getBoundingClientRect();
        /* the element "js-size-wrapper" was created with the purpose of keeping 
        the scaled template center aligned and fit it in the main container */
        $(".js-size-wrapper:visible").css({
            "height": rectangle.height
        });
        // for flyers with multiple pages
        if (!pagination){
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
                $(".js-size-wrapper:visible").css({
                    "height": value
                });
            }
        }
        if (me.lastKnownHeight != '' && me.Step.currentStep == 1){
            $(".js-size-wrapper:visible").css({
                "height": me.lastKnownHeight
            });
        }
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

        if (newMenu){

            var options = { sections: me.template.sections };
            var html = Mustache.render($('#brochure-menu').html(), options);
        } else {
            for (i=0; i < me.themeIdOverride.length; i++){
                me.overrideTheme = (me.themeIdOverride[i] == me.agentData.IdWebsite) ? true : false;
            };
            
            var html = '', i, j;

        for (i = 0; i < layouts.length; i++) {
            html += '<ul class="document-suboption js-document-suboption"';
            html += (i == 0) ? ' active="true">' : '>';
            html += '<li class="title">Layouts:</li>';
            if (layouts[i].layouts != '') {
                if (me.agentDataCustom.length < 2 && me.template.multipleagents == true && layouts[i].name == "agent"){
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
            if (layouts[i].contentheader != '' && layouts[i].contentheader != undefined){
                html += '<li class="title">Content:</li>';
                for (j = 0; j < layouts[i].contentheader.length; j++) {
                    var active = (j == 0) ? 'active="true"' : '';
                    html += '<li><a class="js-activate-suboption" layout="' + j + '" element="' + layouts[i].name + '"' + active + '>' + layouts[i].contentheader[j].name + '</a></li>';
                };       
            };
            html += (layouts[i].name == "agent" && layouts[i].content != undefined) ?
            '<li class="title">Content:</li>' +
            '<li><a class="js-agent-content" layout="0" active="true">'+ layouts[i].content[0].name +'</a></li>' +
            '<li><a class="js-agent-content" layout="1">'+ layouts[i].content[1].name +'</a></li>' : '';
            if (layouts[i].name == "agent" && me.agentDataCustom != ''){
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
    generateBrochure.checkAgentData = function(multipleagents){

        var me = this;
        var main = $(".js-main-table:visible");

        var len = (me.agentDataCustom).length;
        //len = (len > 2)?2:len;
        var _left=false,_right=false,_agent=false;
        console.log(len+"..."+multipleagents );

        //check agentname and currentuser name match
           for(var i = 0; i < len; i++ ){
                console.log(me.agentData.AgentName +"=="+ me.agentDataCustom[i].AgentName);
                if(me.agentData.AgentName == me.agentDataCustom[i].AgentName)
                {
                    _agent = true;
                     break;
                }
            }
        
        console.log("._agent"+_agent );
        //check if multiple agent is set true
         for(var j = 0; j < len; j++ ){

          if(multipleagents){ //multipleagent true

            if(_agent){ //compare agent false

                if(me.agentData.AgentName == me.agentDataCustom[j].AgentName)
                {

                    if(!_left){

                    _left=true;
                   if(main.find(".js-left-agent"))
                     me.generateAgentValue(main.find(".js-left-agent") , me.agentDataCustom[j]);
                   else
                     me.generateAgentValue("undefined" , me.agentDataCustom[j]);

                 }

                }else{

                    if(!_right){

                    _right=true;
                   if(main.find(".js-right-agent"))
                     me.generateAgentValue(main.find(".js-right-agent") , me.agentDataCustom[j]);
                   else
                     me.generateAgentValue("undefined" , me.agentDataCustom[j]);

                 }

                }


            }else{ //compare agent false

                 if(!_left){

                    _left=true;
                   if(main.find(".js-left-agent"))
                     me.generateAgentValue(main.find(".js-left-agent") , me.agentDataCustom[j]);
                   else
                     me.generateAgentValue("undefined" , me.agentDataCustom[j]);

                 }else if(!_right){

                    _right=true;
                   if(main.find(".js-right-agent"))
                     me.generateAgentValue(main.find(".js-right-agent") , me.agentDataCustom[j]);
                   else
                     me.generateAgentValue("undefined" , me.agentDataCustom[j]);

                 }

           } 

          }else{//multipleagent false

             if(_agent){ //compare agent false

                if(me.agentData.AgentName == me.agentDataCustom[j].AgentName)
                {

                 me.generateAgentValue("undefined" , me.agentDataCustom[j]);
                 break;

                }
             }
             else{

                me.generateAgentValue("undefined" , me.agentDataCustom[0]);
                 break;

             }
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
                        me.template.changeTextLayout(layout, documentType, me) : me.changeTextLayout(layout, documentType) ;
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
            } else if (n == 3){
                switch (parseInt($(this).attr("layout"))){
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




     generateBrochure.generateAgentValue = function(mainEl, data){
        var me = this;
        console.log("generateAgentValue >>"+mainEl);
        mainEl = (mainEl == "undefined") ? $(".js-main-table:visible") : mainEl;

        el = mainEl.find($(".js-agent-photo"));
         (data.AgentPhoto != '') ? el.empty().attr("width", 90).html("<img src='" + me.generateImage(80, 102, data.AgentPhoto) + "'/>") : el.empty().attr("width", 0);
        el = mainEl.find(".photo");
        (data.AgentPhoto != '') ? el.empty().attr("width", 90).html("<img src='" + me.generateImage(80, 102, data.AgentPhoto) + "'/>") : el.empty().attr("width", 0);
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
        $($(".js-preview-area")[me.StepOne.selectedDocumentType]).attr('active', true);

        //add data to the template 
        if (!me.StepTwo.visited) {
            if (me.template.documenttype == "flyer" || me.template.documenttype == "newsletter") {
                //load html structure
                $(".js-html-template").empty().append(me.template.html);
            }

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

    generateBrochure.bindEditButtonEvent = function(){
        var me = this;

        //add editing event
        $(".js-edit-text").on('click', function (event) {
            var id = $(this).parent().data('id');
            $(this).attr("type") == "custom" ? me.template.textEditor(event, me) : me.textEditor(event, null, id);
        });
    };

    generateBrochure.bindDropEvents = function (){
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

    generateBrochure.showRotateButton = function(){
        var me = this;
        var button = $(".js-rotate-image");
        var fp = $(".js-multiple-page[active='true'] .js-floor-plan");

        (fp.length > 0) ? button.show() : button.hide();
        button.off('click').on('click', function(){
            if (fp.find('img').length > 0){
                me.rotation = (me.rotation == 0) ? 270 : me.rotation - 90;
                fp.attr('style', '-webkit-transform: rotate('+me.rotation+'deg); -moz-transform: rotate('+me.rotation+'deg); -ms-transform: rotate('+me.rotation+'deg); -o-transform: rotate('+me.rotation+'deg); transform: rotate('+me.rotation+'deg);');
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
        if (pageNumber > 0){
            //current page
            var currentPage = (me.paginationCurrentPage != '') ? me.paginationCurrentPage : 1;    

            //generate html
            var renderControls = function(currentPage) {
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
            var bindEvents = function(){
                var target = $(".js-arrow-navigation");
                target.find('.js-nav').on('click', function(event){
                    switch(event.currentTarget.name){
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
            var showCurrentSelection = function (){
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
        if (me.template.addAgentData != undefined && me.agentDataCustom[0] != '') {
            me.template.addAgentData(me, 0);
        } else {
            me.addAgentData(agentData);
        };
        me.addCustomDetails(listingData);

        //add property description
        var data = listingData.CommentsLong.replace(/<\/?[^>]+(>|$)/g, "");
        this.flyerContent.propertyDetail = data;

        //limit the description words number 
        if (me.StepOne.currentDocument == 0 && me.template.layouts[2].layouts[0].wordsnumber != undefined) {
            main.find($(".js-property-description")).html('<div class="js-edit-text edit-text" data-type="text">' +
                                                                me.limitWords(data, me.template.layouts[2].layouts[0].wordsnumber) +
                                                          '</div>');
        } else {
            main.find($(".js-property-description")).html(data);
        };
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
                link.empty().append('<img src="' + svgPath + '" height="'+ h +'"/>');
                el.find('img').on("error", function(){
                    //load the png file if the svg file is not available
                    el.find('img').attr("src", url);
                });
                //we are trying to keep the logo at max-height at 100px and max-width at maxWidth parameter value
                if (maxWidth != undefined){
                    el.find('img').load(function () {
                        if ($(this).width() > parseInt(maxWidth)){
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
            el.html('<img width="80px" height="102px" src="' + me.generateImage(80, 102, agentData.AgentPhoto, flyer) + '" source="' + agentData.AgentPhoto +'"/>');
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

        if (newEdit){
            //this should be used instead of the old functionality
            var object = ($.grep(me.textEditorStorage , function(e){ return e.id == p.data('id') }))[0];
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

            if (newEdit){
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
            blue      = '#002B5E',
            burgundy  = '#791029',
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

        var changeColor = function(){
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
            /*case "1":
                target.attr("document-type", "brochure");
                break;*/
            case "2":
                target.append(source);
                target.attr("document-type", "newsletter");
                break;
        };
        this.removeHidden();
        this.templateEmailSettings();
        this.template.generateTemplateContent != undefined ? this.template.generateTemplateContent(this) : this.generateTemplateContent();
        this.addEditTags();
        //this.addKerning(target);
    };

    generateBrochure.resizeAgentImage = function () {
        var me = this;
        //we need to resize flyer agent photo when users choose to save as template
        if (me.StepOne.currentDocument == 0){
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
                me.generateImage(smallImageWidth, smallImageHeight, source.find($(this)).attr("originalImage"), flyer);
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

    generateBrochure.generateImage = function (width, height, src, flyer) {
        //flyer needs to have bigger images (2 x original size)
        if (flyer) {
            width += width;
            height += height;
        };
        url = 'http://gimagesr.gabriels.net/RENO/ImageReader.aspx?IDListing=CRM&W=' + width + '&H=' + height + '&ImageUrl=' + src + '&BestFit=true';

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

        me.generateImage(width, height, me.imgTemp, flyer);
        if (me.template.imageasbackground == true){
            $(target).append('<div originalImage="' + me.imgTemp + '" style="height: '+ height +'px; width:'+ width +'px; overflow:hidden; background-size: contain; background-size: '+ width +'px '+ height +'px; background-repeat: no-repeat; background-image: url(&#39;' + url + '&#39;);"></div>');
        } else {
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
        //the fonts in base 64 will be moved in separate files and requested only for the desired files
        var content = '';
        var html = $(".js-main-table:visible").html();
        content = '' +
        '<html>' +
            '<head>' +
                '<link href="http://fonts.googleapis.com/css?family=Open+Sans:400italic,700italic,400,700" rel="stylesheet" type="text/css">' +
                '<style type="text/css">' +
                    'table {font-family: "Open Sans", Helvetica, Garamond, sans-serif}' +
                    'body {margin:0px; padding: 0px;}' +
                    '@font-face { font-family: "BentonSans-Book"; ' + 
                    'src: url(data:font/truetype;base64,AAEAAAAPAIAAAwBwRkZUTVJH4rEAAIhIAAAAHEdERUYENALqAABk5AAAADhHUE9TBa7REwAAaUwAAB78R1NVQqe/39gAAGUcAAAELk9TLzJ80EKHAAABeAAAAGBjbWFw2cLzNAAABjQAAAMkZ2FzcP//AAMAAGTcAAAACGdseWaZQWDfAAALiAAAT6hoZWFkCNf9HAAAAPwAAAA2aGhlYQlABUsAAAE0AAAAJGhtdHhqWkHeAAAB2AAABFxsb2Nhf1CTpAAACVgAAAIwbWF4cAFgAEkAAAFYAAAAIG5hbWVjsfRcAABbMAAABbtwb3N0UA/j3gAAYOwAAAPuAAEAAAABAEHYurpMXw889QALA+gAAAAA0nnchAAAAADSedyE/6D/MwUlA7sAAAAIAAIAAAAAAAAAAQAAA7D/AADIBWP/oP/QBSUAAQAAAAAAAAAAAAAAAAAAARcAAQAAARcARgAHAAAAAAACAAAAAQABAAAAQAAAAAAAAAACAcYBkAAFAAQCigJYAAAASwKKAlgAAAFeADIA4QAAAgAFAwAAAAIABIAAAK9QACBKAAAAAAAAAABGQkkAAEAAIPsCAxP/KwDIA7ABACAAAAEAAAAAAg8C5AAAACAAAwDiAAAAAAAAAU0AAADiAAABOQByAZUAUgLEACwChwA7A8oAPgLRACgA6QBSAY0APwGNADUB/AAuAnwAQgEMAFsBZQBCAQwAWwIlABcCjQA3AbAAPAJLADACTwAeAl4AIQJGACcCYwA3AiUAMgJfACgCYwAtAQ8AXAEPAFwCfAAzAnwAQQJ8ADkCGwAnA2QAMQKhACQCrQBfArsAOwLFAF8CXABfAjUAXwLTADsC3ABfARkAaQHyABsCnABfAjUAXwNnAF8C5wBfAuYAOwKDAF8C5gA7Ap8AXwKJADoCaQAiAssAWAKTACQDnQAoApEAIAJqABkCbwAqAYUAWAIfABQBhQAvAnwAQwH0AAAB9ACRAiMAMAJRAFACEwAyAlEAMwIiADIBSgAbAjQAFgJFAFAA8ABUAPAAAwISAFAA8ABWA5EAUAJFAFACQQAyAlEAUAJRADMBiwBQAfoAKwFtABgCRQBLAf0AGgLrABsB/wAfAg8ACwH6ACkBfAAjAVkAiwF8ACoCfABIATkAcAIUADICYQAfAmgAGgFZAIsCEgA2AfoAfgNfADIBnwAzAgoALQIjACoB9AB8AZMAPANbABsBvgBDAb4AOQH0AKkCSgBQAmsAPgENAFsB9AB/AV0ATwGtACwCCgA6A6cAYQPOAGEDwgA5AhsANAKhACQCoQAkAqEAJAKhACQCoQAkAqEAJAPkABsCuwA7AlwAXwJcAF8CXABfAlwAXwEZ//EBGQBpARn/8QEZAA0CxQAMAucAXwLmADsC5gA7AuYAOwLmADsC5gA7AnwAaALmADsCywBYAssAWALLAFgCywBYAmoAGQKHAF8CZQBQAiMAMAIjADACIwAwAiMAMAIjADACIwAwA34AMAIVADICIgAyAiIAMgIiADICIgAyAPD/3wDwAFYA8P/dAPD/+QJBADICRQBQAkEAMgJBADICQQAyAkEAMgJBADICfABCAkEAMgJFAEsCRQBLAkUASwJFAEsCDwALAlEAUAIPAAsA8ABWAjUACgEoABUEXwA7A7IAMgKJADoB+gArAmoAGQJvACoB+gApAU3/oAH+AGQB/gBjAfQAZAH0ANACHACzAfQAnAH4AF4B+QBSAj4AGwFFAAACigBHAoMAQwOcAEMBDABbAQwAWwEMAFsBxQBbAcUAWwHFAFsCLAAxAiwAOQHPAHIDJABbBWMAPgFEAC0BRAA6AdL/8QLNABUDbAAeAnwAQgJCABoDWwAbAlUAQQJxABsCfAAzAnwAOQAAAAAC+AAKAj4AGwI+ABsDWwAbA1sAGwJxABsCPgAbAooANwKKAJUCigBQAooAOwKKADwCigBKAooATAKKAGQCigA/AooAQQKKAEgCigBIAooAbwKKAEgCigBIAooAOgKKAEACigA/AooAbQKK//kCigA2AooALAKKAEQCigAcA9QATQFFAHcBRQB3AUUAdwFFAHcBRQAaAUUAEQKKAHUBRQB3AooASgAAAAMAAAADAAAAHAABAAAAAAIeAAMAAQAAABwABAICAAAAUABAAAUAEAAAAH4AowCrAP8BMQFCAVMBYQF4AX4BkgLHAskC3QOUA7wgByAUIBogHiAiICYgMCA6IEQgrCEiIgYiEiIVIhoiHiJIImAiZSXK+P/7Av//AAAAAAAgAKAApQCtATEBQQFSAWABeAF9AZICxgLJAtgDlAO8IAcgEiAYIBwgICAmIDAgOSBEIKwhIiIGIhIiFSIZIh4iSCJgImQlyvj/+wH//wAA/+MAAP/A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AAAAAAAEAA8BoAABAAAAAAAFAAsByAABAAAAAAAGAA8B9AABAAAAAAAHADcCdAABAAAAAAAIABQC1gABAAAAAAAJAA8DCwABAAAAAAALABkDTwABAAAAAAAMACEDrQABAAAAAAAOABkEAwABAAAAAAAQAAoEMwABAAAAAAARAAQESAADAAEECQAAAH4AAAADAAEECQABAB4AwAADAAEECQACAA4A8AADAAEECQADAE4BCAADAAEECQAEAB4BgAADAAEECQAFABYBsAADAAEECQAGAB4B1AADAAEECQAHAG4CBAADAAEECQAIACgCrAADAAEECQAJAB4C6wADAAEECQALADIDGwADAAEECQAMAEIDaQADAAEECQAOADIDzwADAAEECQAQABQEHQADAAEECQARAAgEPgBDAG8AcAB5AHIAaQBnAGgAdAAgACgAYwApACAAVABoAGUAIABGAG8AbgB0ACAAQgB1AHIAZQBhAHUALAAgAEkAbgBjAC4ALAAgADIAMAAwADgALgAgAEEAbABsACAAcgBpAGcAaAB0AHMAIAByAGUAcwBlAHIAdgBlAGQALgAAQ29weXJpZ2h0IChjKSBUaGUgRm9udCBCdXJlYXUsIEluYy4sIDIwMDguIEFsbCByaWdodHMgcmVzZXJ2ZWQuAABCAGUAbgB0AG8AbgBTAGEAbgBzACAAQgBvAG8AawAAQmVudG9uU2FucyBCb29rAABSAGUAZwB1AGwAYQByAABSZWd1bGFyAABGAG8AbgB0ACAAQgB1AHIAZQBhAHUAIABJAG4AYwAuADoAIABCAGUAbgB0AG8AbgBTAGEAbgBzACAAQgBvAG8AawA6ACAAMgAwADAANwAARm9udCBCdXJlYXUgSW5jLjogQmVudG9uU2FucyBCb29rOiAyMDA3AABCAGUAbgB0AG8AbgBTAGEAbgBzAC0AQgBvAG8AawAAQmVudG9uU2Fucy1Cb29rAABWAGUAcgBzAGkAbwBuACAAMQAuADAAAFZlcnNpb24gMS4wAABCAGUAbgB0AG8AbgBTAGEAbgBzAC0AQgBvAG8AawAAQmVudG9uU2Fucy1Cb29rAABCAGUAbgB0AG8AbgBTAGEAbgBzAC0AQgBvAG8AawAgAGkAcwAgAGEAIAB0AHIAYQBkAGUAbQBhAHIAawAgAG8AZgAgAFQAaABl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AEQA0gEMAQYBDQESARMBFAD/AQ8BDgEWAPUA+QD6APsA/AD9AP4BEAERAQQBAwEFAGoAeAEHAQkBCgEVAQEBAgELAAMA1ADTAQgBAAATABcAGAAZABoAGwAcAA4A5gCVALUAIAAfACEABwBjAOQAZABlAMgABgAIABEADwAdAB4ACwAMAA0AdQASAAIAEQADAAMAAAAGAAgAAQALAA8ABAARABMACQAXACEADABEAEQAFwBSAFIAGABjAGUAGQB1AHUAHACVAJUAHQC1ALUAHgDIAMgAHwDSANQAIADkAOQAIwDmAOYAJAD1APUAJQD5ARYAJgABADAABgASABgAHgAkACgALAACAHcA9gACAHAA9wACAHEA+AABABQAAQAVAAEAFgABAAYAFAAVABYA9gD3APgAAgAMAAMAdwBwAHEAAQADABQAFQAWAAEAtgAEAA4ATABiAHgABgAOABYAHgAmAC4ANgB6AAMAEgAXAHoAAwDjABcAewADABIAFQB7AAMAEgBwAHsAAwDjABUAewADAOMAcAACAAYADgB8AAMAEgAXAHwAAwDjABcAAgAGAA4AfAADABIAFwB8AAMA4wAXAAYADgAWAB4AJgAuADYAegADABIAFwB6AAMA4wAXAHsAAwASABUAewADABIAcAB7AAMA4wAVAHsAAwDjAHAAAQAEABQAFgBxAHcAAQA+AAEACAAGAA4AFgAeACQAKgAwAPIAAwBJAEwA8QADAEkATwD0AAIATQDzAAIASQDwAAIATwDvAAIATAABAAEASQABAAYAJgABAAIARABSAAIATgAkANIBDAEGAQ0BEgETARQA/wEPAQ4BFgD1APYA9wD4APkA+gD7APwA/QD+ARABEQEEAQMBBQEHAQkBCgEVAQEBAgELANMBCAEAAAEAJAADAAYABwAIAAsADAANAA4ADwARABIAEwAUABUAFgAXABgAGQAaABsAHAAdAB4AHwAgACEAYwBkAGUAdQCVALUAyADUAOQA5gACAE4AJAADANQAEwAUABUAFgAXABgAGQAaABsAHAAOAOYAlQC1ACAAHwAhAAcAYwDkAGQAZQDIAAYACAARAA8AHQAeAAsADAANAHUAEgACAAIA0gDTAAAA9QEWAAIAAAABAAAACgAeACwAAWxhdG4ACAAEAAAAAP//AAEAAAABa2VybgAIAAAAAQAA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//YANv/2ADf/4gA4//YAOf/iADr/4QA7/94APP/rAD3/7AA//+IAQP/2AEb/9gBH//YASP/2AEr/9gBS//YAVP/2AFb/7ABb//YAXf/2AGD/9gCE/9AAwf/2AML/9gDf/+wAKwAM/+wAD//OABH/zgAS/8QAJP/YAC3/1QA2//YAN//SADj/9wA5/9kAOv/jADv/zwA8/80APf/lAD//xABA/+wARP/2AEb/9gBH//cASP/2AEr/9gBQ//YAUf/2AFL/9gBT//YAVP/3AFX/9gBW//YAWP/2AFn/9wBa//cAW//sAFz/9wBd//YAYP/sAIT/wwCk//YAwv/2ANb/7ADX/+wA2f/sANr/7ADf/84AJQAQ/+IAJv/bACr/2wAy/9sANP/bADb/7QA4//YAOf/2ADr/9gA8//YARP/2AEb/5QBH/+UASP/lAEr/9gBQ//YAUf/2AFL/5QBT//YAVP/lAFX/9gBW/+0AV//2AFj/9gBZ/9kAWv/ZAFv/7ABc/9kAXf/2AGv/4gCE//8ApP/2AMH/2wDC/+UA1P/iANX/4gDh/+IAMwAD/+IABP/2AA//nAAQ/9gAEf+cABL/pgAd/8QAHv/EACP/2AAk/6wAJv/cACr/3AAt/2MAMv/cADT/3AA2/+UAOf/3ADr/9wA7/+wAPP/3AD3/7wBE/7EARv+xAEf/sQBI/7EASv+wAFD/xABR/8QAUv+xAFP/xABU/7EAVf/EAFb/sQBX/+IAWP/EAFn/xwBa/8cAW/+mAFz/xwBd/58Aa//YAHn/yACE/2YApP+xAMH/3ADC/7EA1P/YANX/2ADf/5wA4f/YAOL/yAAZAAz/9gAP//YAEf/2ABL/7AAk//YALf/9ADf/4gA4//YAOf/pADr/8gA7/+gAPP/oAD3/9gA//84AQP/2AFn/9gBa//YAXP/1AGD/9gCE/+0A1v/2ANf/9gDZ//YA2v/2AN//9gAIAA//7AAR/+wAEv/sACT/9gAt/+wAVv/2AIT/6QDf/+wAMAAD//YADf/iABD/2AAi//YAI//sACb/1wAq/9cAMv/XADT/1wA2/+wAN//sADj/7AA5/+UAOv/tADz/7AA//+wARP/2AEb/4gBH/+IASP/iAEn/9gBS/+IAVP/iAFb/7QBX//YAWP/9AFn/zgBa/84AXP/OAGn/4gBr/+wAb//2AKT/9gDB/9cAwv/iANH/9gDU/9gA1f/YANb/4gDX//YA2f/iANr/9gDc/+wA4f/sAOj/9gDq//YA7//2APD/9gA4AAP/2AAF/5wACv+cAAz/7AAN/34AEP+6ACL/2AAj/+wAJv/bACr/2wAy/9sANP/bADb/5gA3/8EAOP/YADn/ygA6/9QAPP+4AD//nABA/+wARAABAEb/3ABH/94ASP/cAEn/4gBS/9wAVP/eAFb/7wBX/+wAWf+sAFr/rABc/6wAYP/sAGn/fgBr/+wAb//iAHD/qgBx/6oAd/+qAKQAAQDB/9sAwv/cANH/4gDU/7oA1f+6ANb/nADX/5wA2f+cANr/nADc/8QA4f/sAOX/OADo/+IA6v/iAO//4gDw/+IAKgAM/+wAD//OABH/zgAS/8QAJP/YAC3/1QA2//YAN//SADj/9wA5/9gAOv/iADv/0AA8/80APf/lAD//xABA/+wARP/2AEb/9gBH//cASP/2AFD/9gBR//YAUv/2AFP/9gBU//cAVf/2AFb/9gBY//YAWf/2AFr/9gBb/+wAXP/2AF3/9gBg/+wAhP/DAKT/9gDC//YA1v/sANf/7ADZ/+wA2v/sAN//zgAtAAP/9gAM//YAD/9qABD/2AAR/2oAEv+SACT/sAAt/18ANv/tADf/7AA4/+wAOf/tADr/9gA7/84APP/sAD3/7AA///YAQP/2AET/2wBG/8gAR//KAEj/yABK/9EAUP/sAFH/7ABS/8gAU//sAFT/ygBV/+wAVv/ZAFj/7ABZ//cAWv/3AFv/7ABc//cAXf/sAGD/9gBr/+IAhP9rAKT/2wDC/8gA1P/YANX/2ADf/2oA4f/iACoADP/sAA//2AAR/9gAEv/EACT/2AAt/9UANv/2ADf/0gA4//cAOf/YADr/4gA7/9AAPP/NAD3/5QA//8QAQP/sAET/9gBG//YAR//3AEj/9gBQ//YAUf/2AFL/9gBT//YAVP/3AFX/9gBW//YAWP/2AFn/9gBa//YAW//sAFz/9wBd//YAYP/sAIT/wwCk//YAwv/2ANb/7ADX/+wA2f/sANr/7ADf/9gAJwAk//YAJv/2ACr/9gAt/+wAMv/2ADT/9gA2//YAN//sADj/7AA5/+MAOv/sADv/7AA8/+IAPf/2AD//4gBE//YARv/iAEf/4wBI/+IASv/sAFD/7ABR/+wAUv/iAFP/7ABU/+MAVf/sAFb/7ABY/+wAWf/sAFr/7ABb/+wAXP/sAF3/9gCE//UApP/2AMH/9gDC/+IA1//2ANr/9gAnAA//7AAR/+wAEv/sACT/6wAm//YAKv/2AC3//QAvAAMAMv/2ADT/9gA2//YAN//SADj/7QA5/9kAOv/jADv/3wA8/9cAPf/mAD//4gBE//YARv/2AEf/9wBI//YASv/2AFL/9gBU//cAVv/2AFn/7ABa/+wAW//2AFz/7ABd//YAhP/mAKT/9gDB//YAwv/2ANb/9gDZ//YA3//sAC8AA//iAA//iAAQ/5wAEf+IABL/sAAd/7AAHv+wACP/2AAk/6YAJv/SACr/0gAt/5EAMv/SADT/0gA2/9IAO//2AET/fwBG/3cAR/93AEj/dwBK/3cAUP94AFH/eABS/3cAU/94AFT/dwBV/3gAVv94AFf/7ABY/3gAWf+MAFr/iwBb/4gAXP+MAF3/gQBr/8QAef/OAIT/dACk/38Awf/SAML/dwDU/5wA1f+cANz/2ADf/4gA4f/EAOL/zgAqAA//4gAR/+IAEv/iAB3/9gAe//YAJP/jACb/9wAq//cALf/YADL/9wA0//cANv/tADn/9wA6//cAO//2ADz/9wA9/+0ARP/vAEb/7QBH/+8ASP/tAEn/9gBK//YAUv/tAFT/7wBW//YAV//3AFv/7QBd/+wAa//2AG//9gCE/8UApP/vAMH/9wDC/+0A0f/2AN//4gDh//YA6P/2AOr/9gDv//YA8P/2ADoAA//iAA//nAAQ/7oAEf+cABL/nAAd/8QAHv/EACP/7AAk/8QAJv/YACr/2AAt/6UAMv/YADT/2AA2/9gAOP/3ADv/9gA9//YARP+wAEb/nwBH/58ASP+fAEn/4gBK/6YATP/sAE3/7ABQ/8QAUf/EAFL/nwBT/8QAVP+fAFX/xABW/7oAV//sAFj/xABZ/9EAWv/RAFv/ugBc/9EAXf+wAGv/zgBv/+IAef/sAIT/nwCk/7AAwf/YAML/nwDR/+IA1P+6ANX/ugDc/+IA3/+cAOH/zgDi/+wA6P/iAOr/4gDv/+IA8P/iADoAA//iAA//nAAQ/8QAEf+cABL/nAAd/84AHv/OACP/7AAk/84AJv/iACr/4gAt/68AMv/iADT/4gA2/+IAOP/3ADv/9gA9//YARP/OAEb/ugBH/7sASP+6AEn/7ABK/8QATP/2AE3/9gBQ/9gAUf/YAFL/ugBT/9gAVP+7AFX/2ABW/8QAV//2AFj/2ABZ/9sAWv/bAFv/2ABc/9sAXf/EAGv/2ABv/+wAef/sAIT/qQCk/84Awf/iAML/ugDR/+wA1P/EANX/xADc/+IA3/+cAOH/2ADi/+wA6P/sAOr/7ADv/+wA8P/sADAAA//iABD/2AAj/+IAJv/QACr/0AAt/+wAMv/QADT/0AA2/98AN//2ADj/9gA5//YAOv/2ADz/9QBE/+wARv/VAEf/1QBI/9UASf/sAEr/9gBQ//YAUf/2AFL/1QBT//YAVP/VAFX/9gBW/+IAV//sAFj/9QBZ/8QAWv/EAFv/9gBc/8QAXf/2AGv/4gBv/+wApP/sAMH/0ADC/9UA0f/sANT/2ADV/9gA3P/iAOH/4gDo/+wA6v/sAO//7ADw/+wAPAAD/9gAD/+cABD/nAAR/5wAEv+cAB3/sAAe/7AAI//YACT/sgAm/80AKv/NAC3/jwAy/80ANP/NADb/1QA4//cAO//1AD3/9gBE/34ARv90AEf/dQBI/3QASf/OAEr/iABM//YATf/2AFD/pgBR/6YAUv90AFP/pgBU/3UAVf+mAFb/mABX//UAWP+mAFn/qQBa/6kAW/+wAFz/qQBd/5wAa/+wAG//zgB5/84AhP+PAKT/fgDB/80Awv90ANH/zgDU/5wA1f+cANb/7ADZ/+wA3P/sAN//nADh/7AA4v/OAOj/zgDq/84A7//OAPD/zgAlAAP/7AAQ/84AI//sACb/5QAq/+UAMv/lADT/4wA2/+UAOP/tADn/9gA6//cAPP/3AET/9gBG/9IAR//UAEj/0gBK//YAUP/vAFH/7wBS/9IAU//vAFT/1ABV/+8AVv/bAFf/9gBY/+8AWf/bAFr/2wBb/+IAXP/bAGv/7ACk//YAwf/lAML/0gDU/84A1f/OAOH/7AATABf/xAAm/+wAKv/sAC3/4gAy/+wANP/sAEb/4gBH/+IASP/iAEoABABNACYAUv/iAFT/4gBW/+wAWf/2AFr/9gBcAA0Awf/sAML/4gAOACb/xAAq/8QAMv/EADT/xAA2/+wAN/+wADj/4gA5/5wAOv+cADz/nABZ/9gAWv/iAFz/4gDB/8QABAA//5wAWf/2AFr/9gBc//YAGgAM/+IAD//iABH/4gA//5wAQP/iAET/9gBJ//YAVv/2AFn/6ABa//IAW//eAFz/6ABd/+IAYP/iAG//9gB5//YApP/2ANH/9gDW/+wA2f/sAN//4gDi//YA6P/2AOr/9gDv//YA8P/2AB4ADP/sAA//7AAR/+wAJP/3AC3//wA3/5UAOf+9ADr/xQA7//wAPP+tAD//nABA/+wARP/2AEb/9wBH//cASP/3AFL/9wBU//cAVv/3AFn/9wBa//cAW//sAFz/9wBd//YAYP/sAKT/9gDC//cA1v/2ANn/9gDf/+wAGQAM/+wAD//sABH/7AA5/8MAP/+cAED/7ABE//cASf/2AFb/9gBZ/+0AWv/3AFv/6wBc//EAXf/sAGD/7ABv//YApP/3ANH/9gDW/+wA2f/sAN//7ADo//YA6v/2AO//9gDw//YAKwAEAAoABQAeAAoAHgAMAB4ADQAeAA//2AAQ/+MAEf/YABL/7AAd/+8AHv/vACIAHgAj//YAPwAyAEAAHgBE/+wARv/sAEf/7ABI/+wASv/2AFL/7ABU/+wAVv/2AFkAAQBaAAEAXAABAF3/9gBgAB4AaQAeAGv/7AB5//YApP/sAML/7ADU/+MA1f/jANYAFADXAB4A2QAUANoAHgDf/9gA4f/sAOL/9gDlADwAEwAQ/+wAP/+lAET/4gBG/+wAR//sAEj/7ABS/+wAVP/sAFb/9QBb//YAXf/sAGv/9gCk/+IAwv/sANT/7ADV/+wA1wADANoAAwDh//YAAQBNAAYAFwAQ/+wAP/+6AET/9gBG/+sAR//sAEj/6wBS/+8AVP/sAFb/9QBX//YAWP//AFn/9gBa//YAW//2AFz/9gBr//YApP/2AML/7wDU/+wA1f/sANb/9gDZ//YA4f/2ABoADP/iAA//4gAR/+IAP/+cAED/4gBE//YASf/2AFb/9gBZ/+cAWv/xAFv/3QBc/+cAXf/iAGD/4gBv//YAef/2AKT/9gDR//YA1v/sANn/7ADf/+IA4v/2AOj/9gDq//YA7//2APD/9gACAD//nABNAAcAGwAM/+IAD/+wABD/4gAR/7AAEv+6AD//xABA/+IARP/tAEb/4wBH/+MASP/jAEr/7ABS/+UAVP/jAFb/8QBZAAMAWgADAFwAAwBd/+wAYP/iAGv/4gCk/+0Awv/lANT/4gDV/+IA3/+wAOH/4gAgAAz/7AAP//YAEf/2AD//nABA/+wARP/2AEb/9wBH//cASP/3AEn/9gBK//YAUv/3AFT/9wBW//YAV//2AFn/8gBa//cAW//wAFz/8gBd/+wAYP/sAG//9gCk//YAwv/3ANH/9gDW/+wA2f/sAN//9gDo//YA6v/2AO//9gDw//YAFgANAAMADwADABD/7AARAAMAP//eAET//ABG//cAR//3AEj/9wBS//cAVP/3AFb/9wBZ//AAWv/wAFz/8ABpAAMApP/8AML/9wDU/+wA1f/sAN8AAwDlAAMAAQA//5wAJgAM//YADQAGAA//zgAQ//YAEf/OABL/2AA//7AAQP/2AET/7QBG/+cAR//oAEj/5wBJAAEASv/sAFL/5wBU/+gAVv/wAFcAAQBd//YAYP/2AGkABgBr//YAbwABAKT/7QDC/+cA0QABANT/9gDV//YA1gAEANcABADZAAQA2gAEAN//zgDh//YA6AABAOoAAQDvAAEA8AABACQADP/2AA0ABAAP/84AEP/2ABH/zgAS/+IAP/+wAED/9gBE//EARv/xAEf/8gBI//EASQABAEr/8QBS//EAVP/yAFb/9gBXAAEAXf/2AGD/9gBpAAQAa//2AG8AAQCk//EAwv/xANEAAQDU//YA1f/2ANcABADaAAQA3//OAOH/9gDoAAEA6gABAO8AAQDwAAEAEgANAAMAEP/iAD//sABE//YARv/dAEf/3gBI/90ASv/2AFL/3QBU/94AVv/xAGkAAwBr//YApP/2AML/3QDU/+IA1f/iAOH/9gAcAAz/9gANAAQAD//OABD/9gAR/84AEv/YAD//ugBA//YARP/sAEb/4wBH/+MASP/jAEr/7ABS/+MAVP/jAFb/8ABXAAEAYP/2AGkABABr//YApP/sAML/4wDU//YA1f/2ANcABADaAAQA3//OAOH/9gAQABD/9gA//7oARP/2AEb/4gBH/+IASP/iAEr/7ABS/+IAVP/iAFb/7ABZ//YAWv/2AKT/9gDC/+IA1P/2ANX/9gABABr/9gAEABP/7AAX//YAGf/9ABoAAwAXAA//awAR/2sAF//YACT/pgAt/3QAN//sADn/4gA6/+wAPP/iAD3/7ABJAAQAWQAGAFoABABbAAMAXAAEAG8ABACE/6YA0QAEAN//awDoAAQA6gAEAO8ABADwAAQACgA3/84AOf/sADr/7AA8/84ARv/2AEf/9gBI//YAUv/2AFT/9gDC//YABAAP/08AEf9PABf/sADf/08AAQAk/94AAgAX/80AGgAGAA0AJP/sADf/xAA4//YAOf/OADr/2AA7/+IAPP+wAD3/7ABZ//YAWv/2AFv/9gBc//YAhP/sAAQAN//iADn/zgA6/+IAPP/YAAEAGv/eAAQAWf/2AFr/9gBb//YAXP/2AAQAFAAeABf/2AAaAAcAHAABAA4AJP+6ACb/7AAq/+wALf+SADL/7AA0/+wAWQAEAFoABABcAAQAff+wAIT/ugDB/+wA1gADANkAAwAjAAP/xAAP/zgAEf84ACT/fgAm/9gAKv/YAC3/agAy/9gANP/YADb/4gA5//YAOv/2ADv/4gA8/+wAPf/sAET/7ABG/8UAR//FAEj/xQBK/+IAUv/FAFT/xQBW/88AV//2AFkAAQBa//0AW//sAFz//QCE/34ApP/sAMH/2ADC/8UA1wADANoAAwDf/zgADwAm/9gAKv/YADL/2AA0/9gANv/2ADf/nAA4/+wAOf+cADr/nAA8/7AATQAEAFn/zgBa/84AXP/2AMH/2AAIACT/2AAt/84AN//YADn/4gA6/+IAO//iADz/7ACE/9gAAgAX/4gAGgAHAAIAIAADAAMAAAAFAAcAAQAKAAsABAANAB4ABgAgACoAGAAtAC8AIwAyAD8AJgBEAEYANABIAEsANwBNAE4AOwBQAF4APQBkAGUATABpAGkATgBrAGsATwBuAG4AUABwAHEAUQB3AHkAUwB9AH0AVgCEAIQAVwCVAJUAWACdAJ0AWQCkAKQAWgC1ALUAWwDBAMIAXADIAMgAXgDRANEAXwDUANwAYADfAN8AaQDhAOMAagDmAOYAbQDqAOoAbgDzAPQAbwAAAAEAAAAAxmW3ygAAAADF8RVzAAAAAMXxFXM=); }' +
                    '@font-face { font-family: "BentonSans-Medium"; ' + 
                    'src: url(data:font/truetype;base64,AAEAAAAPAIAAAwBwRkZUTVVrnW4AAIgIAAAAHEdERUYENALqAABkrAAAADhHUE9TDwSzQAAAaRQAAB7yR1NVQqe/39gAAGTkAAAELk9TLzJ9NEOiAAABeAAAAGBjbWFw2cLzNAAABjQAAAMkZ2FzcP//AAMAAGSkAAAACGdseWa2525LAAALiAAAT0xoZWFkCVa3aQAAAPwAAAA2aGhlYQm3BbIAAAE0AAAAJGhtdHiAEDZUAAAB2AAABFxsb2NheeaOKgAACVgAAAIwbWF4cAFgAEMAAAFYAAAAIG5hbWW5qAKbAABa1AAABd9wb3N0UA/j3gAAYLQAAAPuAAEAAAABAAC1Q/WOXw889QALA+gAAAAA0n25ygAAAADSfbnK/6T/MgWYA74AAAAIAAIAAAAAAAAAAQAAA7D/AADIBcv/pP/PBZgAAQAAAAAAAAAAAAAAAAAAARcAAQAAARcAQAAHAAAAAAACAAAAAQABAAAAQAAAAAAAAAACAd0B9AAFAAQCigJYAAAASwKKAlgAAAFeADIA4QAAAgAGAwAAAAIABIAAAK9QACBKAAAAAAAAAABGQkkAAEAAIPsCAxP/KwDIA7ABACAAAAEAAAAAAhMC5AAAACAAAwD7AAAAAAAAAU0AAAD7AAABUwBfAbUARwLkACECnAAxBBwAMwLeABoA+wBHAZEANAGRACQB/AAjAoIAQwEUAEUBZQA3ARQARQJbABcCpgAuAcAAKwJbACMCYgASAocAGAJWABcCfAAuAh8AGwJxAB0CfAAkAR0ASgEdAEoCggA5AoIARAKCADwCPAAiA2QALQK5ABkCvgBUAs0AMALYAFQCbQBUAkIAVALpADAC8gBUATYAXAIIABICugBUAkIAVAN9AFQC+wBUAvwAMAKXAFQC/AAvArMAVAKiAC0CewAbAtEASgKqABkDsAAdArkAIAKVAA8ChQAjAaUATQJHAA0BpQAkAoIAOQH0AAAB9AB1AjUAIwJjAEUCIQAnAmMAKAI0ACcBdgAXAksADQJbAEUBEABJARD/5wIzAEUBEABKA5wARQJbAEYCVAAnAmMARQJjACgBnABFAgsAHQGTABMCWwA/Ag8ACQL7AAwCFQATAiP//wIIACIBoAAdAXkAgAGgAB4CggA/AVMAWgIlACcCkQAUApAAEwF5AIACMQA1AggAaANhADIBsgAsAkwAIAIYACUB9ABeAZoAMwOhABcB0QA9AdEAMAH0AJ0CYABFAnYAMwEZAEUB9AB4AXMARgHDACoCTAApA/AAUwQTAFMEEgAwAjwALwK5ABkCuQAZArkAGQK5ABkCuQAZArkAGQQSABQCzQAxAm0AVAJtAFQCbQBUAm0AVAE2/+0BNgBcATb/8AE2//8C2AALAvsAVAL8ADAC/AAwAvwAMAL8ADAC/AAwAoIAVAL8AC8C0QBKAtEASgLRAEoC0QBKApUADwKZAFQCjwBFAjUAIwI1ACMCNQAjAjUAIwI1ACMCNQAjA38AIwImACgCNAAnAjQAJwI0ACcCNAAnARD/1wEQAEoBEP/dARD/7AJTACgCWwBUAlQAJwJUACcCVAAnAlQAJwJUACcCggBDAlQAJwJbAD8CWwA/AlsAPwJbAD8CI///AmMARQIj//8BEABKAkIAAQFBABYEZgAvA7YAJwKiAC0CCwAdApUADwKFACMCCAAiAYH/pAIXAGACFwBgAfQAVAH0ALgCHACoAfQAnAIDAE4CBgA/AnAAFwFFAAACigA8AooAPAOnADwBFABIARQASAEUAEgB7QBIAe0ASAHtAEgCTAAmAkwANQHPAGcDPABFBcsAMwFhACABYQApAgD/8ALZABUDiQAdAoIAQwI3AAkDoQAXAoIARAKxABcCggA5AoIAPAAAAAAC+AAKAnMAFwJwABcDoQAXA6EAFwKxABcCcAAXAooAJgKKAH0CigA/AooAJgKKACwCigA0AooAOgKKAFECigAvAooAMAKKAEcCigBHAooAWQKKAEcCigBIAooAPQKKAEACigAyAooAWgKKAAICigAcAooAFQKKADsCigAlA9QANAFFAF4BRQBeAUUAXgFFAF4BRQAOAUX//gKKAGoBRQBcAooALwAAAAMAAAADAAAAHAABAAAAAAIeAAMAAQAAABwABAICAAAAUABAAAUAEAAAAH4AowCrAP8BMQFCAVMBYQF4AX4BkgLHAskC3QOUA7wgByAUIBogHiAiICYgMCA6IEQgrCEiIgYiEiIVIhoiHiJIImAiZSXK+P/7Av//AAAAAAAgAKAApQCtATEBQQFSAWABeAF9AZICxgLJAtgDlAO8IAcgEiAYIBwgICAmIDAgOSBEIKwhIiIGIhIiFSIZIh4iSCJgImQlyvj/+wH//wAA/+MAAP/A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AQoBFQEBAQIBCwADANQA0wEIAQAAEwAXABgAGQAaABsAHAAOAOYAlQC1ACAAHwAhAAcAYwDkAGQAZQDIAAYACAARAA8AHQAeAAsADAANAHUAEgACABEAAwADAAAABgAIAAEACwAPAAQAEQATAAkAFwAhAAwARABEABcAUgBSABgAYwBlABkAdQB1ABwAlQCVAB0AtQC1AB4AyADIAB8A0gDUACAA5ADkACMA5gDmACQA9QD1ACUA+QEWACYAAQAwAAYAEgAYAB4AJAAoACwAAgB3APYAAgBwAPcAAgBxAPgAAQAUAAEAFQABABYAAQAGABQAFQAWAPYA9wD4AAIADAADAHcAcABxAAEAAwAUABUAFgABALYABAAOAEwAYgB4AAYADgAWAB4AJgAuADYAegADABIAFwB6AAMA4wAXAHsAAwASABUAewADABIAcAB7AAMA4wAVAHsAAwDjAHAAAgAGAA4AfAADABIAFwB8AAMA4wAXAAIABgAOAHwAAwASABcAfAADAOMAFwAGAA4AFgAeACYALgA2AHoAAwASABcAegADAOMAFwB7AAMAEgAVAHsAAwASAHAAewADAOMAFQB7AAMA4wBwAAEABAAUABYAcQB3AAEAPgABAAgABgAOABYAHgAkACoAMADyAAMASQBMAPEAAwBJAE8A9AACAE0A8wACAEkA8AACAE8A7wACAEwAAQABAEkAAQAGACYAAQACAEQAUgACAE4AJADSAQwBBgENARIBEwEUAP8BDwEOARYA9QD2APcA+AD5APoA+wD8AP0A/gEQAREBBAEDAQUBBwEJAQoBFQEBAQIBCwDTAQgBAAABACQAAwAGAAcACAALAAwADQAOAA8AEQASABMAFAAVABYAFwAYABkAGgAbABwAHQAeAB8AIAAhAGMAZABlAHUAlQC1AMgA1ADkAOYAAgBOACQAAwDUABMAFAAVABYAFwAYABkAGgAbABwADgDmAJUAtQAgAB8AIQAHAGMA5ABkAGUAyAAGAAgAEQAPAB0AHgALAAwADQB1ABIAAgACANIA0wAAAPUBFgACAAAAAQAAAAoAHgAsAAFsYXRuAAgABAAAAAD//wABAAAAAWtlcm4ACAAAAAEAAAABAAQAAgAAAAEACAABHfYABAAAAHEA7AEaATQBNAEaAToBiAHSAdwCggHcAsgDbgOIA9YD7AP+BCwEQgRgBN4E+AUSBRIFKAUuBTQFQgVoBj4G0AdaCAgInglsCdIJ9Aq2C5gMQgz4DaIOQA7eD5wQRhEwEhoS3BPOFGQUshTsFP4VaBXiFkgW9hTsF0QXShTsFOwXqBT+GBIYHBiKGQwZZhlsGgYamBriG1QUZBuWG5wbrhwMHDYcSBxIHEgcThxYHI4ICAE0HKAV4gHSCAgV4hyyF0QCggKCHMQc/h2MHMQc/h2MHcoB3BwMHFgd7AHSFkgWSBdEAAsAJP/iAC3/4gA3/+IAOf/iADr/4gA7/+IAPP/YAD3/7ACE/+IA1v/EANn/xAAGABf/2AAk/6YALf+cAFb/8QBXAAUAhP+mAAEAGv/sABMAF//YABoACgAm/+wAKv/sAC3/4gAy/+wANP/sAEb/4gBH/+IASP/iAEoACgBNAC0AUv/iAFT/4gBW/+wAWf/2AFr/9gDB/+wAwv/iABIAD/9vABH/bwAX/9gAJP+mAC3/dABJAA8AWQAUAFoADwBbAAoAXAAPAG8ADwCE/6YA0QAPAN//bwDoAA8A6gAPAO8ADwDwAA8AAgAU//YAGv/EACkAA//iABP/2AAX/+IAGf/YABr/2AAb//YAJv/YACr/zgAy/84ANP/OADb/7AA3/4gAOP/iADn/nAA6/5wAPP+cAEb/4gBH/+IASP/iAEn/4gBKAAoATQAUAFL/4gBU/+IAVv/2AFf/4gBZ/84AWv/OAFz/7ABv/+IAwf/OAML/4gDR/+IA1v/EANf/agDZ/8QA2v9qAOj/4gDq/+IA7//iAPD/4gARABT/zgAW//YAGv/EACT/2AAt/8QAN/+cADn/ugA6/8QAO//YADz/nAA9/9gAWf/2AFr/9gBb/+IAXP/2AF3/9gCE/9gAKQAP/6YAEf+mABL/EAAX/6YAJP+cACb/xAAq/8QALf9qADL/xAA0/8QANv/sAET/nABG/5wAR/+cAEj/nABJ/+IASv+cAFD/nABR/5wAUv+cAFP/nABU/5wAVf+cAFb/nABY/5wAWf+wAFr/sABb/7AAXP+6AF3/pgBv/+IAhP+cAKT/nADB/8QAwv+cANH/4gDf/6YA6P/iAOr/4gDv/+IA8P/iAAYAD//YABH/2AAV//YAFv/sABr/5wDf/9gAEwAF/+IACP/sAAr/4gAN/+wAEP/iABP/9gAW//sAF//nABn/9gAa/+wAHP/7AD//7ABp/+wAav/YAG7/4gB4/+IA1P/iANX/4gDg/+wABQAT//YAFv/7ABf/7AAZ//sAGv/2AAQAD//nABH/5wAa//EA3//nAAsABf/2AAj/9gAK//YAD//2ABH/9gAa/+wAGwAFABz/+wBu/9gA3//2AOD/9gAFAA//8QAR//EAGv/sABz/9gDf//EABwAP/+cAEf/nABb/+wAY//sAGv/nABz/8QDf/+cAHwAIAAUADAAKAA7/0wAP/3kAEP+6ABH/eQAS/5wAE//uABQACgAV//EAFv/2ABf/vwAY//EAGf/sABoACgAb//YAHf/iAB7/4gAf/84AIP/YAFf/9gBj/7oAZ//sAJX/7AC1/9MA1P+6ANX/ugDf/3kA4AAFAOP/nADm/9MABgAP//YAEf/2ABj//QAa//EAHP/2AN//9gAGAA//2AAR/9gAFf/2ABb/7AAa/+wA3//YAAUAN/+wADj/9gA5/8QAOv/OADz/sAABABr/2AABABr/xAADABD/8QDU//EA1f/xAAkAJP/iAC3/zgA3/9gAOf/sADr/7AA7/+IAPP/YAD3/7ACE/+IANQAD/+IABf+mAAr/pgAN/6YAEP/YACL/zgAj/+IAJv/YACr/2AAy/9gANP/YADb/5wA3/6YAOP/nADn/xAA6/84APP+rAD//nABG/+wAR//xAEj/7ABJ//YAUv/sAFT/8QBW//YAV//sAFj/9gBZ/9gAWv/dAFv/9gBc/9gAaf+mAGv/7ABv//YAcP/sAHH/7AB3/+wAwf/YAML/7ADR//YA1P/YANX/2ADW/5wA1/+mANn/nADa/6YA3P/YAOH/7ADl/6YA6P/2AOr/9gDv//YA8P/2ACQAD//2ABH/9gAS/+wAJP/nACb/+wAq//sALf/sADL/+wA0//sANv/zADf/7AA4//YAOf/nADr/8QA7/+cAPP/iAD3/9gA//+IARP/7AEb/+ABH//gASP/4AEr/9gBS//gAVP/4AFb/8QBZ//YAWv/2AFv/9gBc//YAXf/xAIT/2ACk//sAwf/7AML/+ADf//YAIgAM//YAD//sABH/7AAS/+wAJP/iACb/9gAq//YALf/dADL/9gA0//YANv/2ADf/4gA4//YAOf/iADr/3QA7/9MAPP/nAD3/7AA//+IAQP/2AEb/9gBH//YASP/2AEr/9gBS//YAVP/2AFb/7ABb//YAXf/2AGD/9gCE/8kAwf/2AML/9gDf/+wAKwAM/+wAD//OABH/zgAS/8QAJP/YAC3/zgA2//YAN//dADj/+wA5/9oAOv/kADv/xAA8/8kAPf/sAD//xABA/+wARP/2AEb/9gBH//sASP/2AEr/9gBQ//YAUf/2AFL/9gBT//YAVP/7AFX/9gBW//YAWP/2AFn/+wBa//sAW//sAFz/+wBd//YAYP/sAIT/vwCk//YAwv/2ANb/7ADX/+wA2f/sANr/7ADf/84AJQAQ/+IAJv/iACr/4gAy/+IANP/iADb/8QA4//YAOf/2ADr/9gA8//YARP/2AEb/7ABH/+wASP/sAEr/9gBQ//YAUf/2AFL/7ABT//YAVP/sAFX/9gBW//EAV//2AFj/9gBZ/90AWv/dAFv/7ABc/90AXf/2AGv/4gCE//sApP/2AMH/4gDC/+wA1P/iANX/4gDh/+IAMwAD/+IABP/2AA//nAAQ/9gAEf+cABL/pgAd/8QAHv/EACP/2AAk/7AAJv/nACr/5wAt/2oAMv/nADT/5wA2/+wAOf/7ADr/+wA7/+wAPP/7AD3/9gBE/7UARv+1AEf/tQBI/7UASv+wAFD/xABR/8QAUv+1AFP/xABU/7UAVf/EAFb/tQBX/+IAWP/EAFn/zgBa/84AW/+mAFz/zgBd/6YAa//YAHn/0wCE/2oApP+1AMH/5wDC/7UA1P/YANX/2ADf/5wA4f/YAOL/0wAZAAz/9gAP//YAEf/2ABL/7AAk//YALf/2ADf/4gA4//YAOf/iADr/5wA7/90APP/dAD3/9gA//84AQP/2AFn/9gBa//YAXP/zAGD/9gCE//EA1v/2ANf/9gDZ//YA2v/2AN//9gAIAA//7AAR/+wAEv/sACT/9gAt/+wAVv/2AIT/4gDf/+wAMAAD//YADf/iABD/2AAi//YAI//sACb/0wAq/9MAMv/TADT/0wA2/+wAN//sADj/7AA5/+wAOv/xADz/7AA//+wARP/2AEb/4gBH/+IASP/iAEn/9gBS/+IAVP/iAFb/8QBX//YAWP/2AFn/zgBa/84AXP/OAGn/4gBr/+wAb//2AKT/9gDB/9MAwv/iANH/9gDU/9gA1f/YANb/4gDX//YA2f/iANr/9gDc/+wA4f/sAOj/9gDq//YA7//2APD/9gA4AAP/2AAF/5wACv+cAAz/7AAN/34AEP+6ACL/2AAj/+wAJv/iACr/4gAy/+IANP/iADb/8QA3/9MAOP/YADn/2AA6/+IAPP/OAD//nABA/+wARAAFAEb/5wBH/+wASP/nAEn/4gBS/+cAVP/sAFb/9gBX/+wAWf+6AFr/ugBc/7oAYP/sAGn/fgBr/+wAb//iAHD/zgBx/84Ad//OAKQABQDB/+IAwv/nANH/4gDU/7oA1f+6ANb/nADX/5wA2f+cANr/nADc/8QA4f/sAOX/OADo/+IA6v/iAO//4gDw/+IAKgAM/+wAD//OABH/zgAS/8QAJP/YAC3/zgA2//YAN//dADj/+wA5/9gAOv/iADv/yQA8/8kAPf/sAD//xABA/+wARP/2AEb/9gBH//sASP/2AFD/9gBR//YAUv/2AFP/9gBU//sAVf/2AFb/9gBY//YAWf/2AFr/9gBb/+wAXP/2AF3/9gBg/+wAhP+/AKT/9gDC//YA1v/sANf/7ADZ/+wA2v/sAN//zgAtAAP/9gAM//YAD/9qABD/2AAR/2oAEv+SACT/sAAt/1sANv/xADf/7AA4/+wAOf/xADr/9gA7/84APP/sAD3/7AA///YAQP/2AET/4gBG/9MAR//YAEj/0wBK/9gAUP/sAFH/7ABS/9MAU//sAFT/2ABV/+wAVv/dAFj/7ABZ//sAWv/7AFv/7ABc//sAXf/sAGD/9gBr/+IAhP9vAKT/4gDC/9MA1P/YANX/2ADf/2oA4f/iACoADP/sAA//2AAR/9gAEv/EACT/2AAt/84ANv/2ADf/3QA4//sAOf/YADr/4gA7/8kAPP/JAD3/7AA//8QAQP/sAET/9gBG//YAR//7AEj/9gBQ//YAUf/2AFL/9gBT//YAVP/7AFX/9gBW//YAWP/2AFn/9gBa//YAW//sAFz/+wBd//YAYP/sAIT/vwCk//YAwv/2ANb/7ADX/+wA2f/sANr/7ADf/9gAJwAk//YAJv/2ACr/9gAt/+wAMv/2ADT/9gA2//YAN//sADj/7AA5/+cAOv/sADv/7AA8/+IAPf/2AD//4gBE//YARv/iAEf/5wBI/+IASv/sAFD/7ABR/+wAUv/iAFP/7ABU/+cAVf/sAFb/7ABY/+wAWf/sAFr/7ABb/+wAXP/sAF3/9gCE//EApP/2AMH/9gDC/+IA1//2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ANH/9gDW/+wA2f/sAN//4gDi//YA6P/2AOr/9gDv//YA8P/2AB4ADP/sAA//7AAR/+wAJP/7AC3/+wA3/5wAOf/EADr/yQA7//EAPP+mAD//nABA/+wARP/2AEb/+ABH//gASP/4AFL/+ABU//gAVv/4AFn/+wBa//sAW//sAFz/+ABd//YAYP/sAKT/9gDC//gA1v/2ANn/9gDf/+wAGQAM/+wAD//sABH/7AA5/78AP/+cAED/7ABE//gASf/2AFb/9gBZ/+4AWv/4AFv/5wBc//EAXf/sAGD/7ABv//YApP/4ANH/9gDW/+wA2f/sAN//7ADo//YA6v/2AO//9gDw//YAKwAEAAoABQAeAAoAHgAMAB4ADQAeAA//2AAQ/+cAEf/YABL/7AAd//YAHv/2ACIAHgAj//YAPwAyAEAAHgBE/+wARv/sAEf/7ABI/+wASv/2AFL/7ABU/+wAVv/2AFkABQBaAAUAXAAFAF3/9gBgAB4AaQAeAGv/7AB5//YApP/sAML/7ADU/+cA1f/nANYAFADXAB4A2QAUANoAHgDf/9gA4f/sAOL/9gDlADwAEwAQ/+wAP/+lAET/4gBG/+wAR//sAEj/7ABS/+wAVP/sAFb/8wBb//YAXf/sAGv/9gCk/+IAwv/sANT/7ADV/+wA1wAKANoACgDh//YAAQBNABQAFwAQ/+wAP/+6AET/9gBG/+cAR//sAEj/5wBS/+kAVP/sAFb/8QBX//YAWP/7AFn/9gBa//YAW//2AFz/9gBr//YApP/2AML/6QDU/+wA1f/sANb/9gDZ//YA4f/2ABoADP/iAA//4gAR/+IAP/+cAED/4gBE//YASf/2AFb/9gBZ/+cAWv/xAFv/3QBc/+cAXf/iAGD/4gBv//YAef/2AKT/9gDR//YA1v/sANn/7ADf/+IA4v/2AOj/9gDq//YA7//2APD/9gACAD//nABNABkAGwAM/+IAD/+wABD/4gAR/7AAEv+6AD//xABA/+IARP/uAEb/5wBH/+cASP/nAEr/7ABS/+wAVP/nAFb/8QBZAAoAWgAKAFwACgBd/+wAYP/iAGv/4gCk/+4Awv/sANT/4gDV/+IA3/+wAOH/4gAgAAz/7AAP//YAEf/2AD//nABA/+wARP/2AEb/+ABH//sASP/4AEn/9gBK//YAUv/4AFT/+wBW//YAV//2AFn/8wBa//gAW//sAFz/8wBd/+wAYP/sAG//9gCk//YAwv/4ANH/9gDW/+wA2f/sAN//9gDo//YA6v/2AO//9gDw//YAFgANAAoADwAKABD/7AARAAoAP//sAET//QBG//sAR//7AEj/+wBS//sAVP/7AFb/+wBZ//sAWv/7AFz/+wBpAAoApP/9AML/+wDU/+wA1f/sAN8ACgDlAAoAAQA//5wAJgAM//YADQAUAA//zgAQ//YAEf/OABL/2AA//7AAQP/2AET/8QBG/+cAR//pAEj/5wBJAAUASv/sAFL/5wBU/+kAVv/uAFcABQBd//YAYP/2AGkAFABr//YAbwAFAKT/8QDC/+cA0QAFANT/9gDV//YA1gAPANcADwDZAA8A2gAPAN//zgDh//YA6AAFAOoABQDvAAUA8AAFACQADP/2AA0ADwAP/84AEP/2ABH/zgAS/+IAP/+wAED/9gBE//EARv/xAEf/8wBI//EASQAFAEr/8QBS//EAVP/zAFb/9gBXAAUAXf/2AGD/9gBpAA8Aa//2AG8ABQCk//EAwv/xANEABQDU//YA1f/2ANcADwDaAA8A3//OAOH/9gDoAAUA6gAFAO8ABQDwAAUAEgANAAoAEP/iAD//sABE//YARv/dAEf/3wBI/90ASv/2AFL/3QBU/98AVv/xAGkACgBr//YApP/2AML/3QDU/+IA1f/iAOH/9gAcAAz/9gANAA8AD//OABD/9gAR/84AEv/YAD//ugBA//YARP/sAEb/5ABH/+cASP/kAEr/7ABS/+QAVP/nAFb/7gBXAAUAYP/2AGkADwBr//YApP/sAML/5ADU//YA1f/2ANcADwDaAA8A3//OAOH/9gAQABD/9gA//7oARP/2AEb/4gBH/+IASP/iAEr/7ABS/+IAVP/iAFb/7ABZ//YAWv/2AKT/9gDC/+IA1P/2ANX/9gABABr/9gAEABP/7AAX//YAGf/2ABoACgAXAA//bwAR/28AF//YACT/pgAt/3QAN//sADn/4gA6/+wAPP/iAD3/7ABJAA8AWQAUAFoADwBbAAoAXAAPAG8ADwCE/6YA0QAPAN//bwDoAA8A6gAPAO8ADwDwAA8ACgA3/84AOf/sADr/7AA8/84ARv/2AEf/9gBI//YAUv/2AFT/9gDC//YABAAP/1YAEf9WABf/sADf/1YAAQAk/+wAAgAX/8kAGgAUAA0AJP/sADf/xAA4//YAOf/OADr/2AA7/+IAPP+wAD3/7ABZ//YAWv/2AFv/9gBc//YAhP/sAAQAN//iADn/zgA6/+IAPP/YAAQAWf/2AFr/9gBb//YAXP/2AAQAFAAeABf/2AAaABkAHAAFAA4AJP+6ACb/7AAq/+wALf+SADL/7AA0/+wAWQAPAFoADwBcAA8Aff+wAIT/ugDB/+wA1gAKANkACgAjAAP/xAAP/zgAEf84ACT/fgAm/9gAKv/YAC3/agAy/9gANP/YADb/4gA5//YAOv/2ADv/4gA8/+wAPf/sAET/7ABG/8kAR//JAEj/yQBK/+IAUv/JAFT/yQBW/9MAV//2AFkABQBa//YAW//sAFz/9gCE/34ApP/sAMH/2ADC/8kA1wAKANoACgDf/zgADwAm/9gAKv/YADL/2AA0/9gANv/2ADf/nAA4/+wAOf+cADr/nAA8/7AATQAPAFn/zgBa/84AXP/2AMH/2AAIACT/2AAt/84AN//YADn/4gA6/+IAO//iADz/7ACE/9gAAgAX/4gAGgAZAAIAIAADAAMAAAAFAAcAAQAKAAsABAANAB4ABgAgACoAGAAtAC8AIwAyAD8AJgBEAEYANABIAEsANwBNAE4AOwBQAF4APQBkAGUATABpAGkATgBrAGsATwBuAG4AUABwAHEAUQB3AHkAUwB9AH0AVgCEAIQAVwCVAJUAWACdAJ0AWQCkAKQAWgC1ALUAWwDBAMIAXADIAMgAXgDRANEAXwDUANwAYADfAN8AaQDhAOMAagDmAOYAbQDqAOoAbgDzAPQAbwAAAAAAAQAAAADJiW8xAAAAAMXxFx4AAAAAxfEXHg==); }' +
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

    generateBrochure.getLayouts =  function (id){
        var me = this;

        //this is available for template 013 for now but it can be used for other templates as well
        if (id == "013" || id == "012"){
            var template;
            $.ajax({
                url: "/includes/js/templates/components/"+ id +".txt?v=2.0.1",
                dataType: "text",
                async: false,
                success: function (data) {
                    template = data;
                },
                error: function(){
                    console.log("No templates available");
                }
            });

            me.modal.find(".js-brochure-step:visible").append(Mustache.render(template));
        }
    };
    generateBrochure.renderSection =  function (el, id, options, type){
        var me = this;
        el.replaceWith(Mustache.render($(id).html(), options));

        switch (type){
            case "image":
                me.bindDropEvents();
            break;
            case "text":
                me.bindEditButtonEvent();
                me.updateEditorParameters(options);

                (id == "#textlayout3") ? me.GenerateTextLayout(1) : me.GenerateTextLayout(0);
            break;
            case "agent":
            break;
        }
    };
    generateBrochure.storeImages = function(){
        var me = this;
        var x = [], i = 0, j;
        var b = me.modal.find(".js-big-image:visible");
        var s = me.modal.find(".js-small-image:visible");

        if (b.length > 0 ){
            (b.find("img").attr('originalimage') != undefined) ? 
                x[i] = b.find("img").attr('originalimage') :
                x[i] = '';
            s.each(function(){
                i += 1;
                ($(this).find("img").attr('originalimage') != undefined) ? 
                    x[i] = $(this).find("img").attr('originalimage') :
                    x[i] = '';
            })    
        } else {
            s.each(function(){
                ($(this).find("img").attr('originalimage') != undefined) ? 
                    x[i] = $(this).find("img").attr('originalimage') :
                    x[i] = '';
                i += 1;
            }) 
        };
        //fill the gaps: this is used when you come from a layout with less images and we use the previous added images
        if (me.cachedImages.length > x.length){
            var n = me.cachedImages.length - x.length;
            var xl = x.length;
            for (j=0; j<n; j++){
                x[xl + j] = me.cachedImages[xl + j];
            }
        };
        me.cachedImages = x;
    };

    generateBrochure.renderImage = function(size){
        var me = this, i, j, h, w, x = [];

        for (i=0; i<me.cachedImages.length; i++){
            if (me.cachedImages[i] != ''){
                if (i == 0){
                    //we test to see if we have a height defined for a big image; based on that we can see if the first image is big or not
                    if (size[0] != ''){
                        h = size[0]; w = size[1];
                    } else {
                        h = size[2]; w = size[3];
                    };
                    x[0] = me.generateImage(w, h, me.cachedImages[0], true);
                } else {
                        h = size[2]; w = size[3];
                    x[i] = me.generateImage(w, h, me.cachedImages[i], true) ; 
                }
            }
        };
        return x;
    };

    //similar to textEditor method; textEditor should be removed and we should use this method instead
    //TODO:rdumitrescu remove textEditor method and use this instead
    generateBrochure.newTextEditor = function(lD, el){
        var me = this, d, w, wpl;
        //use textEditorStorage to store text array; structure [{id: 0, text: string, words: integer},{...}]
        me.textEditorStorage = [];

        var h = function(data){
            return '<div class="js-edit-text edit-text" data-type="text">' + data + '</div>';
        };

        el.each(function(index){
            var t = $(this);
            if (((t.attr('type')) == "property-description")) {
                d = lD;
                w = (t.attr('words')) ? parseInt(t.attr('words')) : '';
                wpl = (t.attr('wpl')) ? parseInt(t.attr('wpl')) : ''; //words per line - we need to know ~ how many words to remove in case of a br tag
                t.html(h(me.limitWords(lD, w)));
            } else {
                d = t.text();
                w = '';
                t.html(h(d));
            };
            //if the text does not have words number we suppose it has one row and ellipsis
            d.replace(/<\/?[^>]+(>|$)/g, ""); // used to remove all html tags the first time text is processed
            me.textEditorStorage[index] = {id: t.data('id'), text: d, words: w, wordsPerLine: wpl}
        });
    };

    generateBrochure.getEditorText = function(options){
        var me = this;

        var object = ($.grep(me.textEditorStorage , function(e){ return e.id == options.id }))[0];
        var text = (object != undefined) ? me.limitWords(object.text, options.words) : '';

        return text;
    };

    generateBrochure.updateEditorParameters = function(options){
        var me = this;
        var object;

        //if we have new edit areas we need to add them to the textEditorStorage
        var update = function(o){
            var obj = ($.grep(me.textEditorStorage , function(e){ return e.id == o.id }))[0];
            //this means the object doesn't exist and we need to add a new one to the textEditorStorage
            if (obj == undefined) {
                me.textEditorStorage[me.textEditorStorage.length] = o;
            } else {
                obj.words = o.words;
                obj.wordsPerLine = obj.wordsPerLine;
            }
        };

        if (options.section!= undefined){
            update(options.section);
        } else {
            update(options.section1);
            update(options.section2);
        }
    }

    return generateBrochure;
});
