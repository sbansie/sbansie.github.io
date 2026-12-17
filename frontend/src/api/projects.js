import { apiRequest } from "./client";

export const getProjects = (signal) =>
    apiRequest("/Projects", { signal });

export const getProject = (id, signal) =>
    apiRequest(`/Projects/${id}`, { signal });

export const createProject = (project) =>
    apiRequest("/Projects", {
        method: "POST",
        body: project
    });

export const updateProject = (id, project) =>
    apiRequest(`/Projects/${id}`, {
        method: "PUT",
        body: project
    });

export const deleteProject = (id) =>
    apiRequest(`/Projects/${id}`, {
        method: "DELETE"
    });