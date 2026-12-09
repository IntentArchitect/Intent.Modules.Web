// Modelers.UI's trait interfaces (IUIElementModel, IRegionHostModel, IServiceCallerModel, ...) live in
// Intent.Modules.Modelers.UI.Api, while the models that implement them live in Intent.Modelers.UI.Api.
// Module Builder emits implemented trait interfaces by short name and never adds a using for their
// namespace, so a module that names one needs this global using.
global using Intent.Modules.Modelers.UI.Api;
