document.getElementById("-btn-update-redirect").addEventListener("click", AddUrl);

$(document).ready(function () {
    $('.select-hc-create-scope').select2();
    $('.select-hc-create-url').select2();
    $('.select-hc-create-scope').on("change", AddScopeValue);
    $('.select-hc-create-url').on("change", RemoveUrl);

});

function AddScopeValue() {
    var data = document.getElementById('select-hc-create-scope');

    var scopeList = [];

    for (let i = 0; i < data.length; i++) {
        if (data[i].selected === true) {
            scopeList.push(data[i].value);
        }
    }
    document.getElementById("ScopeList").value = scopeList.length === 0 ? null : JSON.stringify(scopeList);
}

function AddUrl() {
    var data = document.getElementById('Url').value;
    var select = document.getElementById('select-hc-create-url');
    var option = document.createElement('option');

    option.text = option.value = data;
    option.selected = true;
    select.add(option, 0);

    var urlList = [];

    for (let i = 0; i < select.length; i++) {
        if (select[i].selected === true) {
            urlList.push(select[i].value);
        }
    }

    document.getElementById('Url').value = '';
    document.getElementById("UrlList").value = urlList.length === 0 ? null : JSON.stringify(urlList);
}

function RemoveUrl() {
    var data = document.getElementById('select-hc-create-url');
    var urlList = [];

    for (let i = 0; i < data.length; i++) {
        if (data[i].selected === true) {
            urlList.push(data[i].value);
        }
    }

    document.getElementById("UrlList").value = urlList.length === 0 ? null : JSON.stringify(urlList);
}