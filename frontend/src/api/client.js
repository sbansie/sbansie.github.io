export async function apiRequest(path, options = {}) {
    const body = options.body;

    const request = {
        ...options,
        credentials: "include",
        headers: {
            ...(body !== undefined
                ? { "Content-Type": "application/json" }
                : {}),
            ...options.headers
        },
        ...(body !== undefined
            ? { body: JSON.stringify(body) }
            : {})
    };

    const response = await fetch(`/api${path}`, request);

    if (!response.ok) {
        let message = "Er is iets misgegaan.";

        if (response.status === 400) {
            message = "De ingevoerde gegevens zijn niet geldig.";
        }

        if (response.status === 401) {
            message = "Je bent niet ingelogd.";
        }

        if (response.status === 403) {
            message = "Je hebt geen rechten voor deze actie.";
        }

        if (response.status === 404) {
            message = "Niet gevonden.";
        }

        const error = new Error(message);
        error.status = response.status;

        throw error;
    }

    if (response.status === 204) {
        return null;
    }

    const contentType = response.headers.get("content-type");

    if (contentType?.includes("application/json")) {
        return response.json();
    }

    return response.text();
}