// Source of the Security stereotype's On Applied / On Changed scripts (Intent.Angular.Authentication). The
// Module Builder holds a copy of this text on the stereotype; edit it here and paste it into both scripts.
//
// Adds and removes what an Authentication mode needs in the model, each element tagged with metadata so the
// module's factory extensions find it by id rather than by name or route:
// - the account Pages (`angular-auth-page-id`);
// - in Bearer Token (JWT) mode, the Identity API: an `IdentityApi` Proxy (`angular-auth-proxy-id`) whose Proxy
//   Operations (`angular-auth-operation-id`) call the ASP.NET Core Identity API's MapIdentityApi routes, the
//   Contracts they use (`angular-auth-contract-id`), and a Call Service Operation from each account Page to the
//   operation it calls.
// Elements that already exist are left as they are, so a developer's edits survive (for example a Proxy whose
// operations were connected to backend operations). Like Intent.Blazor.Authentication 3.0 it never asks for
// confirmation (an on-changed script cannot tell a person from an agent); it logs every outcome instead, and one
// Ctrl+Z reverts the whole switch.
const STEREOTYPE_NAME = "Security";
const META_KEY = "angular-auth-page-id";
const PROXY_META_KEY = "angular-auth-proxy-id";
const OPERATION_META_KEY = "angular-auth-operation-id";
const CONTRACT_META_KEY = "angular-auth-contract-id";
const IDENTITY_API_ID = "identity-api";
const PAGE_STEREOTYPE = "Page";
const UNSECURED_STEREOTYPE = "Unsecured";
const SECURED_STEREOTYPE = "Secured";
const NAVIGATION_ASSOCIATION = "Navigation";
const CALL_ASSOCIATION = "Call Service Operation Action";
const DEFAULT_IDENTITY_API_URL = "https://localhost:5001/";
const IDENTITY_API_FOLDER = "IdentityApi";

function page(id, name, route, title) { return { id: id, name: name, route: route, title: title }; }

// The JWT pages talk to an ASP.NET Core Identity API, so they exist only in JWT mode. Their ids carry the mode,
// so switching mode removes them rather than leaving another mode's page behind. AccessDenied is the same page
// in both modes and keeps its id, and therefore its generated files, across a switch.
const JWT_PAGES = [
    page("jwt-login", "Login", "/account/login", "Sign in"),
    page("jwt-register", "Register", "/account/register", "Register"),
    page("jwt-forgot-password", "ForgotPassword", "/account/forgot-password", "Forgot password"),
    page("jwt-reset-password", "ResetPassword", "/account/reset-password", "Reset password"),
    page("jwt-confirm-email", "ConfirmEmail", "/account/confirm-email", "Confirm email"),
    page("jwt-resend-email-confirmation", "ResendEmailConfirmation", "/account/resend-email-confirmation", "Resend email confirmation"),
    page("access-denied", "AccessDenied", "/account/access-denied", "Access denied")
];

// OpenID Connect signs in at the provider and returns to the app root, so it needs no login page of its own.
const OIDC_PAGES = [
    page("access-denied", "AccessDenied", "/account/access-denied", "Access denied")
];

const PAGE_DEFINITIONS = {
    "None": [],
    "Bearer Token (JWT)": JWT_PAGES,
    "Single Sign-On (OpenID Connect)": OIDC_PAGES
};

const JWT_NAVIGATIONS = [
    ["jwt-login", "jwt-register"],
    ["jwt-login", "jwt-forgot-password"],
    ["jwt-login", "jwt-resend-email-confirmation"],
    ["jwt-register", "jwt-login"],
    ["jwt-forgot-password", "jwt-login"],
    ["jwt-reset-password", "jwt-login"],
    ["jwt-confirm-email", "jwt-login"],
    ["jwt-resend-email-confirmation", "jwt-login"]
];

// The Identity API as Intent.AspNetCore.IdentityService models it (the routes of MapIdentityApi), so that the
// Proxy's Contracts and operations match its DTOs and operations, and a Proxy Operation can be connected to the
// backend operation of the same name.
function field(name, type, isNullable) { return { name: name, type: type, isNullable: !!isNullable }; }

