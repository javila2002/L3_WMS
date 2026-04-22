export function initTabEvents(tabListElement, dotNetRef) {
    if (!tabListElement || tabListElement.__advWrksTabberHandler) {
        return;
    }

    const handler = (e) => {
        const tabId = e?.target?.id;
        if (tabId) {
            dotNetRef.invokeMethodAsync("OnTabShown", tabId);
        }
    };

    tabListElement.__advWrksTabberHandler = handler;
    tabListElement.addEventListener("shown.bs.tab", handler);
}

export function disposeTabEvents(tabListElement) {
    const handler = tabListElement?.__advWrksTabberHandler;
    if (!handler) {
        return;
    }

    tabListElement.removeEventListener("shown.bs.tab", handler);
    delete tabListElement.__advWrksTabberHandler;
}

export function activateTab(tabId) {
    const tabElement = document.getElementById(tabId);
    if (!tabElement) {
        return;
    }

    const tab = bootstrap.Tab.getOrCreateInstance(tabElement);
    tab.show();
}