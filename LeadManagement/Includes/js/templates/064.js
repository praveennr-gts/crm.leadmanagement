var template = {                   
  "version": 2.1,                  //version 2.1; 
  "documenttype":"flyer",          //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                    //this property is used to store selected agent layout (value: 0 or 1; mostly used for flyer document type)
    "text": 0                      //this property is used to store selected text layout (value: 0 or 1; mostly used for flyer document type)
  },
  "pagesName": ["One", "Two", "Three", "Four"],
  "pagesOrder": [2,3,4,1],
  "imageasbackground": true,
  "multipleagents": true,          //for layouts with multiple agents (value: true or false)
  "pdfsettings": {
    "page-height" : "17.13in",     //height per page 1031px - 4 pages //after refactoring 1)1027px, 2)1028px 3)1027px 4)1028px
    "page-width" : "11.13in",
    "page-count" : 2
  },
  "hasLayoutsInComponentsFolder": true,
  "fonts": [{name: 'GillSansLightItalic', file: 'GillSansLightItalic.ttf'},
            {name: 'GillSansMt', file: 'GillSansMt.ttf'},
            {name: 'GillSansLight', file: 'GillSansLight.ttf'},
            {name: 'MinionProRegular', file: 'MinionProRegular.otf'},
            {name: 'MinionProBldIt', file: 'MinionProBoldItalic.ttf'}],
  "supportForAgentCustomization": true,
  "menu": {
      "header":false,
      "image": false,
      "text": false,
      "agent": false,
      "footer":false,
      "theme":false,
      "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position
    "image":          'content1',
    "imagepagetwo":   'content2',
    "header":         'content2',
    "text":           'content3',
    "agent":          'content4',
    "textpagethree":  'content5',
    "texttwopagethree":   'content6',
    // "imagepagefour":  'content4'
  },
  //-------------render--------------
  render : function (me) {
    me.agentScheme = [-1,-1,-1]; //as default we suppose we do not have any information available for any option

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;

    //general parameters
    me.currentTemplateParams = {
      'LogoURL': me.new_companyLogo(AD, me.template.logocolor), 
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2
    }; 

    var bedroomText =  (me.listingData.Bedroom>1) ? ' BEDROOMS, ' : ' BEDROOM, ',
        bathText = (me.listingData.BathsFull>1) ? ' BATHROOMS' : ' BATHROOM';

    me.textEditorCollection = [{
      'id': 0,
      'text': "www.goldengatesir.com",
      'type': "single-row"
    },{
      'id': 1,
      'text': me.listingData.Price,
      'type': "single-row"
    },{
      'id': 2,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description",
      'fontSize': '',
      'lineHeight': ''
    },{
      'id': 3,
      'text': me.listingData.Bedroom + bedroomText + me.listingData.BathsFull + bathText,
      'type': "single-row",
      'mandatory': true,
    },{
      'id': 4,
      'text': me.listingData.Address,
      'type': "single-row"
    },{
      'id': 5,
      'text': me.listingData.AddrCity+', '+me.listingData.AddrState+' '+me.listingData.AddrZip,
      'type': "single-row"
    },{
      'id': 6,
      'text': me.listingData.Address+', '+me.listingData.AddrCity+', '+me.listingData.AddrStateAbbr+', '+me.listingData.AddrZip,
      'type': "single-row"
    },{
      'id': 7,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description",
    }, {
      'id': 8,
      'text': 'S O P H I S T I C A T E D. I N V I T I N G. I N C O M P A R A B L E.',
      'type': "single-row"
    }];

    //load each section
    // me.template.changeImageLayout("0", me, true); 
    me.template.changeTextLayout("0", me, true);
    me.template.pageTwoImageLayout(me);
    me.template.changeHeaderLayout(me);
    me.template.changeAgentLayout("0", me, true);
    me.template.pageThreeTextLayout(me);
    me.template.pageThreeTextTwoLayout(me);
  },

  //-------------sections--------------
  changeImageLayout: function (layout, me, add) {
    
  },

  changeTextLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible");

    var options = {
      "text2": me.textEditorCollection[2],
      "text3": me.textEditorCollection[3]
    }; 
    me.renderSection(section, "#textlayout1", options, "text");
  },

  changeAgentLayout : function (layout, me, add) { 
    var section = (add == true) ? true : me.modal.find(".js-agents:visible"), options,
        agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : me.agentData,
        layout = parseInt(layout),
        p = me.currentTemplateParams;
    options = { 
      "agent": me.template.agentOptions(me, p.Agent1, false, 80, 102, 0, "50%"),
      'logo': { 'url': p.LogoURL}
    };
    me.renderSection(section, "#agentlayout1", options, "agent");
  },

  pageTwoImageLayout : function (me){
    var p = me.currentTemplateParams;

    var options = { 
      "IMAGE": { "height": 1027, "width": 1335 }
    };
    me.renderSection(true, null, options, "imagepagetwo");
  },

  changeHeaderLayout : function(me){
    var p = me.currentTemplateParams;
  
    var options = {
      'text4': me.textEditorCollection[4],
      'text5': me.textEditorCollection[5],
      'logo': { 'url': p.LogoURL}
    };
    me.renderSection(true, null, options, "header");
  },

  pageThreeTextLayout : function (me){
    var p = me.currentTemplateParams;

    var options = { 
      'text7': me.textEditorCollection[7]
    };
    me.renderSection(true, null, options, "textpagethree");
  },

  pageThreeTextTwoLayout : function (me){
    var p = me.currentTemplateParams;

    var options = { 
      'text8': me.textEditorCollection[8]
    };
    me.renderSection(true, null, options, "texttwopagethree");
  },

  agentOptions: function(me, agent, showImage, imageWidth, imageHeight, id, containerWidth){
    modifier = function(agent){
      return (agent == false) ? false : {
        'id': id,
        'name' : agent.AgentName, 
        'phone': "c: " + agent.AgentPhonePrimary.replace(/\+1/g,"") + " o: " + agent.AgentPhoneOffice.replace(/\+1/g,""), 
        'title': agent.AgentTitle, 
        'email': agent.AgentEmail, 
        'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || showImage == false) ? false : agent.AgentPhoto,
        'width': containerWidth,
        'address': agent.AgentAddressHTML.replace(/ <br\s*\/?>/gi,', ')
      }
    };
    return modifier(agent);
  }
}