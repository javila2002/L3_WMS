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
    //var element = document.getElementById(elementId);
    if (!element) {
        return;
    }

    //element.showPicker() = function () {
    //    alert("Click en orgInterop");
    //};

    element.click();
}



function showPicker(elementId) {
    var element = document.getElementById(elementId);
    if (!element) {
        return;
    }

    //element.showPicker() = function () {
    //    alert("Click en orgInterop");
    //};

    element.showPicker();
}

function replaceUtcLocalText(text) {
    var element = document.getElementsByTagName("utc-to-local");
   
    if (!element) {
        return;
    }

    element.text = text;
    element.innerHTML = text;
}

function applyEmailMask() {
    if (typeof IMask === "undefined") {
        return;
    }

    var inputs = document.querySelectorAll('input[type="email"], input[id^="textCorreo"]');
    inputs.forEach(function (input) {
        if (input.dataset.imaskAttached) {
            return;
        }

        input.dataset.imaskAttached = "true";
        IMask(input, { mask: /^\S*@?\S*$/ });
    });
}

function applyPhoneMask() {
    if (typeof IMask === "undefined") {
        return;
    }

    var inputs = document.querySelectorAll('input[id^="textTelefono"]');
    inputs.forEach(function (input) {
        if (input.dataset.imaskAttached) {
            return;
        }

        input.dataset.imaskAttached = "true";
        IMask(input, {
            mask: [
                  { mask: "{+52} 000 000 0000" }
            ]
        });
    });
}

window.L3WMS_Grid = window.L3WMS_Grid || {};

window.L3WMS_Interop = window.L3WMS_Interop || {};

window.L3WMS_Interop.applyFolioMask = function (elementId, operation) {
    if (typeof IMask === "undefined") {
        return;
    }

    var input = document.getElementById(elementId);
    if (!input) {
        return;
    }

    var maskPattern = (operation || "").toString() + "-000000";
    if (input.__folioMask) {
        input.__folioMask.updateOptions({ mask: maskPattern });
        return;
    }

    input.__folioMask = IMask(input, { mask: maskPattern });
};

window.L3WMS_Grid.attachFilterBlur = function (hiddenInput, propertyName) {
    setTimeout(function () {

        alert("Attaching blur event to filter input for property: " + propertyName);

        if (!hiddenInput || !propertyName) {
            return;
        }

        var container = hiddenInput.parentElement;
        if (!container) {
            return;
        }

        var textInput = container.querySelector('input.form-control[type="text"]');

        if (!textInput) {
            return;
        }

        if (textInput.dataset.blurAttached) {
            return;
        }


        textInput.dataset.blurAttached = "true";
        textInput.value = 1;
        textInput.addEventListener('blur', function () {
            alert(propertyName);
        });
    }, 3000);
};

window.downloadFileFromStream = async (fileName, contentStreamReference) => {
    const arrayBuffer = await contentStreamReference.arrayBuffer();
    const blob = new Blob([arrayBuffer]);
    const url = URL.createObjectURL(blob);
    const anchorElement = document.createElement('a');
    anchorElement.href = url;
    anchorElement.download = fileName ?? '';
    anchorElement.click();
    anchorElement.remove();
    URL.revokeObjectURL(url);
}

// ---- Off-canvas helpers (L3WMS_OffCanvas component) ----
window.l3Wms = window.l3Wms || {};
window.l3Wms.hiddenHandlers = window.l3Wms.hiddenHandlers || {};

window.l3Wms.triggerElementClick = (element) => {
    if (element) {
        element.click();
    }
};

window.l3Wms.registerOffCanvasHidden = (offCanvasId, dotNetRef) => {
    const offCanvasElement = document.getElementById(offCanvasId);
    if (!offCanvasElement) return;

    if (window.l3Wms.hiddenHandlers[offCanvasId]) return;

    const handler = () => {
        dotNetRef.invokeMethodAsync('HandleOffCanvasHiddenAsync');
    };

    offCanvasElement.addEventListener('hidden.bs.offcanvas', handler);
    window.l3Wms.hiddenHandlers[offCanvasId] = handler;
};

window.l3Wms.unregisterOffCanvasHidden = (offCanvasId) => {
    const offCanvasElement = document.getElementById(offCanvasId);
    const handler = window.l3Wms.hiddenHandlers[offCanvasId];

    if (!offCanvasElement || !handler) return;

    offCanvasElement.removeEventListener('hidden.bs.offcanvas', handler);
    delete window.l3Wms.hiddenHandlers[offCanvasId];
};
