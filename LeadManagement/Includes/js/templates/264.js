var template = {
  "version": 2.1,                   //version 2.0
  "documenttype":"newsletter",         //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                   
    "text": 0
  },
  "imageasbackground": false,
  "multipleagents": true,         //for layouts with multiple agents (value: true or false)
  "hasLayoutsInComponentsFolder": true,
  "logocolor": 'white',
  "fonts": [{name: 'BentonSans-Bold', file: 'BentonSans-Bold.otf'},
            {name: 'BentonSans-Regular', file: 'BentonSansRegular.ttf'},
            {name: 'MercuryDisplay-Roman', file: 'MercuryDisplayRoman.ttf'},
            {name: 'MercuryDisplay-Italic', file: 'MercuryDisplayItalic.ttf'}],
  "menu": {
     "header":{
        "active":true,
        "layout":{
          "options":[
             {"id":0, "active":true , "name":"NEW LISTING"},
             {"id":1, "active":false, "name":"NEW PRICE"},
             {"id":2, "active":false, "name":"NEW LISTING & BROKER OPEN"},
             {"id":3, "active":false, "name":"NEW LISTING & OPEN HOUSE"}
      ]
    }
       },
    "image": false,
    "text": false,
    "agent": false,
    "footer": false,
    "theme": false,
    "page": false
  },
  "config": { //each section is inserted inside the base html at a specific position
    "header":'content1',
    "pageoneimageone":'content2'
  },
  //-------------render--------------
