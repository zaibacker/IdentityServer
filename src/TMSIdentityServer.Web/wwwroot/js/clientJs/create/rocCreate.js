$(document).ready(function () {
    $('.select-roc-create-scope').select2();
    $('.select-roc-create-scope').on("change", AddScopeValue);
});

async function AddScopeValue() {
    var data = document.getElementById('select-roc-create-scope');

    var scopeList = [];

    for (let i = 0; i < data.length; i++) {
        if (data[i].selected === true) {
            scopeList.push(data[i].value);
        }
    }
    document.getElementById("ScopeList").value = scopeList.length === 0 ? null : JSON.stringify(scopeList);
}