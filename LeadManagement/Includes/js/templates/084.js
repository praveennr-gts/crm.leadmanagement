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
  "fonts": [{name: 'MercuryDisplayBold', file: 'MercuryDisplayBold.ttf'},
            {name: 'BentonSans-Bold', file: 'BentonSans-Bold.ttf'},
            {name: 'BentonSans-Light', file: 'BentonSans-Light.ttf'},
            {name: 'MercuryDisplayBoldItalic',   file: 'Mercury_Display_Bold_Italic.ttf'},
            {name: 'MinionProRegular', file: 'MinionPro-Regular.ttf'},
            {name: 'MercuryDisplayRoman', file: 'MercuryDisplayRoman.ttf'},
            {name: 'MercuryDisplayItalic', file: 'MercuryDisplayItalic.ttf'}], 
  "menu": {
    "header":false,
    "image": false,
    "text": false,
    "agent": {
      "active":true,
      "layout":{
        "options":[
          { "id":1, "active":true, "name":"1 agent"},
          { "id":0, "active":false , "name":"2 agent"}
        ]
      }
    },
    "footer": false,
    "theme": false,
    "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position
    "themeimagepageone":'content1',
    "textpageoneone":'content2',
    "textpageonetwo":'content2'
  },
  //-------------render--------------
  render : function (me) {
     me.agentScheme = [-1,-1,-1];
    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false,
        A3 = (me.newAgentData[3]!=undefined) ? me.newAgentData[3] : false;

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

    if (A2 != false) { 
      me.agentScheme[0] = 0; //we set the Layout setting on 'Two Agents'
      A1.AgentTitle!=void 0 || A2.AgentTitle!=void 0 ? me.agentScheme[1]=0 : me.agentScheme[1]=1; // set Content to 'Standard A' or 'Standard B' ('Standard B' doesn't show agent title)
      me.agentScheme[2] = 0; //the 'Two Agents' option accepts as Source only 'Listing Agent' (option 0)
    } else {
      if (A1!=false){
        A1.AgentTitle!=void 0 ? me.agentScheme[1]=0 : me.agentScheme[1]=1;
        me.agentScheme[2] = 0;
      } else {
        AD.AgentTitle!=void 0? me.agentScheme[1]=0 : me.agentScheme[1]=1;
        me.agentScheme[2] = 1;
      }
    };

    var sqftvalue1 = me.listingData.SqFeetInteriorDisplay.split('.');
      var sqftvalue = sqftvalue1[0];
      sqftvalue = parseInt(sqftvalue).toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",");

      var LotSizeDisp = me.listingData.LotSizeDisplay;
      var lotSize = parseInt(LotSizeDisp).toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",");
      var lotSize1 = parseInt(LotSizeDisp * 43560).toString().replace(/\B(?=(\d{3})+(?!\d))/g, ",");

    me.textEditorCollection = [
      {
        'id': 0,
        'text': me.listingData.Address,
        'type': "single-row"
      },{
        'id': 1,
        'text': me.listingData.AddrCity,
        'type': "single-row"
      },{
        'id': 2,
        'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
        'type': "property-description",
        'height': 290
      },{
        'id': 3,
         'text': '• '+me.listingData.Bedroom+' Bedrooms , '+ me.listingData.BathsCombined+' baths , '+ me.listingData.Decodeparking+'  car garage <br>• Inviting living room with vaulted ceiling and fireplace <br>• Spacious kitchen overlooks dining area and living room <br>• In-unit laundry and abundant storage place <br>• Low monthly HOA dues of $350',
        'type': "bulleted-list"
      },{
        'id': 4,
        'text': "Offered for "+me.listingData.Price,
        'type': "single-row",
        'height': 47
      },{
      'id': 5,
      'text': me.listingData.Decodeparking,
      'type': "single-row"
    },{
      'id': 6,
      'text':'Built in '+ me.listingData.BuiltYear+'  sq. ft.: '+sqftvalue+' sq. ft.: '+lotSize1,
      'type': "single-row",
    },{
      'id': 7,
      'text':"Great town home in the heart of South San Francisco",
      'type': "single-row",
    },{
        'id': 8,
        'text': me.listingData.AddrCity+', '+me.listingData.AddrStateAbbr,
        'type': "single-row"
      }];

    //load each section
    //me.template.PageOneImageOne(me);
    me.template.changeThemeLayout("0",me,true);
    me.template.changeAgentLayout("1", me, true,"layout");
    //me.template.changeAgentLayout("0", me, true, "layout");
  },
  //-------------sections--------------
  changeThemeLayout : function (layout,me,add){
    var section = (add == true) ? true : me.modal.find(".js-two:visible"),
     p = me.currentTemplateParams;

    var options = { 
      "text0": me.textEditorCollection[0],
      "text1": me.textEditorCollection[1],
      "Logo": { "url": p.LogoURL1, "width": 359, "height" : 70 }
    };

     me.renderSection(section, "#themeimagepageonelayout1", options, "themeimagepageone");

  },

  changeAgentLayout : function(layout, me, add, action){
    // layout = parseInt(layout);
    var section = (add == true) ? true : me.modal.find(".js-oner:visible"),
        p = me.currentTemplateParams;


      
         me.storeImages();
         switch (action){
        //LAYOUT
        case "layout":
         me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
        A1 = p.Agent1, A2 = p.Agent2;
          //me.storeSectionToKeep();
        switch (layout) {
          case "0":
                 var size = [325, 184, "", ""]; 
                 var images = me.renderImage(size);
                 var options = {
                          rightimg: { 'images': [{height: size[0], width: size[1], url: images[1], urlO: me.cachedImages[1],padding:'0px 0px 4px 0px'},
                                                {height: size[0], width: size[1], url: images[2], urlO: me.cachedImages[2],padding:'4px 0px 4px 0px'},
                                                {height: size[0], width: size[1], url: images[3], urlO: me.cachedImages[3],padding:'4px 0px 0px 0px'}] 
                                      },
                          leftimg: { 'images': [{height: size[0], width: size[1], url: images[1], urlO: me.cachedImages[1],padding:'0px 0px 4px 0px'},
                                                {height: size[0], width: size[1], url: images[2], urlO: me.cachedImages[2],padding:'4px 0px 4px 0px'},
                                                {height: size[0], width: size[1], url: images[3], urlO: me.cachedImages[3],padding:'4px 0px 0px 0px'}] 
                                      },
                          "agent": me.template.agentOptions(me, A1, A2, me.currentTemplateParams.LogoURL),
                          "text0": me.textEditorCollection[0],
                          "text8": me.textEditorCollection[8],
                          "text2": me.textEditorCollection[2],
                          "text3": me.textEditorCollection[3],
                          "text4": me.textEditorCollection[4],
                          "text5": me.textEditorCollection[5],
                          "text6": me.textEditorCollection[6],
                          "text7": me.textEditorCollection[7]
                        };
                console.log(".."+JSON.stringify(options));
                me.renderSection(section, "#textpageonetwolayout1", options, "textpageonetwo");
          break;
          case "1": 

                var size = [325, 651, "", ""]; 
                var images = me.renderImage(size);
                 var options = {
                          rightimg: { 'images': [{height: size[0], width: size[1], url: images[1], urlO: me.cachedImages[1],padding:'0px 0px 4px 0px'},
                                                {height: size[0], width: size[1], url: images[2], urlO: me.cachedImages[2],padding:'4px 0px 4px 0px'},
                                                {height: size[0], width: size[1], url: images[3], urlO: me.cachedImages[3],padding:'4px 0px 0px 0px'}] 
                                      },
                          leftimg: { 'images': [{height: size[0], width: size[1], url: images[1], urlO: me.cachedImages[1],padding:'0px 0px 4px 0px'},
                                                {height: size[0], width: size[1], url: images[2], urlO: me.cachedImages[2],padding:'4px 0px 4px 0px'},
                                                {height: size[0], width: size[1], url: images[3], urlO: me.cachedImages[3],padding:'4px 0px 0px 0px'}] 
                                      },
                          "agent": me.template.agentOptions(me, A1, false, me.currentTemplateParams.LogoURL),
                          "text0": me.textEditorCollection[0],
                          "text8": me.textEditorCollection[8],
                          "text2": me.textEditorCollection[2],
                          "text3": me.textEditorCollection[3],
                          "text4": me.textEditorCollection[4],
                          "text5": me.textEditorCollection[5],
                          "text6": me.textEditorCollection[6],
                          "text7": me.textEditorCollection[7]
                        };
                        console.log(options);
                me.renderSection(section, "#textpageoneonelayout1", options, "textpageoneone");
          break;
        };
          me.agentScheme[0] = parseInt(layout);
        me.template.updateAgentMenu(me);
      break;
    }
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
     var imageWidth = 90,
        imageHeight = 150;
       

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