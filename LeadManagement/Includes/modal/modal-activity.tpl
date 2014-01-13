    <div id="modal-activity-form" class="modal fade">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-hidden="true">&times;</button>
                    <h6 id="modal-formLabel">New Lead Activity</h6>
                </div>
                <div class="modal-body">
                    <form class="form-horizontal fill-up separate-sections" >
                            <label>Activity Type</label>
                            <select id="activityType">
                                <option value="0">--Select Activity--</option>
                                <option value="10">Email Sent</option>
                                <option value="20">Called</option>
                            </select>         
                            <div class="divider"></div>                   
                            <label>Comments</label>
                            <textarea rows="6" id="txtComments"/>
                    </form>
                </div>
                <div class="modal-footer">
                    <button class="btn btn-default" data-dismiss="modal">Cancel</button>
                    <button class="btn btn-blue" id="modal-btn-activity">Submit</button>
                </div>
            </div>
        </div>
    </div>