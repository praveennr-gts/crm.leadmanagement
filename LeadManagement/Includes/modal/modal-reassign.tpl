<div id="modal-reassign-form" class="modal fade">
    <div class="modal-dialog">
        <div class="modal-content">
            <div class="modal-header">
                <button type="button" class="close" data-dismiss="modal" aria-hidden="true">&times;</button>
                <h6 id="modal-formLabel">Reassign Lead</h6>
            </div>
            <div class="modal-body">
                <form class="form-horizontal fill-up separate-sections" >
                    <div id="agents">
                        <label>Agent</label>
                        <select class="chzn-select" id="drdAgents" name="Agents" >
                            {{#each agents}}
                            <option value="{{Key}}">
                                {{Value}}</li>
                                {{/each}}
                            </select>
                    </div>
                </form>
            </div>
            <div class="modal-footer">
                <button class="btn btn-default" data-dismiss="modal">Cancel</button>
                <button class="btn btn-blue" id="modal-btn-submit">Reassign</button>
            </div>
        </div>
    </div>
</div>