# Markdown rendering

Use `GcdsWrapper.Blazor.Markdown` only when the application needs Markdown rendering. It brings in the core wrapper package, but the consuming Razor files still need both namespaces and one interactive `<GcdsAssets />` instance.

## Basic usage

```razor
<GcdsMarkdown Value="@markdown" HeadingLevelOffset="1" />
```

`Value` may be null or empty and rerenders when it changes. `HeadingLevelOffset` must be from 0 through 5; rendered heading levels are capped at `h6`. Choose the offset so the generated headings fit the surrounding page hierarchy.

The component uses GCDS wrappers for headings, paragraphs, links, and tables. Lists, blockquotes, images, code blocks, thematic breaks, and task-list controls use accessible semantic HTML styled by the package. Supported parsing includes automatic heading identifiers, automatic links, pipe tables, task lists, and emphasis extras.

## Links and root attributes

`OnLinkClick` reports the destination, optional title, and whether the link is external. It observes the selection and does not cancel normal navigation. External HTTP links are marked as external and protected with `target="_blank"` and `rel="noopener noreferrer"`; do not replace those safeguards without a specific requirement.

Unmatched attributes apply to the root `article`. An additional `class` is merged with the component's `gcds-markdown` class.

## Raw HTML boundary

Raw HTML is ignored by default. `AllowHtml="true"` emits trusted raw HTML without sanitization.

Never enable `AllowHtml` for user input, remote content, CMS content, database content, or any other source that has not been established as completely trusted. If untrusted HTML must be supported, require a separate, explicit sanitization design before rendering it; this package does not supply one.

## Scope limits

Do not promise features the package does not expose. The current package does not provide remote-file loading, a table of contents, syntax highlighting, copy buttons, math rendering, an editor, or a public custom Markdig pipeline. Implement such behavior separately only when the user requests it, and preserve the component's HTML-safety boundary.

