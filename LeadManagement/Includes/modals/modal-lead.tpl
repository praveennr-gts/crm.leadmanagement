<div class="modal fade" data-title="{{title}}">
    <div class="modal-dialog">
        <div class="modal-content">
          <div class="modal-header">
            <button type="button" class="close" data-dismiss="modal" aria-hidden="true">&times;</button>
            <h6 class="modal-title">{{title}}</h6>
          </div>

            <div class="modal-body">
                <form id="userDetails" class="fill-up">
                    <div class="row">
                        <div class="col-lg-6">
                            <div class="form-group">
                                <label>Name:</label>
                                <input type="text" placeholder="Your name" name="Name" class="validate[required]" data-prompt-position="topLeft" data-errormessage-value-missing="Your name is required!" />
                            </div>
                        </div>
                        <div class="col-lg-6">
                            <div class="form-group">
                                <label>Email:</label>
                                <input type="email" placeholder="Your email" name="Email" class="validate[required,custom[email]]" data-prompt-position="topLeft" data-errormessage-value-missing="Your email is required!" />   
                            </div>         
                        </div>
                    </div>

                    <div class="divider"><span></span></div>

                    <div class="row">
                        <div class="col-lg-6">
                            <div class="form-group">
                                <label>Phone:</label>
                                <input type="text" name="Phone" placeholder="Your phone number" />
                            </div>
                        </div>
                        <div class="col-lg-6">
                            <div class="form-group">
                                <label>Last Active:</label>
                                <input type="text" disabled="true" name ="LastActive" />
                            </div>                 
                        </div>
                    </div>

                    <div class="divider"><span></span></div>

                    <div class="row">
                        <div class="col-lg-6">
                            <div class="form-group">
                                <label>Status</label>
                                <select class="uniform" name="LeadStatus">
                                  <option value="10">New</option>
                                </select>
                            </div>
                        </div>
                        <div class="col-lg-6">     
                            <div class="form-group">
                                <label>Lead Type</label>
                                <select class="uniform" name="LeadType">
                                  <option value="10">Web</option>
                                </select>
                            </div>          
                        </div>
                    </div>
                  
                  <div class ="row">
                      <div class="col-lg-12">
                          <div class="form-group">
                              <label>Comments</label>
                              <textarea name="Comments">&nbsp;</textarea>
                          </div>
                      </div>
                  </div>
                  
                </form>
            </div>
          
            <div class="modal-footer">
                <button type="button" class="btn btn-default" data-dismiss="modal">Close</button>
                <button type="button" class="btn btn-blue btn-submit">Save changes</button>
            </div>
        </div>
    </div>
</div>