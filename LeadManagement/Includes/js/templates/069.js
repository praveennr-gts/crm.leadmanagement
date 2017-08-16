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
    //var space = '\xa0';

    var bedroomText =  (me.listingData.Bedroom>1) ? 'BEDROOMS' : 'BEDROOM',
        bathText = (me.listingData.BathsFull>1) ? 'FULL <br> BATHROOMS' : 'FULL <br> BATHROOM';
        bathHText = (me.listingData.BathsPartial>1) ? 'HALF <br> BATHROOMS' : 'HALF <br> BATHROOM',
        bathH = me.listingData.BathsPartial;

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
        'text': me.listingData.Bedroom+' <br><br> '+ bedroomText,
        'type': "single-row",
        'height': 47
      },{
        'id': 4,
        'text': me.listingData.BathsFull+' <br> '+ bathText,
        'type': "single-row",
        'height': 47
      },{
        'id': 5,
        'text': me.listingData.BathsPartial+' <br> '+ bathHText,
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
    me.template.changeAgentLayout("0", me, true, "layout");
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
        me.modal.find(".js-edit-text:visible").append(me.editTextButton);
        me.bindEditButtonEvent();
        break;
      case 1:
        var imageWidth = 80, imageHeight = 110;

        options = {
          "agent": {
            'name' : agentData[0].AgentName + ' & ' + agentData[1].AgentName,
            'email': agentData[0].AgentEmail + '<br>'  + agentData[1].AgentEmail,
            'phone': agentAbbr(agentData[0].AgentName) + '.&nbsp;' + agentData[0].AgentPhonePrimary.replace(/\+1/g,"") + '&nbsp;&nbsp;' + agentAbbr(agentData[1].AgentName) + '.&nbsp;' + agentData[1].AgentPhonePrimary.replace(/\+1/g,"") + '  <br>o.&nbsp;' + agentData[0].AgentPhoneOffice.replace(/\+1/g,""),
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
    //me.bindEditButtonEvent();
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
        'phone': 'c.&nbsp;' + agent.AgentPhonePrimary.replace(/\+1/g,"") + '&nbsp;&nbsp;o.&nbsp;' + agent.AgentPhoneOffice.replace(/\+1/g,""),
        //'officephone': agent.AgentPhoneOffice.replace(/\+1/g,""),  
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
    y = ["Name", "Phone", "Email", "Address"],
    i;

    // $.each($(".js-agent-details"), function(index, value) {
    //   y[index] = $(value).find("td:first-child").find("div").first().text();
    // });
    // +  " tr"

    var count = 0;
    $.each($(clssName+" tr"), function(index, value) {
     $(value).find("td").each(function(index1, value1) {
        $(value1).find("div").each(function(index2, value2) {
          x[count] = $(value2).html();
            //alert(count +"- "+ $(value2).html())
          count++;
          console.log('count'+count)
        });
      });
    });

    for (i = 0; i < y.length; i++) {
      content += '<div width="100%"><input style="width:100%;" placeholder="' + y[i] + '" type="text" value="' + x[i] + '"/></div>';
      console.log(content)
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
      
     content =  "<tr>"+
                  "<td align=middle valign=center width=35%>"+
                    "<div style='word-break: break-word; color:#182443; font-size: 22px; line-height: 32px; font-family: BentonSans-Bold; text-transform: uppercase; font-weight: bold;'>"+x[0]+"</div>"+
                    "<div style='color:#70726F; font-size: 20px; line-height: 24px; font-family: BentonSans-Book;'>"+x[1]+"</div>"+
                    "<div style='word-break: break-word; color:#70726F; font-size: 20px; line-height: 24px; font-family: BentonSans-Book;'>"+x[2]+"</div>"+
                    "<div style='word-break: break-word; color:#70726F; font-size: 14px; line-height: 18px; padding-top: 20px; font-family: BentonSans-Book;'>"+x[3]+"</div>"+
                  "</td>"+
                "</tr>";
      $(clssName+" tbody").empty().html(content);
      console.log('Check' +  content)
    });

   
    $('.js-cancel-adding').on('click', function() {
      $(".js-info-overlay").hide();
    });
  }
}