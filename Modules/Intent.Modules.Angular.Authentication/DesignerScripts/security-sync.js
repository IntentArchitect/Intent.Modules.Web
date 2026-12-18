// Source of the Security stereotype's On Applied / On Changed scripts (Intent.Angular.Authentication). The
// Module Builder holds a copy of this text on the stereotype; edit it here and paste it into both scripts.
//
// Adds and removes the account Pages an Authentication mode needs, each tagged with `angular-auth-page-id`
// metadata so the module's factory extensions find them by id rather than by name or route. Like
// Intent.Blazor.Authentication 3.0 it never asks for confirmation (an on-changed script cannot tell a person
// from an agent); it logs every outcome instead, and one Ctrl+Z reverts the whole switch.
const STEREOTYPE_NAME = "Security";
const META_KEY = "angular-auth-page-id";
const PAGE_STEREOTYPE = "Page";
const UNSECURED_STEREOTYPE = "Unsecured";
const SECURED_STEREOTYPE = "Secured";
const NAVIGATION_ASSOCIATION = "Navigation";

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

function findManaged() {
    return findElements({ specialization: "Page" }).filter(function (p) { return p.hasMetadata(META_KEY); });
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

function runSync(authentication) {
    const definitions = PAGE_DEFINITIONS[authentication] || [];
    const targetIds = {};
    definitions.forEach(function (d) { targetIds[d.id] = true; });

    const managed = findManaged();
    const toRemove = managed.filter(function (p) { return !targetIds[p.getMetadata(META_KEY)]; });
    let added = 0;

    // Resolved before anything is removed: a page about to be deleted may be the one that locates the folder.
    const accountFolder = definitions.length > 0 ? resolveAccountFolder(managed) : null;
    toRemove.forEach(function (p) { p.delete(); });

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
        }
    } else {
        // Nothing left to manage: an Account folder this script made, now empty, goes too.
        const folders = findElements({ specialization: "Folder" }).filter(function (f) { return f.getName() === "Account" && f.getChildren().length === 0; });
        folders.forEach(function (f) { f.delete(); });
    }

    element.setMetadata("angular-authentication", authentication);
    return { added: added, removed: toRemove.length };
}

const stereotype = element.getStereotype(STEREOTYPE_NAME);
const authentication = stereotype.getProperty("Authentication").getValue() || "None";
const previous = element.getMetadata("angular-authentication") || "None";
try {
    const result = runSync(authentication);
    if (result.added > 0 || result.removed > 0 || previous !== authentication) {
        console.log(`Angular Authentication is now "${authentication}" (was "${previous}"): added ${result.added} and removed ${result.removed} account Pages.`);
    }
} catch (e) {
    stereotype.getProperty("Authentication").setValue(previous);
    console.error(`Angular Authentication was NOT switched to "${authentication}": updating the account Pages failed (${(e && e.message) || e}). It is still "${previous}"; some account Pages may already have changed.`);
}
