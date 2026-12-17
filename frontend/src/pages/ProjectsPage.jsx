import { useEffect, useState } from "react";
import { Link } from "react-router";
import {
    getProjects,
    createProject,
    updateProject,
    deleteProject
} from "../api/projects";
import { useAuth } from "../auth/AuthContext";
import ProjectForm from "../components/ProjectForm";

export default function ProjectsPage() {
    const { canEdit } = useAuth();

    const [projects, setProjects] = useState([]);
    const [status, setStatus] = useState("loading");
    const [error, setError] = useState("");
    const [message, setMessage] = useState("");
    const [editingProject, setEditingProject] = useState(null);
    const [showForm, setShowForm] = useState(false);
    const [busy, setBusy] = useState(false);

    async function loadProjects(signal) {
        try {
            setStatus("loading");
            setError("");

            const data = await getProjects(signal);

            if (signal?.aborted) {
                return;
            }

            setProjects(data);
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

        loadProjects(controller.signal);

        return () => {
            controller.abort();
        };
    }, []);

    async function handleSave(project) {
        setBusy(true);
        setError("");
        setMessage("");

        try {
            if (editingProject) {
                await updateProject(editingProject.id, project);
                setMessage("Project aangepast.");
            } else {
                await createProject(project);
                setMessage("Project toegevoegd.");
            }

            setEditingProject(null);
            setShowForm(false);

            const data = await getProjects();
            setProjects(data);
            setStatus(data.length > 0 ? "success" : "empty");
        } catch (error) {
            setError(error.message);
        } finally {
            setBusy(false);
        }
    }

    async function handleDelete(id) {
        const confirmed = window.confirm(
            "Weet je zeker dat je dit project wilt verwijderen?"
        );

        if (!confirmed) {
            return;
        }

        setError("");
        setMessage("");

        try {
            await deleteProject(id);

            setMessage("Project verwijderd.");

            const data = await getProjects();
            setProjects(data);
            setStatus(data.length > 0 ? "success" : "empty");
        } catch (error) {
            setError(error.message);
        }
    }

    function handleEdit(project) {
        setEditingProject(project);
        setShowForm(true);
        setMessage("");
        setError("");
    }

    function handleCancel() {
        setEditingProject(null);
        setShowForm(false);
    }

    if (status === "loading") {
        return <p role="status">Projecten laden...</p>;
    }

    return (
        <section>
            <h2>Projects</h2>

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
                        setEditingProject(null);
                        setShowForm(true);
                    }}
                >
                    Project toevoegen
                </button>
            )}

            {canEdit && showForm && (
                <>
                    <h3>
                        {editingProject
                            ? "Project aanpassen"
                            : "Project toevoegen"}
                    </h3>

                    <ProjectForm
                        initialProject={editingProject}
                        onSave={handleSave}
                        onCancel={handleCancel}
                        busy={busy}
                    />
                </>
            )}

            {status === "error" && (
                <p>Projecten konden niet worden geladen.</p>
            )}

            {status === "empty" && (
                <p>Er zijn nog geen projecten.</p>
            )}

            {status === "success" &&
                projects.map(project => (
                    <article key={project.id}>
                        <h3>{project.titel}</h3>

                        <p>{project.beschrijving}</p>

                        <p>
                            Categorie: {project.categorie}
                        </p>

                        <Link to={`/projects/${project.id}`}>
                            Bekijk project
                        </Link>

                        {canEdit && (
                            <div>
                                <button
                                    type="button"
                                    onClick={() =>
                                        handleEdit(project)
                                    }
                                >
                                    Aanpassen
                                </button>

                                <button
                                    type="button"
                                    onClick={() =>
                                        handleDelete(project.id)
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