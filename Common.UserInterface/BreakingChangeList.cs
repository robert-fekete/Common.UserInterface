

// TODO Breaking changes
// 0. Mark everything to be removed as [Obsolate] before removing them and publsih a minor bump.
// 1. Rename LoadingWindow to LoadingModalWindow
// 2. Add OkNoCancel to ButtonTypes
// 3. Refactor the SymbolStyles - Data should be named and used independently and the style should only contain stroke and thickness, etc
// 4. Go through the Async folder - I don't think it's needed anymore

// 5. Make ButtonTypes a [Flag] type, where Ok and Cancel are flags and None and OkCancel are derivatives of them 
// 6. Make OK and Cancel buttons are collapsed by default in GenericModalWindow
// 7. Create a GenericWindowContent class that is:
//    - IResetable
//    - IValidatable
//    - INotifyPropertyChanged
//    - Has a CloseRequested event
//    - Has OnOkCommand and OnCancelCommand that calls into virtual "empty" functions
//    - Modify ModalWindowCommand to only accept GenericWindowContent

// 8. Create a UserControl that abstracts away most of the DataGrid operations so it's easier to use
// 9. Move FocusBehavior under behaviors
// 10. Try pivot for tab view
