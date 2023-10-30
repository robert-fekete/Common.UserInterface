

// TODO Breaking changes
// 7. Create a GenericWindowContent class that is:
//    - IResetable
//    - IValidatable
//    - INotifyPropertyChanged
//    - Has a CloseRequested event
//    - Has OnOkCommand and OnCancelCommand that calls into virtual "empty" functions
//    - Modify ModalWindowCommand to only accept GenericWindowContent

// 3. Refactor the SymbolStyles - Data should be named and used independently and the style should only contain stroke and thickness, etc
// 4. Go through the Async folder - I don't think it's needed anymore

// 8. Create a UserControl that abstracts away most of the DataGrid operations so it's easier to use
// 9. Move FocusBehavior under behaviors
// 10. Try pivot for tab view