const IDENTITY_CONTRACTS = [
    { id: "login-request", name: "LoginRequestDto", fields: [field("email", "string"), field("password", "string"), field("twoFactorCode", "string", true), field("twoFactorRecoveryCode", "string", true)] },
    { id: "refresh-request", name: "RefreshRequestDto", fields: [field("refreshToken", "string")] },
    { id: "register-request", name: "RegisterRequestDto", fields: [field("email", "string"), field("password", "string")] },
    { id: "forgot-password-request", name: "ForgotPasswordRequestDto", fields: [field("email", "string")] },
    { id: "reset-password-request", name: "ResetPasswordRequestDto", fields: [field("email", "string"), field("resetCode", "string"), field("newPassword", "string")] },
    { id: "resend-confirmation-email-request", name: "ResendConfirmationEmailRequestDto", fields: [field("email", "string")] },
    { id: "access-token-response", name: "AccessTokenResponseDto", fields: [field("tokenType", "string"), field("accessToken", "string"), field("expiresIn", "long"), field("refreshToken", "string")] }
];

// Each parameter's type is a Contract's tag (`contract:...`) or a primitive's name. The Refresh operation is the
// one AuthService calls to renew the session, so it must keep its tag.
const IDENTITY_OPERATIONS = [
    { id: "login", name: "Login", verb: "POST", route: "login", returns: "contract:access-token-response",
        parameters: [field("login", "contract:login-request"), field("useCookies", "bool", true), field("useSessionCookies", "bool", true)] },
    { id: "refresh", name: "Refresh", verb: "POST", route: "refresh", returns: "contract:access-token-response",
        parameters: [field("refreshRequest", "contract:refresh-request")] },
    { id: "register", name: "Register", verb: "POST", route: "register", returns: null,
        parameters: [field("register", "contract:register-request")] },
    { id: "forgot-password", name: "ForgotPassword", verb: "POST", route: "forgotPassword", returns: null,
        parameters: [field("resetRequest", "contract:forgot-password-request")] },
    { id: "reset-password", name: "ResetPassword", verb: "POST", route: "resetPassword", returns: null,
        parameters: [field("resetRequest", "contract:reset-password-request")] },
    { id: "confirm-email", name: "ConfirmEmail", verb: "GET", route: "confirmEmail", returns: "string",
        parameters: [field("userId", "string"), field("code", "string"), field("changedEmail", "string", true)] },
    { id: "resend-confirmation-email", name: "ResendConfirmationEmail", verb: "POST", route: "resendConfirmationEmail", returns: null,
        parameters: [field("resendRequest", "contract:resend-confirmation-email-request")] }
];

// The Identity API operation each account Page calls.
const JWT_CALLS = [
    ["jwt-login", "login"],
    ["jwt-register", "register"],
    ["jwt-forgot-password", "forgot-password"],
    ["jwt-reset-password", "reset-password"],
    ["jwt-confirm-email", "confirm-email"],
    ["jwt-resend-email-confirmation", "resend-confirmation-email"]
];

function findManaged() {
    return findElements({ specialization: "Page" }).filter(function (p) { return p.hasMetadata(META_KEY); });
}

function findTagged(specialization, key) {
    return findElements({ specialization: specialization }).filter(function (e) { return e.hasMetadata(key); });
}

function findChildFolder(parent, name) {
    const match = parent.getChildren("Folder").find(function (f) { return f.getName() === name; });
    return match ? match : null;
}

function addNavigation(source, target) {
    const existing = source.getAssociations(NAVIGATION_ASSOCIATION).find(function (assoc) {
        const other = assoc.getAssociatedElement();
        return other && other.id === target.id;
    });
    return existing ? existing : createAssociation(NAVIGATION_ASSOCIATION, source.id, target.id);
}

function addCall(source, target) {
    const existing = source.getAssociations(CALL_ASSOCIATION).find(function (assoc) {
        const other = assoc.getAssociatedElement();
        return other && other.id === target.id;
    });
    return existing ? existing : createAssociation(CALL_ASSOCIATION, source.id, target.id);
}

