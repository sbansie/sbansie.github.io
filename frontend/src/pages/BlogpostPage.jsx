import { useEffect, useState } from "react";
import { Link, useParams } from "react-router";
import { getBlogpost } from "../api/blogposts";

export default function BlogpostPage() {
    const { blogpostId } = useParams();

    const [blogpost, setBlogpost] = useState(null);
    const [status, setStatus] = useState("loading");
    const [error, setError] = useState("");

    useEffect(() => {
        const controller = new AbortController();

        async function loadBlogpost() {
            try {
                setStatus("loading");
                setError("");

                const data = await getBlogpost(
                    blogpostId,
                    controller.signal
                );

                if (controller.signal.aborted) {
                    return;
                }

                setBlogpost(data);
                setStatus("success");
            } catch (error) {
                if (controller.signal.aborted) {
                    return;
                }

                if (error.status === 404) {
                    setStatus("notfound");
                } else {
                    setError(error.message);
                    setStatus("error");
                }
            }
        }

        loadBlogpost();

        return () => {
            controller.abort();
        };
    }, [blogpostId]);

    if (status === "loading") {
        return <p role="status">Blogpost laden...</p>;
    }

    if (status === "notfound") {
        return (
            <section>
                <h2>Blogpost niet gevonden</h2>
                <p>Deze blogpost bestaat niet.</p>
                <Link to="/blogposts">
                    Terug naar blogposts
                </Link>
            </section>
        );
    }

    if (status === "error") {
        return (
            <p role="alert">
                Blogpost ophalen mislukt: {error}
            </p>
        );
    }

    return (
        <article>
            <h2>{blogpost.titel}</h2>

            <p>{blogpost.inhoud}</p>

            <p>
                Publicatiedatum:{" "}
                {new Date(
                    blogpost.publicatiedatum
                ).toLocaleDateString()}
            </p>

            <Link to="/blogposts">
                Terug naar blogposts
            </Link>
        </article>
    );
}