# Diagnostics

| ID | Severity | Description | How to fix |
|---|---|---|---|
| MC0001 | ❌ Error | `[PopupSource]` method is not `static partial`, has an implementation written, or is in a type that is not `partial` or is file-local (`file`) | Declare the method as `static partial` without an implementation, and its containing types as `partial` and not `file` |
| MC0002 | ❌ Error | `[PopupSource]` method has parameters | Remove the parameters from the method |
| MC0003 | ❌ Error | `[PopupSource]` method does not return `IEnumerable<KeyValuePair<TId, Type>>` | Change the return type to `IEnumerable<KeyValuePair<TId, Type>>` |
| MC0004 | ❌ Error | `[Popup]` class is file-local or nested in a `private` / `protected` type, so the generated registration cannot refer to it; it is not registered | Make the class visible in the assembly |
| MC0005 | ❌ Error | `[PopupSource]` method or type name differs only in case from another one, so the generated file names collide; only the first (in ordinal order) is generated | Rename one of the methods or types |
| MC0006 | ❌ Error | `[Popup]` class is generic or nested in a generic type, so the generated registration cannot refer to it; it is not registered | Make the class non-generic, or derive a non-generic class and put `[Popup]` on it |
| MC0007 | ❌ Error | `[Popup]` id is already used by another class, so only one of them would be opened | Give each class its own id |
| MC0008 | ⚠️ Warning | Type of the `[Popup]` id is not the `TId` of any `[PopupSource]` method, so the class is not registered | Use an id of the `TId` type, or add a `[PopupSource]` method for the type |
