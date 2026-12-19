const stylesheetId = "gcds-components-stylesheet";
const moduleId = "gcds-components-module";

export function ensureAssets(cdnBase) {
    if (!document.getElementById(stylesheetId)) {
        const link = document.createElement("link");
        link.id = stylesheetId;
        link.rel = "stylesheet";
        link.href = `${cdnBase}/gcds.css`;
        document.head.appendChild(link);
    }

    if (!document.getElementById(moduleId)) {
        const script = document.createElement("script");
        script.id = moduleId;
        script.type = "module";
        script.src = `${cdnBase}/gcds.esm.js`;
        document.head.appendChild(script);
    }
}

export async function setDialogOpen(element, open) {
    await customElements.whenDefined("gcds-dialog");
    return open ? element.openDialog() : element.closeDialog();
}

function detailValue(event) {
    return event.detail?.value ?? event.detail ?? event.target?.value ?? null;
}

function formValue(element, event) {
    // Date input redispatches events from its internal day/month/year controls.
    // Their event detail contains only the edited part; the host value contains
    // the complete YYYY-MM-DD or YYYY-MM value assembled by the component.
    if (element.tagName.toLowerCase() === "gcds-date-input") {
        return element.value ?? null;
    }

    return detailValue(event);
}

export function listen(element, eventName, dotNet, methodName) {
    const handler = event => dotNet.invokeMethodAsync(methodName, detailValue(event));
    element.addEventListener(eventName, handler);
    return { dispose: () => element.removeEventListener(eventName, handler) };
}

export function listenMany(element, eventNames, dotNet) {
    const registrations = eventNames.map(eventName => {
        const handler = event => dotNet.invokeMethodAsync(
            "HandleGcdsEvent",
            eventName,
            eventName === "gcdsInput" || eventName === "gcdsChange" ? detailValue(event) : null);
        element.addEventListener(eventName, handler);
        return [eventName, handler];
    });

    return {
        dispose: () => registrations.forEach(([eventName, handler]) => element.removeEventListener(eventName, handler))
    };
}

export function listenFormEvents(element, eventNames, dotNet) {
    const registrations = eventNames.map(eventName => {
        const handler = event => dotNet.invokeMethodAsync(
            "HandleGcdsFormEvent",
            eventName,
            JSON.stringify(formValue(element, event)));
        element.addEventListener(eventName, handler);
        return [eventName, handler];
    });

    return {
        dispose: () => registrations.forEach(([eventName, handler]) =>
            element.removeEventListener(eventName, handler))
    };
}

export function listenEvents(element, eventNames, dotNet) {
    const registrations = eventNames.map(eventName => {
        const handler = async event => {
            if (element.localName === "gcds-dialog") {
                if (event.target !== element) return;
                // Changing open during a Blazor render fires synchronous events while the WASM heap is locked.
                await Promise.resolve();
            }

            return dotNet.invokeMethodAsync(
                "HandleGcdsEvent",
                eventName,
                event.detail === undefined ? null : JSON.stringify(event.detail));
        };
        element.addEventListener(eventName, handler);
        return [eventName, handler];
    });

    return {
        dispose: () => registrations.forEach(([eventName, handler]) =>
            element.removeEventListener(eventName, handler))
    };
}
