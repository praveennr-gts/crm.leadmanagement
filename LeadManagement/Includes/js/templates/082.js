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
    "page-height" : "17.13in",     
    "page-width" : "11.13in",
    "page-count" : 2
  },
  "hasLayoutsInComponentsFolder": true,
  "fonts": [{name: 'MercuryDisplay-Roman', file: 'Mercury_Display_Roman_SC.ttf'},
            {name: 'BentonSans-Book', file: 'BentonSans-Book.ttf'},
            {name: 'MinionProRegular', file: 'MinionPro-Regular.ttf'},
            {name: 'ITCEDSCR', file: 'ITCEDSCR.TTF'}],
  "supportForAgentCustomization": true,
  "menu": {
      "header":false,
      "image": false,
      "text": false,
      "agent": {
        "active": true,
        "availableOnPage": 2,
        "layout":{
          "options":[
            {"id":0, "active":true , "name":"1 agent"},
            {"id":1, "active":false, "name":"2 agents"}
          ]
        }
      },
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
    var space = '\xa0';
    // var space2 = '\xa0';

    //  var listspace =  space+space2;
    //  console.log(listspace);

    var bedroomText =  (me.listingData.Bedroom>1) ? ' B E D R O O M S,' : ' B E D R O O M, ',
        bathText = (me.listingData.BathsFull>1) ? ' B A T H R O O M S ' : ' B A T H R O O M ';
        bathHText = (me.listingData.BathsPartial>1) ? ' H A L F B A T H R O O M S ' : ' H A L F B A T H R O O M S ',
        bathH = me.listingData.BathsPartial;

       var d =me.listingData.IdMLS;
       var c=[];
       for(var i=0;i<d.length;i++){
           c.push(d.charAt(i).replace(d.charAt(i),d.charAt(i)+" "));
       } 
      
    me.textEditorCollection = [{
      'id': 0,
      'text': me.listingData.Price,
      'type': "single-row"
    },{
      'id': 1,
      'text': me.textRemoveHTMLTags(me.listingData.CommentsLong, "property-description"),
      'type': "property-description",
      'fontSize': '',
      'lineHeight': ''
    },{
      'id': 2,
      'text': me.listingData.Bedroom + space + bedroomText + ' ' + space + me.listingData.BathsFull + space + bathText + ', ' + space + bathH + space + bathHText + ', ' + space + 'F M L S ' + space + c.join(''),
      'type': "single-row"
    },{
      'id': 3,
      'text': me.listingData.Address,
      'type': "single-row"
    },{
      'id': 4,
      'text': me.listingData.AddrCity+', '+me.listingData.AddrState+' '+me.listingData.AddrZip,
      'type': "single-row"
    },{
      'id': 5,
      'text': 'timeless elegance',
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
 
  changeTextLayout : function(layout, me, add) {
    var section = (add == true) ? true : me.modal.find(".js-text:visible");

    var options = {
      "text0": me.textEditorCollection[0],
      "text1": me.textEditorCollection[1],
      "text2": me.textEditorCollection[2]
    }; 
    me.renderSection(section, "#textlayout1", options, "text");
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
        me.modal.find(".js-edit-text:visible").append(me.editTextButton);
        me.bindEditButtonEvent();
        break;
      case 1:
        var imageWidth = 80, imageHeight = 110;

        options = {
          "agent": {
            'name' : agentData[0].AgentName + ' & ' + agentData[1].AgentName,  
            'email': agentData[0].AgentEmail + '<br>'  + agentData[1].AgentEmail,
            'phone': agentAbbr(agentData[0].AgentName)+'.'+ agentData[0].AgentPhonePrimary.replace(/\+1/g,"") + ' ' + agentAbbr(agentData[1].AgentName)+'.'+ agentData[1].AgentPhonePrimary.replace(/\+1/g,"") + '   o. ' + agentData[0].AgentPhoneOffice.replace(/\+1/g,""),
            'width': '100%',
            'imageWidth': imageWidth,
            'imageHeight': imageHeight,
            'address': agentData[0].AgentAddressHTML.replace(/ <br\s*\/?>/gi,', '),
            'logo': { 'url': p.LogoURL},

          }
        };
        me.renderSection(section, "#agentlayout2", options, "agent");
        me.modal.find(".js-edit-text:visible").append(me.editTextButton);
        me.bindEditButtonEvent();
        break;
    }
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
      'text3': me.textEditorCollection[3],
      'text4': me.textEditorCollection[4],
      'logo': { 'url': p.LogoURL}
    };
    me.renderSection(true, null, options, "header");
  },

  pageThreeTextLayout : function (me){
    var p = me.currentTemplateParams;

    var options = { 
      'text1': me.textEditorCollection[1]
    };
    me.renderSection(true, null, options, "textpagethree");
  },

  pageThreeTextTwoLayout : function (me){
    var p = me.currentTemplateParams;

    var options = { 
      'text5': me.textEditorCollection[5]
    };
    me.renderSection(true, null, options, "texttwopagethree");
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
  },
  textEditor: function(e, me) {
    var el = $(e.currentTarget),
      content = '',
      listingData = me.listingData;

    var clssName = "."+el.data("value"),
    x = [],
    y = ["Name", "Phone", "email", "websiteURL", "Address"],
    i;

    // $.each($(".js-agent-details"), function(index, value) {
    //   y[index] = $(value).find("td:first-child").find("div").first().text();
    // });
    // +  " tr"

    $.each($(clssName + " div"), function(index, value) {    
      x[index] = $(value).text();
    });

    for (i = 0; i < y.length; i++) {
      content += '<div width="100%"><input style="width:100%;" placeholder="' + y[i] + '" type="text" value="' + x[i] + '"/></div>';
    };

    var html = '' +
      '<div class="js-edit-box edit-box small" style="min-height: 120px;">' + '<div class="js-editing-textarea textarea">' + content + '</div>' +
      '<div class="wrap-btn">' +
      '<button type="button" class="js-cancel-editing btn btn-default">Cancel</button>' +
      '<button type="button" class="js-done-editing btn btn-blue">Save</button>' +
      '</div>' 
    '</div>';

    //avoid having multiple boxes opened
    if (typeof $(".js-edit-box") != undefined) {
      $(".js-edit-box").remove();
    };

    //generate box content
    $(".js-preview-area:visible").append(html);

    //make it sortable
    $(".js-editing-textarea").sortable();

    //button events
    $('.js-cancel-editing').on('click', function() {
      $(".js-edit-box").remove();
    });

    //remove item
    $('.js-editing-textarea').on('click', '.js-remove-item', function() {
      $(this).parent().remove();
    });

    $('.js-done-editing').on('click', function() {
      var content = '',
        i = 0,
        j = 0,
        x = [],
        y = [],
        color;
      $.each($(".js-editing-textarea > div"), function(index, value) {
        x[index] = $(value).find('input').val();
      });
      $(".js-edit-box").remove();
      
     content =  "<div style='word-break: break-word; color:#FFFFFF; font-size: 25px; line-height: 24px; font-family: MercuryDisplay-Roman; text-transform: uppercase; letter-spacing: 1.5px;margin-bottom:10px;'>"+x[0]+"</div>"+
                "<div style='font-size:20px; font-family:BentonSans-Book; color:#FFFFFF; line-height: 24px;'>"+x[1]+"</div>"+
                "<div style='word-break: break-word; color:#FFFFFF; font-size: 20px; line-height: 24px; font-family: BentonSans-Book;'>"+x[2]+"</div>"+
                "<div style='word-break: break-word; color:#FFFFFF; font-size: 20px; line-height: 24px; font-family: BentonSans-Book;'>"+x[3]+"</div>"+
                "<div style='word-break: break-word; color:#FFFFFF; font-size: 16px; line-height: 18px; padding-top: 20px; font-family: BentonSans-Book;'>"+x[4]+"</div>";
      $(clssName).empty().html(content);
    });

   
    $('.js-cancel-adding').on('click', function() {
      $(".js-info-overlay").hide();
    });
  }
}