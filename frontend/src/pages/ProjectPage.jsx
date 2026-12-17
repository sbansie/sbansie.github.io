import { useEffect, useState } from "react";
import { Link, useParams } from "react-router";
import { getProject } from "../api/projects";

export default function ProjectPage() {
    const { projectId } = useParams();

    const [project, setProject] = useState(null);
    const [status, setStatus] = useState("loading");
    const [error, setError] = useState("");

    useEffect(() => {
        const controller = new AbortController();

        async function loadProject() {
            try {
                setStatus("loading");
                setError("");

                const data = await getProject(
                    projectId,
                    controller.signal
                );

                if (controller.signal.aborted) {
                    return;
                }

                setProject(data);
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

        loadProject();

        return () => {
            controller.abort();
        };
    }, [projectId]);

    if (status === "loading") {
        return <p role="status">Project laden...</p>;
    }

    if (status === "notfound") {
        return (
            <section>
                <h2>Project niet gevonden</h2>
                <p>Dit project bestaat niet.</p>
                <Link to="/projects">
                    Terug naar projecten
                </Link>
            </section>
        );
    }

    if (status === "error") {
        return (
            <p role="alert">
                Project ophalen mislukt: {error}
            </p>
        );
    }

    return (
        <article>
            <h2>{project.titel}</h2>

            <p>{project.beschrijving}</p>

            <p>
                Categorie: {project.categorie}
            </p>

            <p>
                Datum:{" "}
                {new Date(project.datum).toLocaleDateString()}
            </p>

            {project.gitHubUrl && (
                <p>
                    <a
                        href={project.gitHubUrl}
                        target="_blank"
                        rel="noreferrer"
                    >
                        GitHub
                    </a>
                </p>
            )}

            <Link to="/projects">
                Terug naar projecten
            </Link>
        </article>
    );
}