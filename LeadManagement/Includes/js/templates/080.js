var template = {                   
  "version": 2.1,                  //version 1.2; 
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
    "page-height" : "17.38in",     //height per page 1031px - 4 pages //after refactoring 1)1027px, 2)1028px 3)1027px 4)1028px
    "page-width" : "11.38in",
    "page-count" : 2
  },
  "hasLayoutsInComponentsFolder": true,
  "fonts": [{name: 'BentonSans-Book', file: 'BentonSans-Book.ttf'},
            {name: 'BentonSans-Bold', file: 'BentonSans-Bold.ttf'},
            {name: 'BentonSansRegular', file: 'BentonSansRegular.ttf'},
            {name: 'MercuryDisplayBoldItalic', file: 'Mercury_Display_Bold_Italic.ttf'},
            {name: 'MinionProRegular', file: 'MinionPro-Regular.ttf'},
            {name: 'MercuryDisplayRoman', file: 'MercuryDisplayRoman.ttf'},
            {name: 'MercuryDisplayItalic', file: 'MercuryDisplayItalic.ttf'}],
  "supportForAgentCustomization": true,
  "menu": {
    "header":false,
    "image": {
        "active":true,
        "layouts":[
          {"id":0, "active":true , "name":"captivating"},
          {"id":1, "active":false, "name":"enduring"},
          {"id":2, "active":false, "name":"exquisite"},
          {"id":3, "active":false, "name":"grand"},
          {"id":4, "active":false, "name":"imagine"},
          {"id":5, "active":false, "name":"intriguing"},
          {"id":6, "active":false, "name":"inviting"},
          {"id":7, "active":false, "name":"majestic"},
          {"id":8, "active":false, "name":"refined"},
          {"id":9, "active":false, "name":"serene"},
          {"id":10, "active":false, "name":"sophisticated"},
          {"id":11, "active":false, "name":"timeless"},
          {"id":12, "active":false, "name":"tranquil"},
          {"id":13, "active":false, "name":"unique"}
        ]
      },
    "text":{
        "active":true,
        "layouts":[
          {"id":0, "active":true , "name":"BR/BA Increase font Size"},
          {"id":1, "active":false, "name":"BR/BA decrease font Size"}
        ]
      },
    "agent": false,
    "footer": false,
    "theme": false,
    "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position
    "textpageoneone"  : 'content1',
    "header"          : 'content2',
    "textpagethree"   : 'content3',
    "pageoneimageFour": 'content4'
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
      'LogoURL': me.new_companyLogo(AD, 'white'),  
      'Listing': me.listingData,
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

    me.textEditorCollection = [{
        'id': 0,
        'text': me.listingData.Address,
        'type': "single-row"
    },{
        'id': 1,
        'text':  me.listingData.AddrCity+', '+me.listingData.AddrState+' '+me.listingData.AddrZip,
        'type': "single-row"
    },{
        'id': 2,
        'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
        'type': "property-description",
        'fontSize': '',
        'lineHeight': ''
    },{
        'id': 3,
        'text': me.listingData.Bedroom + ((me.listingData.Bedroom > 1) ? " BEDROOMS, " : " BEDROOM, ") +  (( me.listingData.BathsFull != "") ?  me.listingData.BathsFull + ((me.listingData.BathsFull > 1) ? " FULL BATHROOMS, " : " FULL BATHROOM, ") : "" ) +  (( me.listingData.BathsPartial != "") ? me.listingData.BathsPartial + ((me.listingData.BathsPartial > 1) ? " HALF BATHROOMS, " : " HALF BATHROOM, ") : "") +  (( me.listingData.IdMLS != "") ? me.listingData.IdMLS + " FMLS" : "" ),
        'type': "single-row",
        "fontSize":19
      },{
        'id': 4,
        'text': "Offered at" + ' ' + me.listingData.Price,
        'type': "single-row"
    },{
        'id': 5,
        'text': "",
        'type': "multiple-row",
        'height': 58
    }];

    //load each section
    me.template.changeTextLayout("0", me, true);
    me.template.changeHeaderLayout(me);
    me.template.changeImageLayout("0", me, true);
    me.template.pageFourImageFour(me);
  },
  //-------------sections--------------

  changeTextLayout : function(layout, me, add){
    var section = (add == true) ? true : me.modal.find(".js-textone:visible"),
        p = me.currentTemplateParams;

        me.storeImages();

        me.agentScheme[2] == 0 ? (A1 = p.Agent1, A2 = p.Agent2) : (A1 = p.DefaultAgent, A2 = false);
        switch (layout) {
          case "0":
             me.textEditorCollection[3].fontSize = (me.textEditorCollection[3].fontSize > 5 && me.textEditorCollection[3].fontSize < 40) ? parseInt(me.textEditorCollection[3].fontSize)+1 : me.textEditorCollection[3].fontSize;
             var options = {
                      "agent": me.template.agentOptions(me, A1, A2, me.currentTemplateParams.LogoURL),
                      "text3": me.textEditorCollection[3],                        
                      "text4": me.textEditorCollection[4],
                      "text5": me.textEditorCollection[5],
                      "logo": { 'url': p.LogoURL}
                    };
            me.renderSection(section, "#textpageoneonelayout1", options, "textpageoneone");
          break;
          case "1": 
            me.textEditorCollection[3].fontSize = (me.textEditorCollection[3].fontSize > 5) ? parseInt(me.textEditorCollection[3].fontSize)-1 : me.textEditorCollection[3].fontSize;
             var options = {
                      "agent": me.template.agentOptions(me, A1, A2, me.currentTemplateParams.LogoURL),
                      "text3": me.textEditorCollection[3],                        
                      "text4": me.textEditorCollection[4],
                      "text5": me.textEditorCollection[5],
                      "logo": { 'url': p.LogoURL}
                    };
            me.renderSection(section, "#textpageoneonelayout1", options, "textpageoneone");
          break;
        };       
     
  },
 changeImageLayout : function (layout, me, add){
   var section = (add == true) ? true : me.modal.find(".js-image:visible"),
         p = me.currentTemplateParams;

   switch (layout) {

          case "0":
          var options = {
            "image": "https://xcelerate-us.s3.amazonaws.com/assets/Atlanta/captivating.png",
            "text2":me.textEditorCollection[2]
          };
         
          break;
          case "1":
          var options = {
            "image": "https://xcelerate-us.s3.amazonaws.com/assets/Atlanta/enduring.png",
            "text2":me.textEditorCollection[2]
          };
         
          break;
          case "2":
          var options = {
            "image": "https://xcelerate-us.s3.amazonaws.com/assets/Atlanta/exquisite.png",
            "text2":me.textEditorCollection[2]
          };
         
          break;
          case "3":
          var options = {
            "image": "https://xcelerate-us.s3.amazonaws.com/assets/Atlanta/grand.png",
            "text2":me.textEditorCollection[2]
          };
         
          break;
          case "4":
          var options = {
            "image": "https://xcelerate-us.s3.amazonaws.com/assets/Atlanta/imagine.png",
            "text2":me.textEditorCollection[2]
          };
         
          break;
          case "5":
          var options = {
            "image": "https://xcelerate-us.s3.amazonaws.com/assets/Atlanta/intriguing.png",
            "text2":me.textEditorCollection[2]
          };
         
          break;
          case "6":
          var options = {
            "image": "https://xcelerate-us.s3.amazonaws.com/assets/Atlanta/inviting.png",
            "text2":me.textEditorCollection[2]
          };
         
          break;
          case "7":
          var options = {
            "image": "https://xcelerate-us.s3.amazonaws.com/assets/Atlanta/majestic.png",
            "text2":me.textEditorCollection[2]
          };
         
          break;
          case "8":
          var options = {
            "image": "https://xcelerate-us.s3.amazonaws.com/assets/Atlanta/refined.png",
            "text2":me.textEditorCollection[2]
          };
         
          break;
          case "9":
          var options = {
            "image": "https://xcelerate-us.s3.amazonaws.com/assets/Atlanta/serene.png",
            "text2":me.textEditorCollection[2]
          };
         
          break;
          case "10":
          var options = {
            "image": "https://xcelerate-us.s3.amazonaws.com/assets/Atlanta/sophisticated.png",
            "text2":me.textEditorCollection[2]
          };
         
          break;
          case "11":
          var options = {
            "image": "https://xcelerate-us.s3.amazonaws.com/assets/Atlanta/timeless.png",
            "text2":me.textEditorCollection[2]
          };
         
          break;
          case "12":
          var options = {
            "image": "https://xcelerate-us.s3.amazonaws.com/assets/Atlanta/tranquil.png",
            "text2":me.textEditorCollection[2]
          };
         
          break;
          case "13":
          var options = {
            "image": "https://xcelerate-us.s3.amazonaws.com/assets/Atlanta/unique.png",
            "text2":me.textEditorCollection[2]
          };
         
          break;
        }

          me.renderSection(section, "#textpagethreelayout1", options, "textpagethree");
  },
  pageFourImageFour : function (me){
    var p = me.currentTemplateParams;

    var size = [344, 184, ,340,""]; 
    var images = me.renderImage(size);
    var options = {
        top: { 'images': [{height: size[0], width: size[1], url: images[1], urlO: me.cachedImages[1],padding:'0px 4px 4px 0px'},
                              {height: size[0], width: size[1], url: images[2], urlO: me.cachedImages[2],padding:'0px 4px 4px 4px'},
                              {height: size[0], width: size[1], url: images[3], urlO: me.cachedImages[3],padding:'0px 0px 4px 4px'}] 
                    },
        middle: { 'images': [{height: size[0], width: size[1], url: images[4], urlO: me.cachedImages[4],padding:'4px 4px 4px 0px'},
                              {height: size[0], width: size[1], url: images[5], urlO: me.cachedImages[5],padding:'4px 4px 4px 4px'},
                              {height: size[0], width: size[1], url: images[6], urlO: me.cachedImages[6],padding:'4px 0px 4px 4px'}] 
                    },
        bottom: { 'images': [{height: size[0], width: size[1], url: images[4], urlO: me.cachedImages[4],padding:'4px 4px 0px 0px'},
                              {height: size[0], width: size[1], url: images[5], urlO: me.cachedImages[5],padding:'4px 4px 0px 4px'},
                              {height: size[0], width: size[1], url: images[6], urlO: me.cachedImages[6],padding:'4px 0px 0px 4px'}] 
                    }           
    };
    me.renderSection(true, null, options, "pageoneimageFour");
  },
  changeHeaderLayout : function(me){
    var p = me.currentTemplateParams;
    var options = {
      'text0': me.textEditorCollection[0],
      'text1': me.textEditorCollection[1],
      'logo': { 'url': p.LogoURL}
    };
    me.renderSection(true, null, options, "header");
  },
   agentOptions: function(me, agent,listingdata, image, imageWidth, imageHeight, id, containerWidth){
     var imageWidth = 136,
        imageHeight = 170;
   modifier = function(agent){
       var agentName1Abbr = "", agentNameAbbr = [];
        (/\s/.test($.trim(agent.AgentName))) ? agentNameAbbr = $.trim(agent.AgentName).split(' ') : agentNameAbbr.push($.trim(agent.AgentName));
       for (var i = 0; i < agentNameAbbr.length ; i++) {
         agentName1Abbr += agentNameAbbr[i].charAt(0);
       }
       var AgentAddressHTML = agent.AddressStreet+' , '+agent.AddressCity+'  , '+agent.AddressState+' '+agent.AddressZip;

      return (agent == false) ? false : {
        'id': id,
        'name' : agent.AgentName, 
        'agentNameAbbr': agentName1Abbr.toLowerCase(),
        'phone': agent.AgentPhonePrimary,
        'officephone': agent.AgentPhoneOffice, 
        'title': agent.AgentTitle, 
        'email': agent.AgentEmail,
        'AgentAddressHTML':AgentAddressHTML, 
        'url': agent.AgentUrl, 
        'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || image == false) ? false : me.generateImage(imageWidth, imageHeight, agent.AgentPhoto, true, true),
        'width': containerWidth,
        'imageHeight': imageHeight,
        'imageWidth': imageWidth
      }
    }
    return {
        'Agent1': modifier(A1),
        'Agent2': modifier(A2)
    }
  }
}
