# Core component usage

## Choose the wrapper contract

Use the package wrapper matching the GCDS element, such as `GcdsAlert`, `GcdsCard`, `GcdsInput`, or `GcdsTable`. Wrapper parameters use PascalCase and usually render the corresponding kebab-case GCDS attribute. Prefer typed parameters and enums when the installed wrapper provides them.

Use `AdditionalAttributes` for native attributes or upstream GCDS attributes that the installed wrapper does not expose as typed parameters. Named GCDS slots can be supplied as child markup with a `slot` attribute:

```razor
<GcdsCard CardTitle="GC application guide" Href="/guide">
    <span slot="title"><abbr title="Government of Canada">GC</abbr> application guide</span>
</GcdsCard>
```

Do not infer the wrapper's public API solely from upstream web-component documentation. Confirm exact parameter types and defaults in the installed package or current wrapper documentation.

## Structured values

Options, suggestions, table columns, table data, and similar GCDS properties can accept a JSON string or a serializable .NET object where the wrapper parameter type permits it. Prefer the provided records for common form data:

- `GcdsCheckboxOption`
- `GcdsRadioOption`
- `GcdsSuggestionOption`

Use stable, unique option IDs and values that match the bound model. Avoid manually serialized JSON when a typed object expresses the same structure clearly.

## General events

Non-form wrappers expose supported GCDS custom events as `EventCallback<GcdsEventArgs>`, including callbacks such as `OnClick`, `OnDismiss`, and `OnTableStateChange`. `GcdsEventArgs.Name` identifies the custom event; use `GetDetail<T>()` only when that event supplies a detail payload.

Use the wrapper callbacks instead of attaching duplicate JavaScript listeners. The wrapper owns its JavaScript subscription and disposes it with the component.

## Forms, binding, and validation

The form wrappers derive from `InputBase<TValue>` and integrate with `EditForm`, `EditContext`, field notifications, and validation messages.

Binding types are:

- `string?` for `GcdsInput`, `GcdsSelect`, `GcdsTextarea`, `GcdsRadios`, `GcdsDateInput`, and `GcdsSearch`;
- `string[]?` for `GcdsCheckboxes` and `GcdsFileUploader`.

Provide each wrapper's required identity and accessible-label parameters. A typical form uses `@bind-Value` and a validator:

```razor
<EditForm Model="model" OnValidSubmit="Save">
    <DataAnnotationsValidator />

    <GcdsInput Id="email"
               Name="email"
               Label="Email address"
               Type="GcdsInputType.Email"
               Required
               @bind-Value="model.Email" />

    <GcdsButton Type="GcdsButtonType.Submit">Save</GcdsButton>
</EditForm>
```

The wrapper uses its explicit `ErrorMessage` when supplied; otherwise it displays the first `EditContext` validation message for the bound field. Do not duplicate that message with separate ad hoc validation UI unless the design explicitly requires it.

Form callbacks are strongly typed where applicable. `OnInput` reports the current input payload, while the bound `Value` is committed on the GCDS change event and then forwarded through `OnChange`. Do not assume that handling `OnInput` alone updates `@bind-Value`.

Use `GcdsValidateOn` for the supported validation trigger instead of an unverified string. Ensure conditional form components remain under normal Blazor component ownership so their JavaScript subscriptions are disposed when removed.

