
window.myBlazorInterop = {
    activateTab: function (tabElementId) {
        var tabEl = document.getElementById(tabElementId);
        tabEl.click();
    }
};


function getModuleVersion() {
    alert("This is JS Module for L3_WMS V1.0.0")
}

function markLifeCycle(text) {
    console.log("life cycle " + text + "");

    var t = document.getElementById("AdvWksGrid") 
    console.log(t);


}


function ShowTab(tabName) {
    var TabTriggerEl = document.querySelector('#' + tabName + '')
    var tab = new bootstrap.Tab(TabTriggerEl)

    tab.show()
}


function clickElement(element) {
    element.click();
}