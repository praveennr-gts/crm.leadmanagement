var template = {
  "version": 2.1,                 //version 2.0
  "documenttype":"flyer",         //specify document type (value: flyer or newsletter)
  "templayouts": { 
    "agent": 0,                   
    "text": 0
  },
  "imageasbackground": false,
  "multipleagents": true,         //for layouts with multiple agents (value: true or false)
  "hasLayoutsInComponentsFolder": true,
  "pdfsettings": {
     "page-height": "8.63in",     //(8.50+.13)*130.0 = 1122
     "page-width": "11.13in",     //(11.00+.13)*130.0 = 1447
     "page-count": 2
  },
  "logocolor": 'black',
  "fonts": [{name: 'BentonSans-Book', file: 'BentonSans-Book.ttf'},
            {name: 'BentonSans-Medium', file: 'BentonSans-Light.ttf'},
            {name: 'MercuryDisplayRoman', file: 'MercuryDisplayRoman.ttf'},
            {name: 'BentonSans-Bold', file: 'BentonSans-Bold.ttf'}],
  "menu": {
    "header":false,
    "image": false,
    "text": false,
    "agent": {
      "active": true,
      "availableOnPage": 2,
      "layout": {
        "options":[
          {"id":0, "active":true, "name":"1 agent"},
          {"id":1, "active":false, "name":"2 agents"}
        ]
      }
    },
    "footer": false,
    "theme": false,
    "page": false
  },
  "config": {                     //each section is inserted inside the base html at a specific position
    "pageone": 'content1',
    "pagetwo": 'content2',
    "agent":   'content3'
  },

  //-------------render--------------
  render : function (me) {
    me.agentScheme = [-1,-1,-1];  //as default we suppose we do not have any information available for any option

    var AD =  me.newAgentData[0],
        A1 = (me.newAgentData[1]!=undefined) ? me.newAgentData[1] : false,
        A2 = (me.newAgentData[2]!=undefined) ? me.newAgentData[2] : false;

    //general parameters
    me.currentTemplateParams = {
      'LogoURL': me.new_companyLogo(AD, me.template.logocolor),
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
        'text':me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
        'type': "property-description",
        'height': 270
      },{
        'id': 3,
        'text': me.listingData.Bedroom,
        'type': "single-row",
        'height': 51
      },{
        'id': 4,
        'text': me.listingData.BathsFull,
        'type': "single-row",
        'height': 47
      },{
        'id': 5,
        'text': me.listingData.BathsPartial,
        'type': "single-row",
        'height': 47
      },{
        'id': 6,
        'text': 'FMLS '+me.listingData.IdMLS,
        'type': "single-row",
        'height': 47
      },{
        'id': 7,
        'text': 'DEFINING' + '<br>' + 'EXTRAORDINARY',
        'type': "single-row",
      },{
        'id': 8,
        'text': 'PRICE UPON REQUEST',
        'type': "single-row",
      }];

    //load each section
    me.template.PageOne(me);
    me.template.PageTwo(me);
    me.template.changeAgentLayout("0", me, true);
  },

  //-------------sections--------------
  PageOne : function (me){
    var p = me.currentTemplateParams;

    var options = { 
      "text0": me.textEditorCollection[0],
      "text1": me.textEditorCollection[1],
      "Logo": { "url": p.LogoURL, "width": 400, "height" : 85 }
    };
    me.renderSection(true, null, options, "pageone");
  },

  PageTwo : function (me) {
    var p = me.currentTemplateParams;

    var options = { 
      "text2": me.textEditorCollection[2],
      "text3": me.textEditorCollection[3],
      "text4": me.textEditorCollection[4],
      "text5": me.textEditorCollection[5],
      "text6": me.textEditorCollection[6],
      "text7": me.textEditorCollection[7],
      "text8": me.textEditorCollection[8],
      "Logo": { "url": p.LogoURL, "width": 400, "height" : 85 }
    };
    me.renderSection(true, null, options, "pagetwo");
  },

  changeAgentLayout : function (layout, me, add, action) {
    var section = (add == true) ? true : me.modal.find(".js-agents:visible"),
        options, agentData = (me.agentDataCustom != undefined && me.agentDataCustom != '') ? me.agentDataCustom : [me.agentData],
        layout = parseInt(layout), showTitle;

        agentAbbr = function(agentabbr)
        {
        var str     = agentabbr;
        var matches = str.match(/\b(\w)/g);
        var acronym = matches.join('');
        return acronym.toLowerCase();
        }

    switch (parseInt(layout)) {
      case 0:
        p = me.currentTemplateParams;
        options = { 
          "agent": me.template.agentOptions(me, p.Agent1, false, 80, 102, 0, "50%"),
          'logo': { 'url': p.LogoURL}
        };
        me.renderSection(section, "#agentlayout1", options, "agent");
        break;
      case 1:
        var imageWidth = 80, imageHeight = 110;

        options = {
          "agent": {
            'name' : agentData[0].AgentName + ' & ' + agentData[1].AgentName,
            'email': agentData[0].AgentEmail + '<br>'  + agentData[1].AgentEmail,
            'phone': agentAbbr(agentData[0].AgentName) + '. ' + agentData[0].AgentPhonePrimary.replace(/\+1/g,"") + '  ' + agentAbbr(agentData[1].AgentName) + '. ' + agentData[1].AgentPhonePrimary.replace(/\+1/g,"") + '    <br>o. ' + agentData[0].AgentPhoneOffice.replace(/\+1/g,""),
            'width': '100%',
            'imageWidth': imageWidth,
            'imageHeight': imageHeight,
            'address': agentData[0].AgentAddressHTML.replace(/ <br\s*\/?>/gi,', '),
            'logo': { 'url': p.LogoURL},
          }
        };
        me.renderSection(section, "#agentlayout2", options, "agent");
        break;
    }
  },

  agentOptions: function(me, agent, id, containerWidth){
    var imageWidth = 80, imageHeight = 110; 
    modifier = function(agent){
      var agentName1Abbr = "", agentNameAbbr = [];
        (/\s/.test($.trim(agent.AgentName))) ? agentNameAbbr = $.trim(agent.AgentName).split(' ') : agentNameAbbr.push($.trim(agent.AgentName));
       for (var i = 0; i < agentNameAbbr.length ; i++) {
         agentName1Abbr += agentNameAbbr[i].charAt(0);
       }

      return (agent == false) ? false : {
        'id': id,
        'name' : agent.AgentName,
        'agentNameAbbr': agentName1Abbr.toLowerCase(),
        'phone': agent.AgentPhonePrimary.replace(/\+1/g,""),
        'officephone': agent.AgentPhoneOffice.replace(/\+1/g,""),  
        'title': agent.AgentTitle, 
        'email': agent.AgentEmail,
        'url'  : agent.AgentUrl,
        'width': containerWidth,
        'imageWidth': imageWidth,
        'imageHeight': imageHeight,
        'address': agent.AgentAddressHTML.replace(/ <br\s*\/?>/gi,', ')
      }
    };
    return modifier(agent);
  }
 
}