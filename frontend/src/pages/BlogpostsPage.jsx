import { useEffect, useState } from "react";
import { Link } from "react-router";
import {
    getBlogposts,
    createBlogpost,
    updateBlogpost,
    deleteBlogpost
} from "../api/blogposts";
import { useAuth } from "../auth/AuthContext";
import BlogpostForm from "../components/BlogpostForm";

export default function BlogpostsPage() {
    const { canEdit } = useAuth();

    const [blogposts, setBlogposts] = useState([]);
    const [status, setStatus] = useState("loading");
    const [error, setError] = useState("");
    const [message, setMessage] = useState("");
    const [editingBlogpost, setEditingBlogpost] = useState(null);
    const [showForm, setShowForm] = useState(false);
    const [busy, setBusy] = useState(false);

    async function loadBlogposts(signal) {
        try {
            setStatus("loading");
            setError("");

            const data = await getBlogposts(signal);

            if (signal?.aborted) {
                return;
            }

            setBlogposts(data);
            setStatus(data.length > 0 ? "success" : "empty");
        } catch (error) {
            if (!signal?.aborted) {
                setError(error.message);
                setStatus("error");
            }
        }
    }

    useEffect(() => {
        const controller = new AbortController();

        loadBlogposts(controller.signal);

        return () => {
            controller.abort();
        };
    }, []);

    async function handleSave(blogpost) {
        setBusy(true);
        setError("");
        setMessage("");

        try {
            if (editingBlogpost) {
                await updateBlogpost(editingBlogpost.id, blogpost);
                setMessage("Blogpost aangepast.");
            } else {
                await createBlogpost(blogpost);
                setMessage("Blogpost toegevoegd.");
            }

            setEditingBlogpost(null);
            setShowForm(false);

            const data = await getBlogposts();
            setBlogposts(data);
            setStatus(data.length > 0 ? "success" : "empty");
        } catch (error) {
            setError(error.message);
        } finally {
            setBusy(false);
        }
    }

    async function handleDelete(id) {
        const confirmed = window.confirm(
            "Weet je zeker dat je deze blogpost wilt verwijderen?"
        );

        if (!confirmed) {
            return;
        }

        setError("");
        setMessage("");

        try {
            await deleteBlogpost(id);

            setMessage("Blogpost verwijderd.");

            const data = await getBlogposts();
            setBlogposts(data);
            setStatus(data.length > 0 ? "success" : "empty");
        } catch (error) {
            setError(error.message);
        }
    }

    function handleEdit(blogpost) {
        setEditingBlogpost(blogpost);
        setShowForm(true);
        setMessage("");
        setError("");
    }

    function handleCancel() {
        setEditingBlogpost(null);
        setShowForm(false);
    }

    if (status === "loading") {
        return <p role="status">Blogposts laden...</p>;
    }

    return (
        <section>
            <h2>Blogposts</h2>

            {message && (
                <p role="status">{message}</p>
            )}

            {error && (
                <p role="alert">{error}</p>
            )}

            {canEdit && !showForm && (
                <button
                    type="button"
                    onClick={() => {
                        setEditingBlogpost(null);
                        setShowForm(true);
                    }}
                >
                    Blogpost toevoegen
                </button>
            )}

            {canEdit && showForm && (
                <>
                    <h3>
                        {editingBlogpost
                            ? "Blogpost aanpassen"
                            : "Blogpost toevoegen"}
                    </h3>

                    <BlogpostForm
                        initialBlogpost={editingBlogpost}
                        onSave={handleSave}
                        onCancel={handleCancel}
                        busy={busy}
                    />
                </>
            )}

            {status === "error" && (
                <p>Blogposts konden niet worden geladen.</p>
            )}

            {status === "empty" && (
                <p>Er zijn nog geen blogposts.</p>
            )}

            {status === "success" &&
                blogposts.map(blogpost => (
                    <article key={blogpost.id}>
                        <h3>{blogpost.titel}</h3>

                        <p>{blogpost.inhoud}</p>

                        <Link to={`/blogposts/${blogpost.id}`}>
                            Bekijk blogpost
                        </Link>

                        {canEdit && (
                            <div>
                                <button
                                    type="button"
                                    onClick={() =>
                                        handleEdit(blogpost)
                                    }
                                >
                                    Aanpassen
                                </button>

                                <button
                                    type="button"
                                    onClick={() =>
                                        handleDelete(blogpost.id)
                                    }
                                >
                                    Verwijderen
                                </button>
                            </div>
                        )}
                    </article>
                ))}
        </section>
    );
}