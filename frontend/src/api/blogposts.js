import { apiRequest } from "./client";

export const getBlogposts = (signal) =>
    apiRequest("/Blogposts", { signal });

export const getBlogpost = (id, signal) =>
    apiRequest(`/Blogposts/${id}`, { signal });

export const createBlogpost = (blogpost) =>
    apiRequest("/Blogposts", {
        method: "POST",
        body: blogpost
    });

export const updateBlogpost = (id, blogpost) =>
    apiRequest(`/Blogposts/${id}`, {
        method: "PUT",
        body: blogpost
    });

export const deleteBlogpost = (id) =>
    apiRequest(`/Blogposts/${id}`, {
        method: "DELETE"
    });