// The Account folder sits beside the folder holding the home page (route "/"), or in the package.
function resolveAccountFolder(managed) {
    if (managed.length > 0) {
        let current = managed[0].getParent();
        while (current && current.getName() !== "Account") {
            current = current.getParent();
        }
        if (current) {
            return current;
        }
    }

    const homePage = findElements({ specialization: "Page" }).find(function (p) {
        if (!p.hasStereotype(PAGE_STEREOTYPE)) {
            return false;
        }
        const route = p.getStereotype(PAGE_STEREOTYPE).getProperty("Route").getValue();
        return route === "/" || route === "";
    });
    const homeFolder = homePage ? homePage.getParent() : null;
    const parent = homeFolder && homeFolder.getSpecialization() === "Folder"
        ? (homeFolder.getParent() || homeFolder.getPackage())
        : element;
    return findChildFolder(parent, "Account") || parent.addChild("Folder", "Account");
}

function primitiveTypeId(name) {
    const type = lookupTypesOf("Type-Definition", true).find(function (t) { return t.getName() === name; });
    if (!type) {
        throw new Error("the '" + name + "' type isn't available (is Intent.Common.Types installed?)");
    }
    return type.id;
}

function setTypeOf(target, typeName, isNullable, contractsById) {
    const typeId = typeName.indexOf("contract:") === 0
        ? contractsById[typeName.substring("contract:".length)].id
        : primitiveTypeId(typeName);
    target.typeReference.setType(typeId);
    if (isNullable) {
        target.typeReference.setIsNullable(true);
    }
}

// The Identity API's Contracts, Proxy and Proxy Operations, created when missing (in an IdentityApi folder in the
// Account folder) and otherwise left as they are, wherever the developer moved them.
function ensureIdentityApi(accountFolder) {
    let added = 0;
    let folder = null;
    function identityFolder() {
        if (!folder) {
            folder = findChildFolder(accountFolder, IDENTITY_API_FOLDER) || accountFolder.addChild("Folder", IDENTITY_API_FOLDER);
        }
        return folder;
    }
    const contractsById = {};
    findTagged("Contract", CONTRACT_META_KEY).forEach(function (c) { contractsById[c.getMetadata(CONTRACT_META_KEY)] = c; });
    IDENTITY_CONTRACTS.forEach(function (definition) {
        if (contractsById[definition.id]) {
            return;
        }
        const contract = identityFolder().addChild("Contract", definition.name);
        contract.setMetadata(CONTRACT_META_KEY, definition.id);
        definition.fields.forEach(function (f) {
            setTypeOf(contract.addChild("Property", f.name), f.type, f.isNullable, contractsById);
        });
        contractsById[definition.id] = contract;
        added++;
    });

    let proxy = findTagged("Proxy", PROXY_META_KEY).find(function (p) { return p.getMetadata(PROXY_META_KEY) === IDENTITY_API_ID; });
    if (!proxy) {
        proxy = identityFolder().addChild("Proxy", "IdentityApi");
        proxy.setMetadata(PROXY_META_KEY, IDENTITY_API_ID);
        proxy.ensureStereotype("Base URL").setProperty("Url", DEFAULT_IDENTITY_API_URL);
        added++;
    }

    const operationsById = {};
    proxy.getChildren().filter(function (o) { return o.hasMetadata(OPERATION_META_KEY); })
        .forEach(function (o) { operationsById[o.getMetadata(OPERATION_META_KEY)] = o; });
    IDENTITY_OPERATIONS.forEach(function (definition) {
        if (operationsById[definition.id]) {
            return;
        }
        const operation = proxy.addChild("Proxy Operation", definition.name);
        operation.setMetadata(OPERATION_META_KEY, definition.id);
        const request = operation.ensureStereotype("HTTP Request");
        request.setProperty("Verb", definition.verb);
        request.setProperty("Route", definition.route);
        definition.parameters.forEach(function (p) {
            setTypeOf(operation.addChild("Parameter", p.name), p.type, p.isNullable, contractsById);
        });
        if (definition.returns) {
            setTypeOf(operation, definition.returns, false, contractsById);
        }
        operationsById[definition.id] = operation;
        added++;
    });

    return { added: added, operationsById: operationsById };
}

