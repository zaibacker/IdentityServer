$(document).ready(function () {
    $('.select-roc-update-scope').select2();
    $('.select-roc-update-scope').on("change", AddScopeValue);
    AddScopeValue();
});


function AddScopeValue() {
    var data = document.getElementById('select-roc-update-scope');

    var scopeList = [];

    for (let i = 0; i < data.length; i++) {
        if (data[i].selected === true) {
            scopeList.push(data[i].value);
        }
    }
    document.getElementById("ScopeList").value = scopeList.length === 0 ? null : JSON.stringify(scopeList);
}