document.getElementById("hc-add-url-button").addEventListener("click", AddUrl);

$(document).ready(function () {
    $('.select-hc-update-scope').select2();
    $('.select-hc-update-scope').on("change", AddScopeValue);
    $('.select-hc-update-url').select2();
    $('.select-hc-update-url').on("change", RemoveUrl);

    var select = document.getElementById('select-hc-update-url');

    var urlList = [];

    for (let i = 0; i < select.length; i++) {
        if (select[i].selected === true) {
            urlList.push(select[i].value);
        }
    }

    document.getElementById("UrlList").value = urlList.length === 0 ? null : JSON.stringify(urlList);

    AddScopeValue();
});

function AddScopeValue() {
    var data = document.getElementById('select-hc-update-scope');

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
    var select = document.getElementById('select-hc-update-url');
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

    document.getElementById("UrlList").value = urlList.length === 0 ? null : JSON.stringify(urlList);
}

function RemoveUrl() {
    var data = document.getElementById('select-hc-update-url');
    var urlList = [];

    for (let i = 0; i < data.length; i++) {
        if (data[i].selected === true) {
            urlList.push(data[i].value);
        }
    }

    document.getElementById("UrlList").value = urlList.length === 0 ? null : JSON.stringify(urlList);
}