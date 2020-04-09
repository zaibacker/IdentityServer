
$(document).ready(function () {
    $('.select-specific-user-role').select2();
    $('.select-specific-user-role').on("change", AddRoles);

    document.getElementById("DesiredRole").value = null;
});

function AddRoles() {

    var data = document.getElementById('select-specific-user-role');
    var apiList = [];

    for (let i = 0; i < data.length; i++) {
        if (data[i].selected === true) {
            apiList.push(data[i].value);
        }
    }

    document.getElementById("DesiredRole").value = apiList.length === 0 ? null : JSON.stringify(apiList);
}