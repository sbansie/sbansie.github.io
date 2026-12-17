import { apiRequest } from "./client";

export const register = (body) =>
    apiRequest("/Auth/register", {
        method: "POST",
        body
    });

export const login = (body) =>
    apiRequest("/Auth/login", {
        method: "POST",
        body
    });

export const logout = () =>
    apiRequest("/Auth/logout", {
        method: "POST"
    });

export const getMe = () =>
    apiRequest("/Auth/me");