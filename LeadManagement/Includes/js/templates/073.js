var template = {
  "version": 2.1,                   //version 2.0
  "documenttype":"flyer",         //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                   
    "text": 0
  },
  "imageasbackground": true,
  "multipleagents": true,         //for layouts with multiple agents (value: true or false)
  "hasLayoutsInComponentsFolder": true,
 "pdfsettings": {
    "page-height" : "8.63in",     //1107
    "page-width" : "11.13in",     //1432
    "page-count" : 2
  },
  "logocolor": 'black',
  "logocolor1": 'white',
  "fonts": [{name: 'BentonSans-Book', file: 'BentonSans-Book.ttf'},
            {name: 'BentonSans-Bold', file: 'BentonSans-Bold.ttf'},
            {name: 'BentonSans-Medium', file: 'BentonSans-Light.ttf'},
            {name: 'MercuryDisplayBoldItalic',   file: 'Mercury_Display_Bold_Italic.ttf'},
            {name: 'MinionProRegular', file: 'MinionPro-Regular.ttf'},
            {name: 'MercuryDisplayRoman', file: 'MercuryDisplayRoman.ttf'},
            {name: 'MercuryDisplayItalic', file: 'MercuryDisplayItalic.ttf'}], 
  "menu": {
    "header":false,
    "image": false,
    "text": {
        "active":false,
        "layouts":[
          {"id":0, "active":true , "name":"Style A"},
          {"id":1, "active":false, "name":"Style B"}
        ]
      },
    "agent": false,
    "footer": false,
    "theme": {
        "active":false,
        "layouts":[
          {"id":0, "active":true , "name":"blue"},
          {"id":1, "active":false, "name":"white"}
        ]
      },
    "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position
    "themeimagepageone":'content1',
    "textimagepageone":'content2',
    'textimagepagetwo': 'content2'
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
      'LogoURL1': me.new_companyLogo(AD, me.template.logocolor1), 
      'Listing': me.listingData,
      'agentData': me.agentData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2
    }; 

    me.textEditorCollection = [
      {
        'id': 0,
        'text': me.listingData.Address,
        'type': "single-row"
      },{
        'id': 1,
        'text': me.listingData.AddrCity+', '+me.listingData.AddrState+' '+me.listingData.AddrZip,
        'type': "single-row"
      },{
        'id': 2,
        'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
        'type': "property-description",
        'height': 290
      },{
        'id': 3,
        'text': me.listingData.Bedroom,
        'type': "single-row",
        'height': 51
      },{
        'id': 4,
        'text': me.listingData.BathsCombined,
        'type': "single-row",
        'height': 47
      },{
        'id': 5,
        'text': me.listingData.IdMLS,
        'type': "single-row",
        'height': 47
      },{
        'id': 6,
        'text': "Offered for "+me.listingData.Price,
        'type': "single-row",
        'height': 47
      }];

    //load each section
    //me.template.PageOneImageOne(me);
    me.template.changeThemeLayout("0",me,true);
    me.template.changeTextLayout("0", me, true);
    //me.template.changeAgentLayout("0", me, true, "layout");
  },
  //-------------sections--------------
  changeThemeLayout : function (layout,me,add){
    var section = (add == true) ? true : me.modal.find(".js-two:visible"),
     p = me.currentTemplateParams,
    blue = '#001447',
   white = '#ffffff';

   console.log("layout "+ layout);

   switch(layout){
    case "0":
    var options = { 
      "text0": me.textEditorCollection[0],
      "text1": me.textEditorCollection[1],
      "Logo": { "url": p.LogoURL1, "width": 359, "height" : 70 },
      "bgcolor":blue
    };
    me.renderSection(section, "#themeimagepageonelayout1", options, "themeimagepageone");
    break;
    case "1":

    var options = { 
      "text0": me.textEditorCollection[0],
      "text1": me.textEditorCollection[1],
      "Logo": { "url": p.LogoURL1, "width": 359, "height" : 70 },
      "bgcolor":white
    };
    me.renderSection(section, "#themeimagepagetwolayout1", options, "themeimagepageone");
    break;
    }
  },
  changeTextLayout : function(layout, me, add){
    // layout = parseInt(layout);
    var section = (add == true) ? true : me.modal.find(".js-one:visible"),
        p = me.currentTemplateParams;
        
        me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
        A1 = p.Agent1, A2 = p.Agent2;

         me.storeImages();
          //me.storeSectionToKeep();
        switch (layout) {
          case "0":
//console.log("value"+layout);
                 var size = [268, 184, "", ""]; 
                 var images = me.renderImage(size);
                 var options = {
                          top: { 'images': [{height: size[0], width: size[1], url: images[1], urlO: me.cachedImages[1],padding:'6px 2px 2px 0px'},
                                                {height: size[0], width: size[1], url: images[2], urlO: me.cachedImages[2],padding:'6px 2px 2px 2px'},
                                                {height: size[0], width: size[1], url: images[3], urlO: me.cachedImages[3],padding:'6px 0px 2px 2px'}] 
                                      },
                          bottom: { 'images': [{height: size[0], width: size[1], url: images[4], urlO: me.cachedImages[4],padding:'2px 2px 0px 0px'},
                                                {height: size[0], width: size[1], url: images[5], urlO: me.cachedImages[5],padding:'2px 2px 0px 2px'},
                                                {height: size[0], width: size[1], url: images[6], urlO: me.cachedImages[6],padding:'2px 0px 0px 2px'}] 
                                      },
                          "agent": me.template.agentOptions(me, A1, A2, me.currentTemplateParams.LogoURL),
                          "text2": me.textEditorCollection[2],
                          "text3": me.textEditorCollection[3],
                          "text4": me.textEditorCollection[4],
                          "text5": me.textEditorCollection[5]
                        };
                console.log(".."+JSON.stringify(options));
                me.renderSection(section, "#textimagepageonelayout1", options, "textimagepageone");
          break;
          case "1": 

                var size = [196, 651, "", ""]; 
                var images = me.renderImage(size);
                 var options = {
                          top: { 'images': [{height: size[0], width: size[1], url: images[1], urlO: me.cachedImages[1],padding:'0px 2px 2px 0px'},
                                                {height: size[0], width: size[1], url: images[2], urlO: me.cachedImages[2],padding:'0px 2px 2px 2px'},
                                                {height: size[0], width: size[1], url: images[3], urlO: me.cachedImages[3],padding:'0px 2px 2px 2px'},
                                                {height: size[0], width: size[1], url: images[4], urlO: me.cachedImages[4],padding:'0px 0px 2px 2px'}] 
                                      },
                          middle: { 'images': [{height: size[0], width: size[1], url: images[5], urlO: me.cachedImages[5],padding:'2px 2px 2px 0px'},
                                                {height: size[0], width: size[1], url: images[6], urlO: me.cachedImages[6],padding:'2px 2px 2px 2px'},
                                                {height: size[0], width: size[1], url: images[7], urlO: me.cachedImages[7],padding:'2px 2px 2px 2px'},
                                                {height: size[0], width: size[1], url: images[8], urlO: me.cachedImages[8],padding:'2px 0px 2px 2px'}] 
                                      },
                          bottom: { 'images': [{height: size[0], width: size[1], url: images[9], urlO: me.cachedImages[9],padding:'2px 2px 0px 0px'},
                                                {height: size[0], width: size[1], url: images[10], urlO: me.cachedImages[10],padding:'2px 2px 0px 2px'},
                                                {height: size[0], width: size[1], url: images[11], urlO: me.cachedImages[11],padding:'2px 2px 0px 2px'},
                                                {height: size[0], width: size[1], url: images[12], urlO: me.cachedImages[12],padding:'2px 0px 0px 2px'}] 
                                      },
                          "agent": me.template.agentOptions(me, A1, false, me.currentTemplateParams.LogoURL),
                          "text2": me.textEditorCollection[2],
                          "text3": me.textEditorCollection[3],
                          "text4": me.textEditorCollection[4],
                          "text5": me.textEditorCollection[5],
                          "text6": me.textEditorCollection[6]
                        };
                        console.log(options);
                me.renderSection(section, "#textimagepagetwolayout1", options, "textimagepagetwo");
          break;
        };
        me.agentScheme[0] = parseInt(layout);
        me.template.updateAgentMenu(me);
  },
 updateAgentMenu: function(me){
    modifier = function(action, layout, attribute, state){ me.modal.find('.js-activate-suboption[action="'+action+'"][layout="'+layout+'"]').attr(attribute, state)};
    switch(JSON.stringify(me.agentScheme)){
      case '[0,0,0]':
      case '[0,1,0]':
        modifier('source',  1, 'active',    false);
        me.updateMenuSettings('agent', 0, 'source');
      break;
      case '[1,0,0]':
        modifier('layout',  0, 'available', true ),
        modifier('content', 0, 'available', true ),
        modifier('source',  1, 'available', true ),
        modifier('content', 0, 'active',    true ),
        modifier('content', 1, 'active',    false);
        me.updateMenuSettings('agent', 0, 'content');
      break;
      case '[1,0,1]':
        modifier('layout',  0, 'active',    false);
        me.updateMenuSettings('agent', 1, 'layout');
      break;
      case '[1,1,0]':
        modifier('layout',  0, 'available', true ),
        modifier('content', 0, 'available', true ),
        modifier('source',  1, 'available', true );
      break;
      case '[1,1,1]':
        modifier('layout',  0, 'available', false),
        modifier('layout',  0, 'active',    false),
        modifier('layout',  1, 'active',    true ),
        modifier('content', 0, 'available', false),
        modifier('content', 0, 'active',    false),
        modifier('content', 1, 'active',    true );
        me.updateMenuSettings('agent', 1, 'layout');
        me.updateMenuSettings('agent', 1, 'content');
      break;
    }
  },
 
  agentOptions: function(me, agent,listingdata, image, imageWidth, imageHeight, id, containerWidth){
     var imageWidth = 136,
        imageHeight = 170;
       

    modifier = function(agent){

      var AgentAddressHTML = agent.AddressStreet+' | '+agent.AddressCity+' '+agent.AddressState+' '+agent.AddressZip;

      return (agent == false) ? false : {
        'id': id,
        'name' : agent.AgentName,
        'phone': agent.AgentPhonePrimary,
        'officephone': agent.AgentPhoneOffice, 
        'title': agent.AgentTitle, 
        'email': agent.AgentEmail,
        'AgentAddressHTML':AgentAddressHTML, 
        'Agenturl':agent.AgentUrl,
        'url': agent.AgentUrl, 
        'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || image == false) ? false : me.generateImage(imageWidth, imageHeight, agent.AgentPhoto, true, true),
        'width': containerWidth,
        'imageHeight': imageHeight,
        'imageWidth': imageWidth
      }
    }
    return {
        'Agent1': modifier(A1),
        'Agent2': modifier(A2),
        //'Logo': Logo
    }
  }
}