// Outside JWT mode the Identity API goes, with the Pages: its Proxy first (and with it its operations and the
// Pages' calls to them), then its Contracts.
function removeIdentityApi() {
    const proxies = findTagged("Proxy", PROXY_META_KEY);
    const contracts = findTagged("Contract", CONTRACT_META_KEY);
    proxies.forEach(function (p) { p.delete(); });
    contracts.forEach(function (c) { c.delete(); });
    findElements({ specialization: "Folder" })
        .filter(function (f) { return f.getName() === IDENTITY_API_FOLDER && f.getChildren().length === 0; })
        .forEach(function (f) { f.delete(); });
    return proxies.length + contracts.length;
}

function runSync(authentication) {
    const definitions = PAGE_DEFINITIONS[authentication] || [];
    const targetIds = {};
    definitions.forEach(function (d) { targetIds[d.id] = true; });

    const managed = findManaged();
    const toRemove = managed.filter(function (p) { return !targetIds[p.getMetadata(META_KEY)]; });
    let added = 0;
    let removed = toRemove.length;

    // Resolved before anything is removed: a page about to be deleted may be the one that locates the folder.
    const accountFolder = definitions.length > 0 ? resolveAccountFolder(managed) : null;
    toRemove.forEach(function (p) { p.delete(); });
    if (authentication !== "Bearer Token (JWT)") {
        removed += removeIdentityApi();
    }

    if (accountFolder) {
        const byId = {};
        findManaged().forEach(function (p) { byId[p.getMetadata(META_KEY)] = p; });

        definitions.forEach(function (d) {
            let p = byId[d.id];
            if (!p) {
                p = accountFolder.addChild("Page", d.name);
                p.setMetadata(META_KEY, d.id);
                added++;
                byId[d.id] = p;
            }
            const st = p.ensureStereotype(PAGE_STEREOTYPE);
            st.setProperty("Route", d.route);
            st.setProperty("Title", d.title);
            // Account pages must stay reachable when the package or a folder around them is Secured.
            if (p.hasStereotype(SECURED_STEREOTYPE)) {
                p.removeStereotype(SECURED_STEREOTYPE);
            }
            p.ensureStereotype(UNSECURED_STEREOTYPE);
        });

        if (authentication === "Bearer Token (JWT)") {
            JWT_NAVIGATIONS.forEach(function (edge) {
                const source = byId[edge[0]];
                const target = byId[edge[1]];
                if (source && target) {
                    addNavigation(source, target);
                }
            });

            const identityApi = ensureIdentityApi(accountFolder);
            added += identityApi.added;
            JWT_CALLS.forEach(function (call) {
                const source = byId[call[0]];
                const target = identityApi.operationsById[call[1]];
                if (source && target) {
                    addCall(source, target);
                }
            });
        }
    } else {
        // Nothing left to manage: an Account folder this script made, now empty, goes too.
        const folders = findElements({ specialization: "Folder" }).filter(function (f) { return f.getName() === "Account" && f.getChildren().length === 0; });
        folders.forEach(function (f) { f.delete(); });
    }

    element.setMetadata("angular-authentication", authentication);
    return { added: added, removed: removed };
}

const stereotype = element.getStereotype(STEREOTYPE_NAME);
const authentication = stereotype.getProperty("Authentication").getValue() || "None";
const previous = element.getMetadata("angular-authentication") || "None";
try {
    const result = runSync(authentication);
    if (result.added > 0 || result.removed > 0 || previous !== authentication) {
        console.log(`Angular Authentication is now "${authentication}" (was "${previous}"): added ${result.added} and removed ${result.removed} account Pages and Identity API elements.`);
    }
} catch (e) {
    stereotype.getProperty("Authentication").setValue(previous);
    console.error(`Angular Authentication was NOT switched to "${authentication}": updating the account Pages failed (${(e && e.message) || e}). It is still "${previous}"; some account Pages may already have changed.`);
}