render : function (me) {
  me.agentScheme = [0, 0, 0]; //as default we suppose we do not have any information available for any option

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false,
        A3 = (me.newAgentData[3]!=undefined) ? me.newAgentData[3] : false;

    //general parameters
    me.currentTemplateParams = {
      
      'broker': me.agentData.BrokerName,
      'Listing': me.listingData,
      'DefaultAgent': AD,
      'Agent1': A1,
      'Agent2': A2,
      'Agent3': A3
    };
    
    //load agentScheme array with the initial settings - this should be custom for every theme 
    if (A2 != false) {
      me.agentScheme[0] = 0; //we set the Layout setting on 'Two Agents'
      A1.AgentTitle != void 0 || A2.AgentTitle != void 0 ? me.agentScheme[1] = 0 : me.agentScheme[1] = 1; // set Content to 'Standard A' or 'Standard B' ('Standard B' doesn't show agent title)
      me.agentScheme[2] = 0; //the 'Two Agents' option accepts as Source only 'Listing Agent' (option 0)
    } else {
      if (A1 != false) {
        A1.AgentTitle != void 0 ? me.agentScheme[1] = 0 : me.agentScheme[1] = 1;
        me.agentScheme[2] = 0;
      } else {
        AD.AgentTitle != void 0 ? me.agentScheme[1] = 0 : me.agentScheme[1] = 1;
        me.agentScheme[2] = 1;
      }
    };
  
    var date1 = "",
        date2 = "",
        time1 = "",
        p = me.currentTemplateParams,
        OpenHouse,
        brokerOpen;

    if (p.Listing.OpenHouseTime != '' && p.Listing.OpenHouseTime != null) {
      time1 = "" + p.Listing.OpenHouseTime;
      time1 = time1.replace(/PM/g, "p.m.");
      time1 = time1.replace(/AM/g, "a.m.");
    }

    var monthNames = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
    var days = ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];
    if (p.Listing.OpenHouseDate != '' && p.Listing.OpenHouseDate != null) {
      date1 = p.Listing.OpenHouseDate;
      var d = new Date(date1);
      // var date1_split = date1.split("/");
      date1 = days[d.getDay()] + ", " + monthNames[d.getMonth()] + " " + d.getFullYear().toString().substr(-2);
    }


     if (date1 != '' && time1 != '')
     {
      OpenHouse = "Open House "+ '| ' +time1 +'| ' + date1;
      brokerOpen = "Broker Open "+'| ' + time1  +'| ' + date1+' | ' + "Starbucks Gift Cards";
    }
      else {
        OpenHouse = " "; 
         brokerOpen =" "

      }

    var b = me.listingData.BathsCombined.split(".");
    var hb = (b.length > 0 && b != undefined) ? b[1] : b;
    var fb = (b.length > 0 && b != undefined) ? b[0] : me.listingData.Bathroom;

    me.textEditorCollection = [
      {
        'id': 0,
        'text': me.listingData.AddrState +' | '+ me.listingData.Address,
        'type': "single-row"
      },
      {
        'id': 1,
        'text': me.listingData.Bedroom + " Bedrooms, "+ me.listingData.BathsFull+ " Bathrooms, "+ "FMLS " +me.listingData.IdMLS + ", " + "Offered for "+ me.listingData.Price,
        'type': "single-row"
      },
      {
        'id': 2,
        'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
        'type': "property-description",
      },
      {
        'id': 3,
        'text': "",
        'type': "single-row",
      },
      {
        'id': 4,
        'text': brokerOpen,
        'type': "single-row",
      },
      {
        'id': 5,
        'text': OpenHouse,
        'type': "single-row",
      }];

    //load each section
    me.template.changeHeaderLayout("0", me, true); 
    me.template.PageOneImageOne(me);
},
  

  changeHeaderLayout : function(layout, me, add){
    var section = (add == true) ? true : me.modal.find(".js-header:visible");
    
    var p = me.currentTemplateParams;
      
    switch (layout) {
      case "0":
        var options = {
          "header":{
            "text5":"NEW LISTING",
            "open":"",
            "text0": me.textEditorCollection[0]
          }
        };
         me.renderSection(section, "#headerlayout1", options, "header");
      break;
      case "1":
        var options = {
          "header":{
            "text5":"NEW PRICE",
            "open":"",
            "text0": me.textEditorCollection[0]
          }
        };
        me.renderSection(section, "#headerlayout1", options, "header");
      break;
      case "2":
        var options = {
           "header": {
            "text5":"NEW LISTING",
            "open": me.textEditorCollection[4],
            "text0": me.textEditorCollection[0]
          }
        };
        me.renderSection(section, "#headerlayout1", options, "header");
      break;
      case "3":
        var options = {
           "header": {
            "text5":"NEW LISTING",
            "open": me.textEditorCollection[5],
            "text0": me.textEditorCollection[0]
           }
        };
        me.renderSection(section, "#headerlayout1", options, "header");
      break;
    }
  },
  
  //-------------sections--------------
  PageOneImageOne : function (me){
    var p = me.currentTemplateParams;
    var agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : me.agentData;
    var options = {
      "agent": me.template.agentOptions(me, agentData[0], true, 130, 145, 0, "100%"),
      "text0": me.textEditorCollection[0],
      "text1": me.textEditorCollection[1],
      "text2": me.textEditorCollection[2],
      "text3": me.textEditorCollection[3],
      "text4": me.textEditorCollection[4]
    };
    me.renderSection(true, null, options, "pageoneimageone");
  },

agentOptions: function(me, agent, showImage, imageWidth, imageHeight, id, containerWidth){
    modifier = function(agent){
      return (agent == false) ? false : {
        'id': id,
        'showingAgent': (agent.ShowingAgent == undefined) ? false : agent.ShowingAgent,
        'name' : agent.AgentName, 
        'phone': "c. "+ agent.AgentPhonePrimary.replace(/\+1/g,"") + ' | ' + " o. "+ agent.AgentPhoneOffice.replace(/\+1/g,""),  
        'phoneOffice': agent.AgentPhoneOffice.replace(/\+1/g,""), 
        'AdvertiserName':agent.AdvertiserName,
        'address':agent.AgentAddressHTML.replace(/,/g, ''),
        'title': agent.AgentTitle, 
        'email': agent.AgentEmail, 
        'websiteURL': agent.AgentUrl,
        'image': (agent.AgentPhoto == undefined || agent.AgentPhoto == '' || showImage == false) ? false : me.generateImage(imageWidth, imageHeight, agent.AgentPhoto, true, true),
        'width': containerWidth
      }
    };
    return modifier(agent);
  }
}