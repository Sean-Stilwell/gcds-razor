# Troubleshooting and application review

## Diagnose from evidence

Start with the consuming project's target framework, package versions, imports, render mode, and relevant Razor files. Reproduce the problem when practical, then use the browser console, network panel, rendered custom-element attributes, and application logs to distinguish .NET, asset-loading, GCDS, and event-interop failures.

### Components are unstyled or remain unupgraded custom elements

Check, in order:

1. `<GcdsAssets />` is rendered in an interactive subtree.
2. `_content/GcdsWrapper.Blazor/gcdsInterop.js` loads successfully.
3. The pinned GCDS stylesheet and ES module load from the CDN without CSP, network, or integrity errors.
4. The page does not also load a conflicting GCDS version.
5. The component name and parameters exist in the installed wrapper version.

### Events or binding do not work

Check that the component renders interactively and that the browser console has no JS interop errors. Confirm the callback is supported by the installed wrapper and has the correct payload type. For forms, confirm `@bind-Value` uses the wrapper's expected `string?` or `string[]?` type and remember that binding commits on the GCDS change event, not merely on `OnInput`.

If a component is conditionally rendered or repeated, preserve normal Blazor ownership and stable identity. Do not add duplicate JavaScript listeners as a workaround; identify why the wrapper subscription did not initialize or was disposed.

### Validation is absent or incorrect

Confirm the wrapper is inside the intended `EditForm`, has a valid `ValueExpression` through `@bind-Value`, and uses the expected model property. Check for a validator such as `DataAnnotationsValidator`, the wrapper's required ID/name/label or legend parameters, `ValidateOn`, and any explicit `ErrorMessage` that overrides the `EditContext` message.

### Package or parameter mismatches

Inspect the actual resolved NuGet versions rather than assuming repository-head behavior. Compare the application's parameter names, enums, structured objects, and event callbacks with that installed API. When Markdown is involved, also verify the resolved core-package dependency.

## Review checklist

Review the consuming application, not the package implementation. Report only actionable findings supported by code or runtime evidence, ordered by severity and including file and line references when available.

Check for:

- a .NET 10 or .NET 11 target compatible with the installed packages,
- one intentional, interactive `GcdsAssets` owner and no conflicting manual GCDS release;
- correct namespaces and wrapper names for the resolved package version;
- typed parameters and enums where available, with `AdditionalAttributes` reserved for unsupported attributes;
- accessible labels or legends, stable IDs and names, logical heading levels, useful link text, and correct page language settings;
- correct binding types, `EditForm` integration, validation wiring, option values, and event payload handling;
- structured values that match the upstream shape without fragile hand-built JSON;
- no duplicate custom JS subscriptions or code that bypasses wrapper disposal;
- CSP and deployment environments that can load the pinned CDN assets;
- `AllowHtml` disabled for any Markdown that is not completely trusted; and
- changes verified with a build, relevant tests, and browser checks when assets or events are affected.

Do not flag a raw GCDS element merely for being raw if the application intentionally needs an upstream feature absent from the installed wrapper. Instead, verify that its assets, accessibility, version compatibility, and event integration are handled explicitly.

