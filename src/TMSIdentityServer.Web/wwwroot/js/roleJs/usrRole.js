$(document).ready(function () {
    $('.select-user-role-update').select2();
    $('.select-user-role-update').on("change", AddRoles);

    AddRoles();
});

function AddRoles() {
    var data = document.getElementById('select-user-role-update');

    var apiList = [];

    for (let i = 0; i < data.length; i++) {
        if (data[i].selected === true) {
            apiList.push(data[i].value);
        }
    }

    document.getElementById("RolesList").value = apiList.length === 0 ? null : JSON.stringify(apiList);
}