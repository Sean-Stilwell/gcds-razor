---
name: gcds-wrapper-blazor
description: Install, configure, use, troubleshoot, upgrade, or review .NET Blazor applications that consume the GcdsWrapper.Blazor or GcdsWrapper.Blazor.Markdown NuGet packages. Use for GC Design System wrapper components, GcdsAssets, GCDS form binding and events, Markdown rendering, or package-specific application reviews; do not use for maintaining the wrapper packages themselves.
license: MIT
---

# GCDS Wrapper for Blazor

Work in the consuming application. Treat its project files, installed package versions, and existing architecture as the source of truth; do not assume the latest package API or modify the wrapper package's source.

The packages support Blazor applications targeting .NET 10 or .NET 11. Package installation, the default GCDS asset loader, and documentation lookup may require network access.

## Establish the application state

Before recommending or making changes, inspect the relevant application files and determine:

- the target framework and Blazor hosting/rendering model;
- the installed `GcdsWrapper.Blazor` and `GcdsWrapper.Blazor.Markdown` versions;
- namespace imports and where `<GcdsAssets />` is rendered;
- whether the affected component subtree renders interactively;
- whether GCDS styles or scripts are also loaded manually; and
- the wrappers, binding types, validation, events, and Markdown options already in use.

Preserve the application's conventions unless they conflict with the installed package contract. For exact parameters, defaults, or events, inspect the installed package's public API and the current project documentation rather than guessing from an upstream GCDS custom element.

## Load only the relevant guidance

- For package installation, namespaces, assets, render modes, CSP, or upgrades, read [references/installation.md](references/installation.md).
- For wrapper selection, attributes, slots, structured values, events, forms, or validation, read [references/core-usage.md](references/core-usage.md).
- For `GcdsMarkdown`, supported rendering, links, heading offsets, or raw HTML, read [references/markdown.md](references/markdown.md).
- For a failure investigation or application review, read [references/troubleshooting-and-review.md](references/troubleshooting-and-review.md).

Read more than one reference when the task crosses those boundaries.

## Work and verification

Use the smallest change that satisfies the request. Prefer typed wrapper parameters and package-provided integration over reproducing upstream web-component wiring. Keep the package version already selected by the application unless the user asks for an upgrade.

After changes, build the affected project and run its relevant tests. For asset, event, or rendering problems, also verify the application in a browser because a successful .NET build cannot prove that CDN assets loaded or JavaScript event subscriptions ran. Report any verification that could not be performed.

